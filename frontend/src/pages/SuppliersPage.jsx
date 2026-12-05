import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getSuppliers, createSupplier, updateSupplier, deactivateSupplier } from '../services/supplierService'

const schema = z.object({
  name: z.string().min(1).max(200),
  contactPerson: z.string().max(100).optional().or(z.literal('')),
  phone: z.string().max(30).optional().or(z.literal('')),
  email: z.string().email().max(200).optional().or(z.literal('')),
  address: z.string().max(500).optional().or(z.literal('')),
  notes: z.string().max(1000).optional().or(z.literal('')),
  isActive: z.boolean().optional(),
})

export default function SuppliersPage() {
  const { user } = useAuth()
  const qc = useQueryClient()
  const [page, setPage] = useState(1)
  const [search, setSearch] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)

  const canManage = user?.role === ROLE.Administrator || user?.role === ROLE.Manager

  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['suppliers', page, search],
    queryFn: () => getSuppliers({ search, page, pageSize: 20 }),
  })

  const { register, handleSubmit, reset, formState: { errors } } = useForm({
    resolver: zodResolver(schema),
    defaultValues: editing || { name: '', contactPerson: '', phone: '', email: '', address: '', notes: '', isActive: true },
  })

  const createMutation = useMutation({
    mutationFn: createSupplier,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['suppliers'] }); setShowForm(false); setEditing(null); reset() },
  })
  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateSupplier(id, payload),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['suppliers'] }); setShowForm(false); setEditing(null); reset() },
  })

  if (user?.role === ROLE.Cashier) {
    return <p className="text-red-600">You are not authorized to view suppliers.</p>
  }

  return (
    <div>
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Suppliers</h1>
        {canManage && <button onClick={() => { setEditing(null); reset(); setShowForm(true) }} className="rounded bg-primary px-3 py-2 text-sm text-white">Add Supplier</button>}
      </div>
      <div className="mt-3">
        <input value={search} onChange={(e) => { setSearch(e.target.value); setPage(1) }} placeholder="Search suppliers..." className="rounded border px-2 py-1" />
      </div>
      {isLoading && <p className="mt-4">Loading...</p>}
      {isError && <p className="mt-4 text-red-600">{error?.message}</p>}
      {!isLoading && (data?.items ?? []).length === 0 && <p className="mt-4 text-gray-500">No suppliers found.</p>}
      <table className="mt-4 w-full text-sm">
        <thead>
          <tr className="border-b text-left">
            <th className="py-2">Name</th>
            <th>Contact</th>
            <th>Phone</th>
            <th>Email</th>
            <th>Status</th>
            {canManage && <th>Actions</th>}
          </tr>
        </thead>
        <tbody>
          {(data?.items ?? []).map((s) => (
            <tr key={s.id} className="border-b">
              <td className="py-2">{s.name}</td>
              <td>{s.contactPerson}</td>
              <td>{s.phone}</td>
              <td>{s.email}</td>
              <td>{s.isActive ? 'Active' : 'Inactive'}</td>
              {canManage && (
                <td>
                  <button onClick={() => { setEditing(s); reset(s); setShowForm(true) }} className="text-primary">Edit</button>
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>

      {showForm && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <form onSubmit={handleSubmit((values) => {
            const payload = {
              name: values.name,
              contactPerson: values.contactPerson || null,
              phone: values.phone || null,
              email: values.email || null,
              address: values.address || null,
              notes: values.notes || null,
            }
            if (editing) {
              payload.isActive = values.isActive
              updateMutation.mutate({ id: editing.id, payload })
            } else {
              createMutation.mutate(payload)
            }
          })} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h3 className="mb-3 text-lg font-semibold text-primary-dark">{editing ? 'Edit Supplier' : 'Add Supplier'}</h3>
            <div className="space-y-3">
              <input {...register('name')} placeholder="Name" className="w-full rounded border px-3 py-2" />
              {errors.name && <p className="text-xs text-red-600">{errors.name.message}</p>}
              <input {...register('contactPerson')} placeholder="Contact person" className="w-full rounded border px-3 py-2" />
              <input {...register('phone')} placeholder="Phone" className="w-full rounded border px-3 py-2" />
              <input {...register('email')} placeholder="Email" className="w-full rounded border px-3 py-2" />
              {errors.email && <p className="text-xs text-red-600">{errors.email.message}</p>}
              <textarea {...register('address')} placeholder="Address" className="w-full rounded border px-3 py-2" />
              <textarea {...register('notes')} placeholder="Notes" className="w-full rounded border px-3 py-2" />
              {editing && (
                <label className="flex items-center gap-2 text-sm">
                  <input type="checkbox" {...register('isActive')} /> Active
                </label>
              )}
            </div>
            <div className="mt-4 flex justify-end gap-2">
              <button type="button" onClick={() => { setShowForm(false); setEditing(null) }} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" className="rounded bg-primary px-3 py-2 text-white">Save</button>
            </div>
            {(createMutation.isError || updateMutation.isError) && (
              <p className="mt-2 text-sm text-red-600">{(createMutation.error || updateMutation.error)?.message}</p>
            )}
          </form>
        </div>
      )}
    </div>
  )
}