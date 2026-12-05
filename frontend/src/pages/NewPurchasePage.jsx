import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { formatETB } from '../utils/format'
import { createPurchase } from '../services/purchaseService'
import { getSuppliers } from '../services/supplierService'
import { getProducts } from '../services/productService'

export default function NewPurchasePage() {
  const { user } = useAuth()
  const navigate = useNavigate()
  const qc = useQueryClient()
  const [supplierId, setSupplierId] = useState('')
  const [items, setItems] = useState([{ productId: '', quantity: 1, unitCost: 0 }])

  const { data: suppliers } = useQuery({ queryKey: ['suppliers-all'], queryFn: () => getSuppliers({ page: 1, pageSize: 100 }) })
  const { data: products } = useQuery({ queryKey: ['products-all'], queryFn: () => getProducts({ page: 1, pageSize: 100 }) })

  const mutation = useMutation({
    mutationFn: createPurchase,
    onSuccess: (po) => { qc.invalidateQueries({ queryKey: ['purchases'] }); navigate(`/app/purchases/${po.id}`) },
  })

  if (user?.role !== ROLE.Administrator && user?.role !== ROLE.Manager) {
    return <p className="text-red-600">Not authorized.</p>
  }

  const subtotal = items.reduce((s, i) => s + (Number(i.quantity) || 0) * (Number(i.unitCost) || 0), 0)

  return (
    <form onSubmit={(e) => {
      e.preventDefault()
      mutation.mutate({
        supplierId,
        items: items.map((i) => ({ productId: i.productId, quantity: Number(i.quantity), unitCost: Number(i.unitCost) })),
      })
    }} className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">New Purchase</h1>
      <select value={supplierId} onChange={(e) => setSupplierId(e.target.value)} className="rounded border px-3 py-2">
        <option value="">Select supplier</option>
        {(suppliers?.items ?? []).map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
      </select>
      {items.map((item, idx) => (
        <div key={idx} className="flex gap-2">
          <select value={item.productId} onChange={(e) => {
            const next = [...items]; next[idx].productId = e.target.value; setItems(next)
          }} className="rounded border px-2 py-1">
            <option value="">Product</option>
            {(products?.items ?? []).map((p) => <option key={p.id} value={p.id}>{p.name}</option>)}
          </select>
          <input type="number" value={item.quantity} onChange={(e) => { const next = [...items]; next[idx].quantity = e.target.value; setItems(next) }} className="w-24 rounded border px-2 py-1" />
          <input type="number" value={item.unitCost} onChange={(e) => { const next = [...items]; next[idx].unitCost = e.target.value; setItems(next) }} className="w-24 rounded border px-2 py-1" />
          <button type="button" onClick={() => setItems(items.filter((_, i) => i !== idx))} className="rounded border px-2 py-1">Remove</button>
        </div>
      ))}
      <button type="button" onClick={() => setItems([...items, { productId: '', quantity: 1, unitCost: 0 }])} className="rounded border px-3 py-2">Add Item</button>
      <p>Subtotal: {formatETB(subtotal)}</p>
      <button type="submit" className="rounded bg-primary px-4 py-2 text-white">Create</button>
      {mutation.isError && <p className="text-red-600">{mutation.error?.response?.data?.message}</p>}
    </form>
  )
}