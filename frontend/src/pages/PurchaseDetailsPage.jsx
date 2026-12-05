import { useParams } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { formatETB } from '../utils/format'
import { getPurchase, orderPurchase, cancelPurchase, receivePurchase, getReceivings } from '../services/purchaseService'
import { getStock } from '../services/inventoryService'

export default function PurchaseDetailsPage() {
  const { id } = useParams()
  const { user } = useAuth()
  const qc = useQueryClient()
  const canManage = user?.role === ROLE.Administrator || user?.role === ROLE.Manager
  const canReceive = canManage || user?.role === ROLE.InventoryStaff

  const { data: po, isLoading } = useQuery({ queryKey: ['purchase', id], queryFn: () => getPurchase(id) })
  const { data: receivings } = useQuery({ queryKey: ['receivings', id], queryFn: () => getReceivings(id) })

  const [receiveItems, setReceiveItems] = useState([])

  const orderMutation = useMutation({ mutationFn: () => orderPurchase(id), onSuccess: () => qc.invalidateQueries({ queryKey: ['purchase', id] }) })
  const cancelMutation = useMutation({ mutationFn: () => cancelPurchase(id), onSuccess: () => qc.invalidateQueries({ queryKey: ['purchase', id] }) })
  const receiveMutation = useMutation({
    mutationFn: () => receivePurchase(id, { items: receiveItems }),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['purchase', id] })
      qc.invalidateQueries({ queryKey: ['receivings', id] })
      qc.invalidateQueries({ queryKey: ['inventory-stock'] })
      setReceiveItems([])
    },
  })

  if (isLoading) return <p>Loading...</p>
  if (!po) return <p>Not found.</p>

  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">{po.purchaseNumber}</h1>
      <div className="rounded border bg-white p-4">
        <p>Supplier: {po.supplierName}</p>
        <p>Status: {po.status}</p>
        <p>Date: {new Date(po.purchaseDate).toLocaleDateString()}</p>
        <p>Total: {formatETB(po.totalAmount)}</p>
        <p>Subtotal: {formatETB(po.subtotal)}</p>
        <p>Discount: {formatETB(po.discountAmount)}</p>
      </div>

      <table className="w-full text-sm">
        <thead><tr className="border-b text-left"><th className="py-2">Product</th><th>Ordered</th><th>Received</th><th>Remaining</th><th>Unit Cost</th><th>Line Total</th></tr></thead>
        <tbody>
          {po.items.map((i) => (
            <tr key={i.id} className="border-b">
              <td className="py-2">{i.productName}</td>
              <td>{i.orderedQuantity}</td>
              <td>{i.receivedQuantity}</td>
              <td>{i.remainingQuantity}</td>
              <td>{formatETB(i.unitCost)}</td>
              <td>{formatETB(i.lineTotal)}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <h2 className="text-lg font-semibold">Receiving History</h2>
      {(receivings ?? []).map((r) => (
        <div key={r.id} className="rounded border bg-white p-3 text-sm">
          <p>{r.receivingNumber} - {new Date(r.receivedAt).toLocaleString()}</p>
          <ul className="ml-4 list-disc">
            {r.items.map((it) => <li key={it.id}>{it.quantityReceived} @ {formatETB(it.unitCostSnapshot)}</li>)}
          </ul>
        </div>
      ))}

      {canReceive && (po.status === 'Ordered' || po.status === 'PartiallyReceived') && (
        <div className="rounded border bg-white p-4">
          <h3 className="font-medium">Receive</h3>
          {po.items.filter((i) => i.remainingQuantity > 0).map((i) => (
            <div key={i.id} className="flex items-center gap-2 mt-2">
              <span className="flex-1">{i.productName} (remaining {i.remainingQuantity})</span>
              <input
                type="number"
                className="w-24 rounded border px-2 py-1"
                onChange={(e) => {
                  const qty = Number(e.target.value)
                  const existing = receiveItems.find((r) => r.productId === i.productId)
                  if (existing) {
                    setReceiveItems(receiveItems.map((r) => r.productId === i.productId ? { ...r, quantity: qty } : r))
                  } else {
                    setReceiveItems([...receiveItems, { productId: i.productId, quantity: qty }])
                  }
                }}
              />
            </div>
          ))}
          <button onClick={() => receiveMutation.mutate()} className="mt-3 rounded bg-primary px-3 py-2 text-white">Receive</button>
          {receiveMutation.isError && <p className="text-red-600">{receiveMutation.error?.response?.data?.message}</p>}
        </div>
      )}

      {canManage && po.status === 'Draft' && (
        <button onClick={() => orderMutation.mutate()} className="rounded bg-primary px-3 py-2 text-white">Order</button>
      )}
      {canManage && (po.status === 'Ordered' || po.status === 'PartiallyReceived') && (
        <button onClick={() => cancelMutation.mutate()} className="rounded border px-3 py-2">Cancel</button>
      )}
    </div>
  )
}