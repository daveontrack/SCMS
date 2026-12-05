import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getProducts, createProduct, updateProduct, deactivateProduct } from '../services/productService'
import { getCategories } from '../services/categoryService'
import { formatETB } from '../utils/format'

const productSchema = z.object({
  sku: z.string().min(1),
  name: z.string().min(1),
  categoryId: z.string().uuid(),
  unit: z.string().min(1),
  costPrice: z.coerce.number().min(0),
  sellingPrice: z.coerce.number().min(0),
})

export default function ProductsPage() {
  const { user } = useAuth()
  const canEdit = user?.role === ROLE.Administrator || user?.role === ROLE.Manager
  const qc = useQueryClient()

  const [search, setSearch] = useState('')
  const [categoryId, setCategoryId] = useState('')
  const [isActive, setIsActive] = useState('')
  const [page, setPage] = useState(1)
  const [editing, setEditing] = useState(null)
  const [showForm, setShowForm] = useState(false)
  const [viewing, setViewing] = useState(null)

  const { data: categories } = useQuery({
    queryKey: ['categories'],
    queryFn: () => getCategories(true),
  })

  const { data, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['products', search, categoryId, isActive, page],
    queryFn: () =>
      getProducts({
        search: search || undefined,
        categoryId: categoryId || undefined,
        isActive: isActive === '' ? undefined : isActive === 'true',
        page,
        pageSize: 20,
      }),
  })

  const createMutation = useMutation({
    mutationFn: createProduct,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['products'] })
      setShowForm(false)
    },
  })

  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateProduct(id, payload),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['products'] })
      setEditing(null)
      setShowForm(false)
    },
  })

  const deactivateMutation = useMutation({
    mutationFn: deactivateProduct,
    onSuccess: () => qc.invalidateQueries({ queryKey: ['products'] }),
  })

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm({
    resolver: zodResolver(productSchema),
    defaultValues: editing || {},
  })

  const onSubmit = (values) => {
    if (editing) {
      updateMutation.mutate({ id: editing.id, payload: values })
    } else {
      createMutation.mutate(values)
    }
  }

  const openCreate = () => {
    setEditing(null)
    reset({})
    setShowForm(true)
  }

  const openEdit = (p) => {
    setEditing(p)
    reset({
      sku: p.sku,
      name: p.name,
      categoryId: p.categoryId,
      unit: p.unit,
      costPrice: p.costPrice,
      sellingPrice: p.sellingPrice,
    })
    setShowForm(true)
  }

  const items = data?.items ?? []
  const totalPages = Math.ceil((data?.totalCount ?? 0) / 20)

  return (
    <div>
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Products</h1>
        {canEdit && (
          <button
            onClick={openCreate}
            className="rounded bg-primary px-3 py-2 text-sm text-white"
          >
            Add Product
          </button>
        )}
      </div>

      <div className="mt-4 flex flex-wrap gap-2">
        <input
          placeholder="Search"
          value={search}
          onChange={(e) => {
            setSearch(e.target.value)
            setPage(1)
          }}
          className="rounded border px-3 py-2"
        />
        <select
          value={categoryId}
          onChange={(e) => {
            setCategoryId(e.target.value)
            setPage(1)
          }}
          className="rounded border px-3 py-2"
        >
          <option value="">All categories</option>
          {categories?.map((c) => (
            <option key={c.id} value={c.id}>
              {c.name}
            </option>
          ))}
        </select>
        <select
          value={isActive}
          onChange={(e) => {
            setIsActive(e.target.value)
            setPage(1)
          }}
          className="rounded border px-3 py-2"
        >
          <option value="">All status</option>
          <option value="true">Active</option>
          <option value="false">Inactive</option>
        </select>
      </div>

      {isLoading && <p className="mt-4 text-gray-500">Loading...</p>}
      {isError && (
        <div className="mt-4 text-red-600">
          {error?.response?.data?.message || 'Failed to load products.'}
          <button onClick={() => refetch()} className="ml-2 underline">
            Retry
          </button>
        </div>
      )}

      {!isLoading && !isError && items.length === 0 && (
        <p className="mt-4 text-gray-500">No products found.</p>
      )}

      {items.length > 0 && (
        <div className="mt-4 overflow-x-auto rounded border bg-white">
          <table className="min-w-full text-sm">
            <thead className="bg-gray-50">
              <tr>
                <th className="px-3 py-2 text-left">SKU</th>
                <th className="px-3 py-2 text-left">Name</th>
                <th className="px-3 py-2 text-left">Category</th>
                <th className="px-3 py-2 text-left">Unit</th>
                {canEdit && <th className="px-3 py-2 text-left">Cost</th>}
                <th className="px-3 py-2 text-left">Price</th>
                <th className="px-3 py-2 text-left">Status</th>
                <th className="px-3 py-2 text-left">Actions</th>
              </tr>
            </thead>
            <tbody>
              {items.map((p) => (
                <tr key={p.id} className="border-t">
                  <td className="px-3 py-2">{p.sku}</td>
                  <td className="px-3 py-2">{p.name}</td>
                  <td className="px-3 py-2">{p.categoryName}</td>
                  <td className="px-3 py-2">{p.unit}</td>
                  {canEdit && <td className="px-3 py-2">{formatETB(p.costPrice)}</td>}
                  <td className="px-3 py-2">{formatETB(p.sellingPrice)}</td>
                  <td className="px-3 py-2">{p.isActive ? 'Active' : 'Inactive'}</td>
                  <td className="px-3 py-2">
                    <button onClick={() => setViewing(p)} className="mr-2 text-primary">
                      View
                    </button>
                    {canEdit && (
                      <>
                        <button
                          onClick={() => openEdit(p)}
                          className="mr-2 text-primary"
                        >
                          Edit
                        </button>
                      {p.isActive && (
                        <button
                          onClick={() => deactivateMutation.mutate(p.id)}
                          className="text-red-600"
                        >
                          Deactivate
                        </button>
                      )}
                      </>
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
          <button
            disabled={page <= 1}
            onClick={() => setPage((p) => p - 1)}
            className="rounded border px-3 py-1 disabled:opacity-50"
          >
            Prev
          </button>
          <span className="px-2 py-1 text-sm">
            Page {page} of {totalPages}
          </span>
          <button
            disabled={page >= totalPages}
            onClick={() => setPage((p) => p + 1)}
            className="rounded border px-3 py-1 disabled:opacity-50"
          >
            Next
          </button>
        </div>
      )}

      {showForm && (
        <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40">
          <form
            onSubmit={handleSubmit(onSubmit)}
            className="w-full max-w-md rounded-lg bg-white p-6 shadow"
          >
            <h2 className="mb-4 text-lg font-semibold text-primary-dark">
              {editing ? 'Edit Product' : 'Add Product'}
            </h2>
            <div className="mb-3">
              <label className="mb-1 block text-sm">SKU</label>
              <input className="w-full rounded border px-3 py-2" {...register('sku')} />
              {errors.sku && <p className="mt-1 text-sm text-red-600">{errors.sku.message}</p>}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Name</label>
              <input className="w-full rounded border px-3 py-2" {...register('name')} />
              {errors.name && <p className="mt-1 text-sm text-red-600">{errors.name.message}</p>}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Category</label>
              <select className="w-full rounded border px-3 py-2" {...register('categoryId')}>
                <option value="">Select</option>
                {categories?.map((c) => (
                  <option key={c.id} value={c.id}>
                    {c.name}
                  </option>
                ))}
              </select>
              {errors.categoryId && (
                <p className="mt-1 text-sm text-red-600">{errors.categoryId.message}</p>
              )}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Unit</label>
              <input className="w-full rounded border px-3 py-2" {...register('unit')} />
              {errors.unit && <p className="mt-1 text-sm text-red-600">{errors.unit.message}</p>}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Cost Price</label>
              <input type="number" step="0.01" className="w-full rounded border px-3 py-2" {...register('costPrice')} />
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Selling Price</label>
              <input type="number" step="0.01" className="w-full rounded border px-3 py-2" {...register('sellingPrice')} />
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
              <button type="button" onClick={() => setShowForm(false)} className="rounded border px-3 py-2">
                Cancel
              </button>
              <button type="submit" className="rounded bg-primary px-3 py-2 text-white">
                Save
              </button>
            </div>
          </form>
        </div>
      )}
      {viewing && (
        <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40">
          <div className="w-full max-w-md rounded-lg bg-white p-6 shadow">
            <h2 className="mb-4 text-lg font-semibold text-primary-dark">Product Details</h2>
            <dl className="space-y-2 text-sm">
              <div><dt className="font-medium">SKU</dt><dd>{viewing.sku}</dd></div>
              <div><dt className="font-medium">Name</dt><dd>{viewing.name}</dd></div>
              <div><dt className="font-medium">Category</dt><dd>{viewing.categoryName}</dd></div>
              <div><dt className="font-medium">Unit</dt><dd>{viewing.unit}</dd></div>
              {canEdit && <div><dt className="font-medium">Cost</dt><dd>{formatETB(viewing.costPrice)}</dd></div>}
              <div><dt className="font-medium">Price</dt><dd>{formatETB(viewing.sellingPrice)}</dd></div>
              <div><dt className="font-medium">Status</dt><dd>{viewing.isActive ? 'Active' : 'Inactive'}</dd></div>
            </dl>
            <div className="mt-4 flex justify-end">
              <button onClick={() => setViewing(null)} className="rounded border px-3 py-2">Close</button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}