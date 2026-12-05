import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getDiscounts, createDiscount, updateDiscount } from '../services/discountService'

const schema = z.object({
  name: z.string().min(1).max(200),
  type: z.coerce.number(),
  scope: z.coerce.number(),
  value: z.coerce.number().positive(),
  startDate: z.string().min(1),
  endDate: z.string().min(1),
  isActive: z.boolean().optional(),
  maxDiscount: z.coerce.number().nonnegative().optional().or(z.literal('')),
})

export default function DiscountsPage() {
  const { user } = useAuth()
  const qc = useQueryClient()
  const [page, setPage] = useState(1)
  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)

  const { data, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['discounts', page],
    queryFn: () => getDiscounts({ page, pageSize: 20 }),
  })

  const createMutation = useMutation({
    mutationFn: createDiscount,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['discounts'] }); setShowForm(false); setEditing(null) },
  })
  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateDiscount(id, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['discounts'] }); setShowForm(false); setEditing(null) },
  })

  const { register, handleSubmit, reset, formState: { errors } } = useForm({
    resolver: zodResolver(schema),
    defaultValues: editing || { type: 0, scope: 0, isActive: true },
  })

  const onSubmit = (values) => {
    const payload = {
      name: values.name,
      type: Number(values.type),
      scope: Number(values.scope),
      value: Number(values.value),
      startDate: new Date(values.startDate).toISOString(),
      endDate: new Date(values.endDate).toISOString(),
      isActive: values.isActive ?? true,
      maxDiscount: values.maxDiscount === '' ? null : Number(values.maxDiscount),
    }
    if (editing) updateMutation.mutate({ id: editing.id, payload })
    else createMutation.mutate(payload)
  }

  const canEdit = user?.role === ROLE.Administrator || user?.role === ROLE.Manager

  if (user?.role === ROLE.InventoryStaff) {
    return <p className="text-red-600">You are not authorized to view discounts.</p>
  }

  return (
    <div>
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Discounts</h1>
        {canEdit && <button onClick={() => { setEditing(null); reset({ type: 0, scope: 0, isActive: true }); setShowForm(true) }} className="rounded bg-primary px-3 py-2 text-sm text-white">Add Discount</button>}
      </div>
      {isLoading && <p className="mt-4">Loading...</p>}
      {isError && <p className="mt-4 text-red-600">{error?.message}</p>}
      {!isLoading && (data?.items ?? []).length === 0 && <p className="mt-4 text-gray-500">No discounts found.</p>}
      <ul className="mt-4 space-y-2">
        {(data?.items ?? []).map((d) => (
          <li key={d.id} className="rounded border bg-white p-3 text-sm">
            <div className="flex justify-between">
              <span className="font-medium">{d.name}</span>
              <span>{d.type === 0 ? 'Percentage' : 'Fixed'} {d.value}{d.type === 0 ? '%' : ' ETB'}</span>
            </div>
            <div className="text-xs text-gray-500">Scope: {d.scope} · Active: {String(d.isActive)} · {new Date(d.startDate).toLocaleDateString()} - {new Date(d.endDate).toLocaleDateString()}</div>
            {canEdit && <button onClick={() => { setEditing(d); reset(d); setShowForm(true) }} className="mt-2 text-xs text-primary">Edit</button>}
          </li>
        ))}
      </ul>
      {showForm && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <form onSubmit={handleSubmit(onSubmit)} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">{editing ? 'Edit Discount' : 'Add Discount'}</h3>
            <div className="space-y-3">
              <input {...register('name')} placeholder="Name" className="w-full rounded border px-3 py-2" />
              {errors.name && <p className="text-xs text-red-600">{errors.name.message}</p>}
              <select {...register('type')} className="w-full rounded border px-3 py-2">
                <option value={0}>Percentage</option>
                <option value={1}>FixedAmount</option>
              </select>
              <select {...register('scope')} className="w-full rounded border px-3 py-2" disabled>
                <option value={0}>Sale</option>
              </select>
              <input {...register('value')} type="number" step="0.01" placeholder="Value" className="w-full rounded border px-3 py-2" />
              {errors.value && <p className="text-xs text-red-600">{errors.value.message}</p>}
              <input {...register('startDate')} type="datetime-local" className="w-full rounded border px-3 py-2" />
              <input {...register('endDate')} type="datetime-local" className="w-full rounded border px-3 py-2" />
              {errors.endDate && <p className="text-xs text-red-600">{errors.endDate.message}</p>}
              <input {...register('maxDiscount')} type="number" step="0.01" placeholder="Max discount (optional)" className="w-full rounded border px-3 py-2" />
              <label className="flex items-center gap-2 text-sm"><input {...register('isActive')} type="checkbox" /> Active</label>
            </div>
            <div className="mt-4 flex justify-end gap-2">
              <button type="button" onClick={() => { setShowForm(false); setEditing(null) }} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" disabled={createMutation.isPending || updateMutation.isPending} className="rounded bg-primary px-3 py-2 text-white disabled:opacity-50">Save</button>
            </div>
            {(createMutation.isError || updateMutation.isError) && <p className="mt-2 text-sm text-red-600">{(createMutation.error || updateMutation.error)?.message}</p>}
          </form>
        </div>
      )}
    </div>
  )
}