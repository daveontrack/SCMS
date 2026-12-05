import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getCategories, createCategory, updateCategory, deactivateCategory } from '../services/categoryService'

const schema = z.object({
  name: z.string().min(2),
  description: z.string().optional(),
})

export default function CategoriesPage() {
  const { user } = useAuth()
  const canEdit = user?.role === ROLE.Administrator || user?.role === ROLE.Manager
  const qc = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)

  const { data, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['categories', 'all'],
    queryFn: () => getCategories(true),
  })

  const createMutation = useMutation({
    mutationFn: createCategory,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['categories'] })
      setShowForm(false)
    },
  })

  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateCategory(id, payload),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['categories'] })
      setEditing(null)
      setShowForm(false)
    },
  })

  const deactivateMutation = useMutation({
    mutationFn: deactivateCategory,
    onSuccess: () => qc.invalidateQueries({ queryKey: ['categories'] }),
  })

  const { register, handleSubmit, reset, formState: { errors } } = useForm({
    resolver: zodResolver(schema),
    defaultValues: editing || {},
  })

  const onSubmit = (values) => {
    if (editing) updateMutation.mutate({ id: editing.id, payload: values })
    else createMutation.mutate(values)
  }

  const items = data ?? []

  return (
    <div>
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Categories</h1>
        {canEdit && (
          <button onClick={() => { setEditing(null); reset({}); setShowForm(true) }} className="rounded bg-primary px-3 py-2 text-sm text-white">
            Add Category
          </button>
        )}
      </div>

      {isLoading && <p className="mt-4 text-gray-500">Loading...</p>}
      {isError && (
        <div className="mt-4 text-red-600">
          {error?.response?.data?.message || 'Failed to load categories.'}
          <button onClick={() => refetch()} className="ml-2 underline">Retry</button>
        </div>
      )}

      {!isLoading && !isError && items.length === 0 && <p className="mt-4 text-gray-500">No categories found.</p>}

      {items.length > 0 && (
        <div className="mt-4 overflow-x-auto rounded border bg-white">
          <table className="min-w-full text-sm">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-3 py-2 text-left">Name</th>
                <th className="px-3 py-2 text-left">Description</th>
                <th className="px-3 py-2 text-left">Status</th>
                {canEdit && <th className="px-3 py-2 text-left">Actions</th>}
              </tr>
            </thead>
            <tbody>
              {items.map((c) => (
                <tr key={c.id} className="border-t">
                  <td className="px-3 py-2">{c.name}</td>
                  <td className="px-3 py-2">{c.description}</td>
                  <td className="px-3 py-2">{c.isActive ? 'Active' : 'Inactive'}</td>
                  {canEdit && (
                    <td className="px-3 py-2">
                      <button onClick={() => { setEditing(c); reset({ name: c.name, description: c.description }); setShowForm(true) }} className="mr-2 text-primary">
                        Edit
                      </button>
                      {c.isActive && (
                        <button onClick={() => deactivateMutation.mutate(c.id)} className="text-red-600">
                          Deactivate
                        </button>
                      )}
                    </td>
                  )}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40">
          <form onSubmit={handleSubmit(onSubmit)} className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h2 className="mb-4 text-lg font-semibold text-primary-dark">{editing ? 'Edit Category' : 'Add Category'}</h2>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Name</label>
              <input className="w-full rounded border px-3 py-2" {...register('name')} />
              {errors.name && <p className="mt-1 text-sm text-red-600">{errors.name.message}</p>}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Description</label>
              <textarea className="w-full rounded border px-3 py-2" {...register('description')} />
            </div>
            <div className="flex justify-end gap-2">
              <button type="button" onClick={() => setShowForm(false)} className="rounded border px-3 py-2">Cancel</button>
              <button type="submit" className="rounded bg-primary px-3 py-2 text-white">Save</button>
            </div>
          </form>
        </div>
      )}
    </div>
  )
}