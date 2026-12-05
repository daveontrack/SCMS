import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getCustomers, createCustomer, updateCustomer, deactivateCustomer, getCustomerSales } from '../services/customerService'
import { getCustomerActivities, createCustomerActivity, updateCustomerActivity } from '../services/customerActivityService'
import { getLoyaltySummary, getLoyaltyTransactions } from '../services/loyaltyService'
import { getCustomerFeedback, createFeedback, updateFeedback } from '../services/feedbackService'

const schema = z.object({
  name: z.string().min(1),
  phone: z.string().max(30).optional().or(z.literal('')),
  address: z.string().max(500).optional().or(z.literal('')),
  notes: z.string().max(1000).optional().or(z.literal('')),
})

export default function CustomersPage() {
  const { user } = useAuth()
  const canDeactivate = user?.role === ROLE.Administrator || user?.role === ROLE.Manager
  const qc = useQueryClient()
  const [search, setSearch] = useState('')
  const [isActive, setIsActive] = useState('')
  const [page, setPage] = useState(1)
  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)
  const [viewing, setViewing] = useState(null)

  const { data, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['customers', search, isActive, page],
    queryFn: () => getCustomers({ search: search || undefined, isActive: isActive === '' ? undefined : isActive === 'true', page, pageSize: 20 }),
  })

  const { data: salesData } = useQuery({
    queryKey: ['customer-sales', viewing?.id],
    queryFn: () => getCustomerSales(viewing.id, { pageSize: 10 }),
    enabled: !!viewing?.id,
  })

  const { data: loyaltyData } = useQuery({
    queryKey: ['customer-loyalty', viewing?.id],
    queryFn: () => getLoyaltySummary(viewing.id),
    enabled: !!viewing?.id && (user?.role !== ROLE.InventoryStaff),
  })

  const { data: loyaltyTxData } = useQuery({
    queryKey: ['customer-loyalty-tx', viewing?.id],
    queryFn: () => getLoyaltyTransactions(viewing.id, { pageSize: 10 }),
    enabled: !!viewing?.id && (user?.role !== ROLE.InventoryStaff),
  })

  const [showFeedbackForm, setShowFeedbackForm] = useState(false)
  const { data: feedbackData } = useQuery({
    queryKey: ['customer-feedback', viewing?.id],
    queryFn: () => getCustomerFeedback(viewing.id, { pageSize: 10 }),
    enabled: !!viewing?.id && (user?.role !== ROLE.InventoryStaff),
  })

  const [activityPage, setActivityPage] = useState(1)
  const [activityType, setActivityType] = useState('')
  const [activityFrom, setActivityFrom] = useState('')
  const [activityTo, setActivityTo] = useState('')
  const [showActivityForm, setShowActivityForm] = useState(false)
  const [editingActivity, setEditingActivity] = useState(null)

  const { data: activitiesData, isLoading: activitiesLoading, isError: activitiesError, error: activitiesErr, refetch: refetchActivities } = useQuery({
    queryKey: ['customer-activities', viewing?.id, activityPage, activityType, activityFrom, activityTo],
    queryFn: () => getCustomerActivities(viewing.id, { page: activityPage, pageSize: 10, type: activityType === '' ? undefined : Number(activityType), from: activityFrom || undefined, to: activityTo || undefined }),
    enabled: !!viewing?.id,
  })

  const createMutation = useMutation({
    mutationFn: createCustomer,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['customers'] }); setShowForm(false) },
  })
  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateCustomer(id, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['customers'] }); setEditing(null); setShowForm(false) },
  })
  const deactivateMutation = useMutation({
    mutationFn: deactivateCustomer,
    onSuccess: () => qc.invalidateQueries({ queryKey: ['customers'] }),
  })

  const activityMutation = useMutation({
    mutationFn: (payload) => editingActivity
      ? updateCustomerActivity(viewing.id, editingActivity.id, payload)
      : createCustomerActivity(viewing.id, payload),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['customer-activities', viewing?.id] })
      setShowActivityForm(false)
      setEditingActivity(null)
    },
  })

  const feedbackMutation = useMutation({
    mutationFn: (payload) => createFeedback(viewing.id, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['customer-feedback', viewing?.id] }); setShowFeedbackForm(false) },
  })

  const { register, handleSubmit, reset, formState: { errors } } = useForm({
    resolver: zodResolver(schema),
    defaultValues: editing || {},
  })

  const onSubmit = (values) => {
    const payload = {
      name: values.name,
      phone: values.phone || null,
      address: values.address || null,
      notes: values.notes || null,
      isActive: editing ? values.isActive : undefined,
    }
    if (editing) updateMutation.mutate({ id: editing.id, payload })
    else createMutation.mutate(payload)
  }

  const items = data?.items ?? []
  const totalPages = Math.ceil((data?.totalCount ?? 0) / 20)

  if (user?.role === ROLE.InventoryStaff) {
    return <p className="text-red-600">You are not authorized to view customers.</p>
  }

  return (
    <div>
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Customers</h1>
        <button onClick={() => { setEditing(null); reset({}); setShowForm(true) }} className="rounded bg-primary px-3 py-2 text-sm text-white">
          Add Customer
        </button>
      </div>

      <div className="mt-4 flex flex-wrap gap-2">
        <input placeholder="Search" value={search} onChange={(e) => { setSearch(e.target.value); setPage(1) }} className="rounded border px-3 py-2" />
        <select value={isActive} onChange={(e) => { setIsActive(e.target.value); setPage(1) }} className="rounded border px-3 py-2">
          <option value="">All status</option>
          <option value="true">Active</option>
          <option value="false">Inactive</option>
        </select>
      </div>

      {isLoading && <p className="mt-4 text-gray-500">Loading...</p>}
      {isError && (
        <div className="mt-4 text-red-600">
          {error?.response?.data?.message || 'Failed to load customers.'}
          <button onClick={() => refetch()} className="ml-2 underline">Retry</button>
        </div>
      )}

      {!isLoading && !isError && items.length === 0 && <p className="mt-4 text-gray-500">No customers found.</p>}

      {items.length > 0 && (
        <div className="mt-4 overflow-x-auto rounded border bg-white">
          <table className="min-w-full text-sm">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-3 py-2 text-left">Name</th>
                <th className="px-3 py-2 text-left">Phone</th>
                <th className="px-3 py-2 text-left">Status</th>
                <th className="px-3 py-2 text-left">Actions</th>
              </tr>
            </thead>
            <tbody>
              {items.map((c) => (
                <tr key={c.id} className="border-t">
                  <td className="px-3 py-2">{c.name}</td>
                  <td className="px-3 py-2">{c.phone}</td>
                  <td className="px-3 py-2">{c.phoneDuplicate ? 'Duplicate phone' : ''} {c.isActive ? 'Active' : 'Inactive'}</td>
                  <td className="px-3 py-2">
                    <button onClick={() => setViewing(c)} className="mr-2 text-primary">View</button>
                    <button onClick={() => { setEditing(c); reset({ name: c.name, phone: c.phone || '', address: c.address || '', notes: c.notes || '' }); setShowForm(true) }} className="mr-2 text-primary">Edit</button>
                    {canDeactivate && c.isActive && (
                      <button onClick={() => deactivateMutation.mutate(c.id)} className="text-red-600">Deactivate</button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {totalPages > 1 && (
        <div className="mt-4 flex gap-2">
          <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)} className="rounded border px-3 py-1 disabled:opacity-50">Prev</button>
          <span className="px-2 py-1 text-sm">Page {page} of {totalPages}</span>
          <button disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)} className="rounded border px-3 py-1 disabled:opacity-50">Next</button>
        </div>
      )}

      {showForm && (
        <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40">
          <form onSubmit={handleSubmit(onSubmit)} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h2 className="mb-4 text-lg font-semibold text-primary-dark">{editing ? 'Edit Customer' : 'Add Customer'}</h2>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Name</label>
              <input className="w-full rounded border px-3 py-2" {...register('name')} />
              {errors.name && <p className="mt-1 text-sm text-red-600">{errors.name.message}</p>}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Phone</label>
              <input className="w-full rounded border px-3 py-2" {...register('phone')} />
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Address</label>
              <input className="w-full rounded border px-3 py-2" {...register('address')} />
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Notes</label>
              <textarea className="w-full rounded border px-3 py-2" {...register('notes')} />
            </div>
            {editing && (
              <div className="mb-3">
                <label className="flex items-center gap-2 text-sm">
                  <input type="checkbox" {...register('isActive')} />
                  Active
                </label>
              </div>
            )}
            <div className="flex justify-end gap-2">
              <button type="button" onClick={() => setShowForm(false)} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" className="rounded bg-primary px-3 py-2 text-white">Save</button>
            </div>
          </form>
        </div>
      )}

      {viewing && (
        <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40">
          <div className="w-full max-w-2xl rounded-lg bg-white p-6 shadow">
            <h2 className="mb-4 text-lg font-semibold text-primary-dark">Customer Details</h2>
            <dl className="space-y-2 text-sm">
              <div><dt className="font-medium">Name</dt><dd>{viewing.name}</dd></div>
              <div><dt className="font-medium">Phone</dt><dd>{viewing.phone}</dd></div>
              <div><dt className="font-medium">Address</dt><dd>{viewing.address}</dd></div>
              <div><dt className="font-medium">Notes</dt><dd>{viewing.notes}</dd></div>
              <div><dt className="font-medium">Status</dt><dd>{viewing.isActive ? 'Active' : 'Inactive'}</dd></div>
            </dl>
            <div className="mt-4">
              <h3 className="mb-2 font-medium">Recent Sales</h3>
              {(salesData?.items ?? []).length === 0 && <p className="text-sm text-gray-500">No sales found.</p>}
              <ul className="space-y-1 text-sm">
                {(salesData?.items ?? []).map((s) => (
                  <li key={s.id} className="flex justify-between border-b py-1">
                    <span>{s.saleNumber}</span>
                    <span>{s.totalAmount}</span>
                  </li>
                ))}
              </ul>
            </div>
            {user?.role !== ROLE.InventoryStaff && (
              <div className="mt-4">
                <h3 className="font-medium">Loyalty</h3>
                {loyaltyData && (
                  <>
                  <div className="text-sm">
                    <p>Points balance: {loyaltyData.pointsBalance}</p>
                    <p>Total earned: {loyaltyData.totalEarned}</p>
                    <p>Total redeemed: {loyaltyData.totalRedeemed}</p>
                  </div>
                  <div className="mt-2">
                    <p className="text-xs font-medium">Transactions</p>
                    {(loyaltyTxData?.items ?? []).length === 0 && <p className="text-xs text-gray-500">No transactions.</p>}
                    <ul className="text-xs">
                      {(loyaltyTxData?.items ?? []).map((t) => (
                        <li key={t.id} className="border-b py-1">{t.type} {t.points} · {new Date(t.createdAt).toLocaleString()} {t.saleId ? `· Sale ${t.saleId}` : ''}</li>
                      ))}
                    </ul>
                  </div>
                  </>
                )}
              </div>
            )}
            {user?.role !== ROLE.InventoryStaff && (
              <div className="mt-4">
                <div className="flex items-center justify-between">
                  <h3 className="font-medium">Activity Timeline</h3>
                  <button onClick={() => { setEditingActivity(null); setShowActivityForm(true) }} className="rounded bg-primary px-2 py-1 text-xs text-white">Add Activity</button>
                </div>
                <div className="mt-2 flex gap-2 text-xs">
                  <select value={activityType} onChange={(e) => { setActivityType(e.target.value); setActivityPage(1) }} className="rounded border px-2 py-1">
                    <option value="">All types</option>
                    <option value="0">Note</option>
                    <option value="1">PhoneCall</option>
                    <option value="2">Visit</option>
                    <option value="3">Complaint</option>
                    <option value="4">Feedback</option>
                    <option value="5">FollowUp</option>
                    <option value="6">Other</option>
                  </select>
                  <input type="date" value={activityFrom} onChange={(e) => { setActivityFrom(e.target.value); setActivityPage(1) }} className="rounded border px-2 py-1" />
                  <input type="date" value={activityTo} onChange={(e) => { setActivityTo(e.target.value); setActivityPage(1) }} className="rounded border px-2 py-1" />
                </div>
                {activitiesLoading && <p className="mt-2 text-sm text-gray-500">Loading...</p>}
                {activitiesError && <p className="mt-2 text-sm text-red-600">{activitiesErr?.message}</p>}
                {!activitiesLoading && (activitiesData?.items ?? []).length === 0 && <p className="mt-2 text-sm text-gray-500">No activities found.</p>}
                <ul className="mt-2 space-y-2">
                  {(activitiesData?.items ?? []).map((a) => (
                    <li key={a.id} className="rounded border p-2 text-sm">
                      <div className="flex items-center justify-between">
                        <span className="font-medium">{a.subject}</span>
                        <span className="text-xs text-gray-500">{new Date(a.activityDate).toLocaleString()}</span>
                      </div>
                      <div className="text-xs text-gray-500">Type: {a.activityType} · By: {a.createdByUserName ?? a.createdByUserId}</div>
                      {a.description && <p className="mt-1 text-sm">{a.description}</p>}
                      {a.assignedToUserName && <div className="text-xs text-gray-500">Assigned: {a.assignedToUserName}</div>}
                      {(user?.role === ROLE.Administrator || user?.role === ROLE.Manager || a.createdByUserId === user?.id) && (
                        <button onClick={() => { setEditingActivity(a); setShowActivityForm(true) }} className="mt-1 text-xs text-primary">Edit</button>
                      )}
                    </li>
                  ))}
                </ul>
                {(activitiesData?.totalCount ?? 0) > 10 && (
                  <div className="mt-2 flex gap-2 text-xs">
                    <button disabled={activityPage <= 1} onClick={() => setActivityPage((p) => Math.max(1, p - 1))} className="rounded border px-2 py-1 disabled:opacity-50">Prev</button>
                    <span>Page {activityPage}</span>
                    <button disabled={activityPage * 10 >= (activitiesData?.totalCount ?? 0)} onClick={() => setActivityPage((p) => p + 1)} className="rounded border px-2 py-1 disabled:opacity-50">Next</button>
                  </div>
                )}
              </div>
            )}
            {user?.role !== ROLE.InventoryStaff && (
              <div className="mt-4">
                <div className="flex items-center justify-between">
                  <h3 className="font-medium">Feedback</h3>
                  <button onClick={() => setShowFeedbackForm(true)} className="rounded bg-primary px-2 py-1 text-xs text-white">Add Feedback</button>
                </div>
                {(feedbackData?.items ?? []).length === 0 && <p className="text-sm text-gray-500">No feedback.</p>}
                <ul className="mt-2 space-y-2 text-sm">
                  {(feedbackData?.items ?? []).map((f) => (
                    <li key={f.id} className="rounded border p-2">
                      <div className="font-medium">{f.subject} ({f.type})</div>
                      <div className="text-xs text-gray-500">Rating: {f.rating ?? '-'} · Status: {f.status}</div>
                      <p>{f.description}</p>
                    </li>
                  ))}
                </ul>
              </div>
            )}
            <div className="mt-4 flex justify-end">
              <button onClick={() => setViewing(null)} className="rounded border px-3 py-2">Close</button>
            </div>
          </div>
        </div>
      )}

      {showActivityForm && viewing && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <form onSubmit={(e) => {
            e.preventDefault()
            const fd = new FormData(e.currentTarget)
            const payload = {
              activityType: Number(fd.get('activityType')),
              subject: fd.get('subject'),
              description: fd.get('description') || null,
              activityDate: new Date(fd.get('activityDate')).toISOString(),
              assignedToUserId: fd.get('assignedToUserId') || null,
            }
            activityMutation.mutate(payload)
          }} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">{editingActivity ? 'Edit Activity' : 'Add Activity'}</h3>
            <div className="space-y-3">
              <select name="activityType" defaultValue={editingActivity?.activityType ?? 0} className="w-full rounded border px-3 py-2" required>
                <option value="0">Note</option>
                <option value="1">PhoneCall</option>
                <option value="2">Visit</option>
                <option value="3">Complaint</option>
                <option value="4">Feedback</option>
                <option value="5">FollowUp</option>
                <option value="6">Other</option>
              </select>
              <input name="subject" defaultValue={editingActivity?.subject ?? ''} placeholder="Subject" maxLength={200} required className="w-full rounded border px-3 py-2" />
              <textarea name="description" defaultValue={editingActivity?.description ?? ''} placeholder="Description" maxLength={2000} className="w-full rounded border px-3 py-2" />
              <input name="activityDate" type="datetime-local" defaultValue={editingActivity ? new Date(editingActivity.activityDate).toISOString().slice(0,16) : new Date().toISOString().slice(0,16)} required className="w-full rounded border px-3 py-2" />
              <input name="assignedToUserId" defaultValue={editingActivity?.assignedToUserId ?? ''} placeholder="Assigned user id (optional)" className="w-full rounded border px-3 py-2" />
            </div>
            <div className="mt-4 flex justify-end gap-2">
              <button type="button" onClick={() => { setShowActivityForm(false); setEditingActivity(null) }} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" disabled={activityMutation.isPending} className="rounded bg-primary px-3 py-2 text-white disabled:opacity-50">Save</button>
            </div>
            {activityMutation.isError && <p className="mt-2 text-sm text-red-600">{activityMutation.error?.message}</p>}
          </form>
        </div>
      )}

      {showFeedbackForm && viewing && (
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
            }
            feedbackMutation.mutate(payload)
          }} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">Add Feedback</h3>
            <div className="space-y-3">
              <select name="type" defaultValue={0} className="w-full rounded border px-3 py-2">
                <option value={0}>Feedback</option>
                <option value={1}>Complaint</option>
              </select>
              <input name="subject" placeholder="Subject" required className="w-full rounded border px-3 py-2" />
              <textarea name="description" placeholder="Description" required className="w-full rounded border px-3 py-2" />
              <input name="rating" type="number" min="1" max="5" placeholder="Rating 1-5 (optional)" className="w-full rounded border px-3 py-2" />
              <select name="category" defaultValue={5} className="w-full rounded border px-3 py-2">
                <option value={0}>Product</option>
                <option value={1}>Service</option>
                <option value={2}>Staff</option>
                <option value={3}>Pricing</option>
                <option value={4}>Delivery</option>
                <option value={5}>Other</option>
              </select>
            </div>
            <div className="mt-4 flex justify-end gap-2">
              <button type="button" onClick={() => setShowFeedbackForm(false)} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" disabled={feedbackMutation.isPending} className="rounded bg-primary px-3 py-2 text-white disabled:opacity-50">Save</button>
            </div>
            {feedbackMutation.isError && <p className="mt-2 text-sm text-red-600">{feedbackMutation.error?.message}</p>}
          </form>
        </div>
      )}

    </div>
  )
}