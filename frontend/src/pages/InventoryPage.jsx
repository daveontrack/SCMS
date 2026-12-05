import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { getStock, getMovements, recordAdjustment, reverseMovement, getLowStock, setThreshold, reconcile } from '../services/inventoryService'

const MOVEMENT_TYPES = ['OpeningStock','StockIncrease','StockDecrease','StockCorrection','DamagedGoods','ExpiredGoods','StockReturn','Reversal']

export default function InventoryPage() {
  const { user } = useAuth()
  const qc = useQueryClient()
  const [tab, setTab] = useState('stock')
  const [page, setPage] = useState(1)
  const [lowStockOnly, setLowStockOnly] = useState(false)
  const [movementType, setMovementType] = useState('')
  const [adjustForm, setAdjustForm] = useState({ productId: '', movementType: 'StockIncrease', quantity: 1, reason: '' })
  const [thresholdForm, setThresholdForm] = useState({ productId: '', value: '' })
  const [reverseId, setReverseId] = useState('')
  const [reverseReason, setReverseReason] = useState('')

  const canManage = user?.role === ROLE.Administrator || user?.role === ROLE.Manager
  const canAdjust = user?.role === ROLE.Administrator || user?.role === ROLE.Manager || user?.role === ROLE.InventoryStaff
  const canMovements = user?.role === ROLE.Administrator || user?.role === ROLE.Manager || user?.role === ROLE.InventoryStaff
  const canReverse = canManage
  const canThreshold = canManage
  const canReconcile = canManage

  const { data: stockData, isLoading: stockLoading } = useQuery({
    queryKey: ['inventory-stock', page, lowStockOnly],
    queryFn: () => getStock({ lowStock: lowStockOnly || undefined, page, pageSize: 20 }),
  })

  const { data: movementsData, isLoading: movLoading } = useQuery({
    queryKey: ['inventory-movements', page, movementType],
    queryFn: () => getMovements({ movementType: movementType === '' ? undefined : MOVEMENT_TYPES.indexOf(movementType), page, pageSize: 20 }),
    enabled: canMovements,
  })

  const { data: lowStockData } = useQuery({
    queryKey: ['inventory-low-stock'],
    queryFn: getLowStock,
  })

  const { data: reconcileData } = useQuery({
    queryKey: ['inventory-reconcile'],
    queryFn: reconcile,
    enabled: canReconcile,
  })

  const adjustMutation = useMutation({
    mutationFn: recordAdjustment,
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['inventory-stock'] }); qc.invalidateQueries({ queryKey: ['inventory-movements'] }); qc.invalidateQueries({ queryKey: ['inventory-low-stock'] }) },
  })
  const reverseMutation = useMutation({
    mutationFn: ({ id, reason }) => reverseMovement(id, reason),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['inventory-stock'] }); qc.invalidateQueries({ queryKey: ['inventory-movements'] }) },
  })
  const thresholdMutation = useMutation({
    mutationFn: ({ productId, value }) => setThreshold(productId, value === '' ? null : Number(value)),
    onSuccess: () => { qc.invalidateQueries({ queryKey: ['inventory-stock'] }) },
  })

  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">Inventory</h1>
      <div className="flex gap-2">
        <button onClick={() => setTab('stock')} className={`rounded px-3 py-1 ${tab === 'stock' ? 'bg-primary text-white' : 'border'}`}>Stock</button>
        {canMovements && <button onClick={() => setTab('movements')} className={`rounded px-3 py-1 ${tab === 'movements' ? 'bg-primary text-white' : 'border'}`}>Movements</button>}
        {canAdjust && <button onClick={() => setTab('adjust')} className={`rounded px-3 py-1 ${tab === 'adjust' ? 'bg-primary text-white' : 'border'}`}>Adjust</button>}
        <button onClick={() => setTab('lowstock')} className={`rounded px-3 py-1 ${tab === 'lowstock' ? 'bg-primary text-white' : 'border'}`}>Low Stock</button>
        {canReconcile && <button onClick={() => setTab('reconcile')} className={`rounded px-3 py-1 ${tab === 'reconcile' ? 'bg-primary text-white' : 'border'}`}>Reconcile</button>}
      </div>

      {tab === 'stock' && (
        <div>
          <label className="text-sm">
            <input type="checkbox" checked={lowStockOnly} onChange={(e) => { setLowStockOnly(e.target.checked); setPage(1) }} /> Low stock only
          </label>
          {stockLoading && <p>Loading...</p>}
          <table className="mt-3 w-full text-sm">
            <thead><tr className="border-b text-left"><th className="py-2">Product</th><th>SKU</th><th>Unit</th><th>Stock</th><th>Threshold</th><th>Status</th></tr></thead>
            <tbody>
              {(stockData?.items ?? []).map((s) => (
                <tr key={s.productId} className="border-b">
                  <td className="py-2">{s.name}</td>
                  <td>{s.sku}</td>
                  <td>{s.unit}</td>
                  <td>{s.currentStock}</td>
                  <td>{s.lowStockThreshold ?? '-'}</td>
                  <td>{s.isLowStock ? 'Low' : 'OK'}</td>
                </tr>
              ))}
            </tbody>
          </table>
          <div className="mt-3 flex gap-2">
            <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)} className="rounded border px-2 py-1">Prev</button>
            <button disabled={(stockData?.items?.length ?? 0) < 20} onClick={() => setPage((p) => p + 1)} className="rounded border px-2 py-1">Next</button>
          </div>
        </div>
      )}

      {tab === 'movements' && canMovements && (
        <div>
          <select value={movementType} onChange={(e) => setMovementType(e.target.value)} className="rounded border px-2 py-1">
            <option value="">All types</option>
            {MOVEMENT_TYPES.map((t) => <option key={t} value={t}>{t}</option>)}
          </select>
          {movLoading && <p>Loading...</p>}
          <table className="mt-3 w-full text-sm">
            <thead><tr className="border-b text-left"><th className="py-2">Product</th><th>Type</th><th>Qty</th><th>Reason</th><th>By</th><th>Date</th></tr></thead>
            <tbody>
              {(movementsData?.items ?? []).map((m) => (
                <tr key={m.id} className="border-b">
                  <td className="py-2">{m.productName}</td>
                  <td>{m.movementType}</td>
                  <td>{m.quantityChange}</td>
                  <td>{m.reason}</td>
                  <td>{m.performedByName}</td>
                  <td>{new Date(m.createdAt).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {tab === 'adjust' && canAdjust && (
        <form onSubmit={(e) => {
          e.preventDefault()
          adjustMutation.mutate({
            productId: adjustForm.productId,
            movementType: MOVEMENT_TYPES.indexOf(adjustForm.movementType),
            quantity: Number(adjustForm.quantity),
            reason: adjustForm.reason || null,
          })
        }} className="space-y-3 max-w-md">
          <input value={adjustForm.productId} onChange={(e) => setAdjustForm({ ...adjustForm, productId: e.target.value })} placeholder="Product ID" className="w-full rounded border px-3 py-2" />
          <select value={adjustForm.movementType} onChange={(e) => setAdjustForm({ ...adjustForm, movementType: e.target.value })} className="w-full rounded border px-3 py-2">
            {MOVEMENT_TYPES.map((t) => <option key={t} value={t}>{t}</option>)}
          </select>
          <input type="number" value={adjustForm.quantity} onChange={(e) => setAdjustForm({ ...adjustForm, quantity: e.target.value })} className="w-full rounded border px-3 py-2" />
          <input value={adjustForm.reason} onChange={(e) => setAdjustForm({ ...adjustForm, reason: e.target.value })} placeholder="Reason" className="w-full rounded border px-3 py-2" />
          <button type="submit" className="rounded bg-primary px-4 py-2 text-white">Submit Adjustment</button>
          {adjustMutation.isError && <p className="text-red-600">{adjustMutation.error?.response?.data?.message}</p>}
        </form>
      )}

      {tab === 'lowstock' && (
        <div>
          {(lowStockData ?? []).map((s) => (
            <div key={s.productId} className="rounded border p-2 mb-2 text-sm">
              {s.name} ({s.sku}) - {s.currentStock} {s.unit}
            </div>
          ))}
        </div>
      )}

      {tab === 'reconcile' && canReconcile && (
        <table className="w-full text-sm">
          <thead><tr className="border-b text-left"><th className="py-2">Product</th><th>Ledger</th><th>Cached</th><th>Diff</th><th>Status</th></tr></thead>
          <tbody>
            {(reconcileData ?? []).map((r) => (
              <tr key={r.productId} className="border-b">
                <td className="py-2">{r.name}</td>
                <td>{r.ledgerBalance}</td>
                <td>{r.cachedBalance}</td>
                <td>{r.difference}</td>
                <td>{r.status}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}

      {canReverse && (
        <div className="mt-4 rounded border p-3">
          <h3 className="font-medium">Reverse Movement</h3>
          <input value={reverseId} onChange={(e) => setReverseId(e.target.value)} placeholder="Movement ID" className="mt-2 w-full rounded border px-3 py-2" />
          <input value={reverseReason} onChange={(e) => setReverseReason(e.target.value)} placeholder="Reason (min 3)" className="mt-2 w-full rounded border px-3 py-2" />
          <button onClick={() => reverseMutation.mutate({ id: reverseId, reason: reverseReason })} className="mt-2 rounded bg-primary px-3 py-2 text-white">Reverse</button>
        </div>
      )}

      {canThreshold && (
        <div className="mt-4 rounded border p-3">
          <h3 className="font-medium">Set Threshold</h3>
          <input value={thresholdForm.productId} onChange={(e) => setThresholdForm({ ...thresholdForm, productId: e.target.value })} placeholder="Product ID" className="mt-2 w-full rounded border px-3 py-2" />
          <input value={thresholdForm.value} onChange={(e) => setThresholdForm({ ...thresholdForm, value: e.target.value })} placeholder="Threshold (blank to clear)" className="mt-2 w-full rounded border px-3 py-2" />
          <button onClick={() => thresholdMutation.mutate(thresholdForm)} className="mt-2 rounded bg-primary px-3 py-2 text-white">Set</button>
        </div>
      )}
    </div>
  )
}