import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getFollowUps, createFollowUp, updateFollowUp, completeFollowUp, cancelFollowUp } from '../services/followUpService'
import { getCustomers } from '../services/customerService'
import api from '../services/api'

export default function FollowUpsPage() {
  const { user } = useAuth()
  const qc = useQueryClient()
  const [page, setPage] = useState(1)
  const [status, setStatus] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)

  const canManage = user?.role === ROLE.Administrator || user?.role === ROLE.Manager

  const { data, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['followups', page, status],
    queryFn: () => getFollowUps({ page, pageSize: 20, status: status === '' ? undefined : Number(status) }),
  })

  const { data: customers } = useQuery({
    queryKey: ['customers-all'],
    queryFn: () => getCustomers({ pageSize: 100 }),
    enabled: canManage,
  })

  const { data: users } = useQuery({
    queryKey: ['users-all'],
    queryFn: async () => { const { data } = await api.get('/api/v1/users'); return data },
    enabled: canManage,
  })

  const createMutation = useMutation({
    mutationFn: createFollowUp,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['followups'] }); setShowForm(false); setEditing(null) },
  })
  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateFollowUp(id, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['followups'] }); setShowForm(false); setEditing(null) },
  })
  const completeMutation = useMutation({
    mutationFn: ({ id, notes }) => completeFollowUp(id, notes),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['followups'] }),
  })
  const cancelMutation = useMutation({
    mutationFn: (id) => cancelFollowUp(id),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['followups'] }),
  })

  if (user?.role === ROLE.InventoryStaff) {
    return <p className="text-red-600">You are not authorized to view follow-ups.</p>
  }

  return (
    <div>
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Follow-ups</h1>
        {canManage && <button onClick={() => { setEditing(null); setShowForm(true) }} className="rounded bg-primary px-3 py-2 text-sm text-white">Add Follow-up</button>}
      </div>
      <div className="mt-3">
        <select value={status} onChange={(e) => { setStatus(e.target.value); setPage(1) }} className="rounded border px-2 py-1">
          <option value="">All statuses</option>
          <option value="0">Pending</option>
          <option value="1">InProgress</option>
          <option value="2">Completed</option>
          <option value="3">Cancelled</option>
        </select>
      </div>
      {isLoading && <p className="mt-4">Loading...</p>}
      {isError && <p className="mt-4 text-red-600">{error?.message}</p>}
      {!isLoading && (data?.items ?? []).length === 0 && <p className="mt-4 text-gray-500">No follow-ups found.</p>}
      <ul className="mt-4 space-y-2">
        {(data?.items ?? []).map((f) => (
          <li key={f.id} className="rounded border bg-white p-3 text-sm">
            <div className="flex justify-between">
              <span className="font-medium">{f.title}</span>
              <span className="text-xs text-gray-500">{new Date(f.dueDate).toLocaleString()}</span>
            </div>
            <div className="text-xs text-gray-500">Status: {f.status} · Priority: {f.priority} · Assigned: {f.assignedToUserName}</div>
            {f.description && <p className="mt-1 text-sm">{f.description}</p>}
            <div className="mt-2 flex gap-2">
              {canManage && <button onClick={() => { setEditing(f); setShowForm(true) }} className="text-xs text-primary">Edit</button>}
              {(user?.role === ROLE.Administrator || user?.role === ROLE.Manager || f.assignedToUserId === user?.id) && f.status !== 2 && f.status !== 3 && (
                <button onClick={() => completeMutation.mutate({ id: f.id, notes: 'Completed' })} className="text-xs text-green-700">Complete</button>
              )}
              {canManage && f.status !== 2 && f.status !== 3 && (
                <button onClick={() => cancelMutation.mutate(f.id)} className="text-xs text-red-600">Cancel</button>
              )}
            </div>
          </li>
        ))}
      </ul>

      {showForm && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <form onSubmit={(e) => {
            e.preventDefault()
            const fd = new FormData(e.currentTarget)
            const payload = {
              customerId: fd.get('customerId'),
              title: fd.get('title'),
              description: fd.get('description') || null,
              assignedToUserId: fd.get('assignedToUserId'),
              dueDate: new Date(fd.get('dueDate')).toISOString(),
              priority: Number(fd.get('priority')),
            }
            if (editing) updateMutation.mutate({ id: editing.id, payload: { title: payload.title, description: payload.description, assignedToUserId: payload.assignedToUserId, dueDate: payload.dueDate, priority: payload.priority, status: editing.status } })
            else createMutation.mutate(payload)
          }} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">{editing ? 'Edit Follow-up' : 'Add Follow-up'}</h3>
            <div className="space-y-3">
              {!editing && (
                <select name="customerId" required className="w-full rounded border px-3 py-2">
                  <option value="">Select customer</option>
                  {(customers?.items ?? []).map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
                </select>
              )}
              <input name="title" defaultValue={editing?.title ?? ''} placeholder="Title" required className="w-full rounded border px-3 py-2" />
              <textarea name="description" defaultValue={editing?.description ?? ''} placeholder="Description" className="w-full rounded border px-3 py-2" />
              <select name="assignedToUserId" defaultValue={editing?.assignedToUserId ?? ''} required className="w-full rounded border px-3 py-2">
                <option value="">Select assignee</option>
                {(users ?? []).map((u) => <option key={u.id} value={u.id}>{u.fullName}</option>)}
              </select>
              <input name="dueDate" type="datetime-local" defaultValue={editing ? new Date(editing.dueDate).toISOString().slice(0,16) : new Date().toISOString().slice(0,16)} required className="w-full rounded border px-3 py-2" />
              <select name="priority" defaultValue={editing?.priority ?? 1} className="w-full rounded border px-3 py-2">
                <option value={0}>Low</option>
                <option value={1}>Medium</option>
                <option value={2}>High</option>
                <option value={3}>Urgent</option>
              </select>
            </div>
            <div className="mt-4 flex justify-end gap-2">
              <button type="button" onClick={() => { setShowForm(false); setEditing(null) }} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" className="rounded bg-primary px-3 py-2 text-white">Save</button>
            </div>
          </form>
        </div>
      )}
    </div>
  )
}