import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getCustomerFeedback, createFeedback, updateFeedback } from '../services/feedbackService'

export default function FeedbackPage({ customerId }) {
  const { user } = useAuth()
  const qc = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)

  const canView = user?.role === ROLE.Administrator || user?.role === ROLE.Manager || user?.role === ROLE.Cashier
  const canUpdate = user?.role === ROLE.Administrator || user?.role === ROLE.Manager

  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['feedback', customerId],
    queryFn: () => getCustomerFeedback(customerId),
    enabled: canView && !!customerId,
  })

  const createMutation = useMutation({
    mutationFn: (payload) => createFeedback(customerId, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['feedback', customerId] }); setShowForm(false) },
  })
  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateFeedback(id, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['feedback', customerId] }); setShowForm(false); setEditing(null) },
  })

  if (!canView) return <p className="text-red-600">Not authorized.</p>

  return (
    <div>
      <div className="flex justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Customer Feedback</h1>
        {canView && <button onClick={() => { setEditing(null); setShowForm(true) }} className="rounded bg-primary px-3 py-2 text-sm text-white">Add Feedback</button>}
      </div>
      {isLoading && <p className="mt-4">Loading...</p>}
      {isError && <p className="mt-4 text-red-600">{error?.message}</p>}
      {!isLoading && (data?.items ?? []).length === 0 && <p className="mt-4 text-gray-500">No feedback found.</p>}
      <ul className="mt-4 space-y-2">
        {(data?.items ?? []).map((f) => (
          <li key={f.id} className="rounded border bg-white p-3 text-sm">
            <div className="flex justify-between">
              <span className="font-medium">{f.subject}</span>
              <span className="text-xs text-gray-500">Status: {f.status}</span>
            </div>
            <p className="mt-1">{f.description}</p>
            {canUpdate && <button onClick={() => { setEditing(f); setShowForm(true) }} className="mt-2 text-xs text-primary">Edit</button>}
          </li>
        ))}
      </ul>

      {showForm && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <form onSubmit={(e) => {
            e.preventDefault()
            const fd = new FormData(e.currentTarget)
            const payload = {
              type: Number(fd.get('type')),
              subject: fd.get('subject'),
              description: fd.get('description'),
              rating: fd.get('rating') ? Number(fd.get('rating')) : null,
              category: Number(fd.get('category')),
              status: editing ? Number(fd.get('status')) : 0,
              resolutionNotes: fd.get('resolutionNotes') || null,
              assignedToUserId: fd.get('assignedToUserId') || null,
            }
            if (editing) updateMutation.mutate({ id: editing.id, payload })
            else createMutation.mutate(payload)
          }} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">{editing ? 'Edit Feedback' : 'Add Feedback'}</h3>
            <div className="space-y-3">
              <select name="type" defaultValue={editing?.type ?? 0} className="w-full rounded border px-3 py-2">
                <option value={0}>Feedback</option>
                <option value={1}>Complaint</option>
              </select>
              <input name="subject" defaultValue={editing?.subject ?? ''} placeholder="Subject" required maxLength={200} className="w-full rounded border px-3 py-2" />
              <textarea name="description" defaultValue={editing?.description ?? ''} placeholder="Description" required maxLength={2000} className="w-full rounded border px-3 py-2" />
              <input name="rating" type="number" min="1" max="5" defaultValue={editing?.rating ?? ''} placeholder="Rating 1-5" className="w-full rounded border px-3 py-2" />
              <select name="category" defaultValue={editing?.category ?? 5} className="w-full rounded border px-3 py-2">
                <option value={0}>Product</option>
                <option value={1}>Service</option>
                <option value={2}>Staff</option>
                <option value={3}>Pricing</option>
                <option value={4}>Delivery</option>
                <option value={5}>Other</option>
              </select>
              {editing && (
                <select name="status" defaultValue={editing?.status ?? 0} className="w-full rounded border px-3 py-2">
                  <option value={0}>Open</option>
                  <option value={1}>InProgress</option>
                  <option value={2}>Resolved</option>
                  <option value={3}>Closed</option>
                </select>
              )}
              <textarea name="resolutionNotes" defaultValue={editing?.resolutionNotes ?? ''} placeholder="Resolution notes" className="w-full rounded border px-3 py-2" />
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