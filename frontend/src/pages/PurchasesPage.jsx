import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { formatETB } from '../utils/format'
import { getPurchases } from '../services/purchaseService'
import { getSuppliers } from '../services/supplierService'

const STATUSES = ['Draft','Ordered','PartiallyReceived','Received','Cancelled']

export default function PurchasesPage() {
  const { user } = useAuth()
  const [page, setPage] = useState(1)
  const [status, setStatus] = useState('')
  const [supplierId, setSupplierId] = useState('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')

  const canCreate = user?.role === ROLE.Administrator || user?.role === ROLE.Manager

  const { data: suppliers } = useQuery({ queryKey: ['suppliers-all'], queryFn: () => getSuppliers({ page: 1, pageSize: 100 }) })

  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['purchases', page, status, supplierId, from, to],
    queryFn: () => getPurchases({ status: status || undefined, supplierId: supplierId || undefined, from: from || undefined, to: to || undefined, page, pageSize: 20 }),
  })

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <h1 className="text-2xl font-semibold text-primary-dark">Purchases</h1>
        {canCreate && <a href="/app/purchases/new" className="rounded bg-primary px-3 py-2 text-sm text-white">New Purchase</a>}
      </div>
      <div className="flex flex-wrap gap-2">
        <select value={status} onChange={(e) => { setStatus(e.target.value); setPage(1) }} className="rounded border px-2 py-1">
          <option value="">All statuses</option>
          {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
        </select>
        <select value={supplierId} onChange={(e) => { setSupplierId(e.target.value); setPage(1) }} className="rounded border px-2 py-1">
          <option value="">All suppliers</option>
          {(suppliers?.items ?? []).map((s) => <option key={s.id} value={s.id}>{s.name}</option>)}
        </select>
        <input type="date" value={from} onChange={(e) => { setFrom(e.target.value); setPage(1) }} className="rounded border px-2 py-1" />
        <input type="date" value={to} onChange={(e) => { setTo(e.target.value); setPage(1) }} className="rounded border px-2 py-1" />
      </div>
      {isLoading && <p>Loading...</p>}
      {isError && <p className="text-red-600">{error?.message}</p>}
      <table className="w-full text-sm">
        <thead><tr className="border-b text-left"><th className="py-2">Number</th><th>Supplier</th><th>Date</th><th>Status</th><th>Total</th><th></th></tr></thead>
        <tbody>
          {(data?.items ?? []).map((p) => (
            <tr key={p.id} className="border-b">
              <td className="py-2">{p.purchaseNumber}</td>
              <td>{p.supplierName}</td>
              <td>{new Date(p.purchaseDate).toLocaleDateString()}</td>
              <td>{p.status}</td>
              <td>{formatETB(p.totalAmount)}</td>
              <td><a href={`/app/purchases/${p.id}`} className="text-primary">View</a></td>
            </tr>
          ))}
        </tbody>
      </table>
      <div className="flex gap-2">
        <button disabled={page <= 1} onClick={() => setPage((x) => x - 1)} className="rounded border px-2 py-1">Prev</button>
        <button disabled={(data?.items?.length ?? 0) < 20} onClick={() => setPage((x) => x + 1)} className="rounded border px-2 py-1">Next</button>
      </div>
    </div>
  )
}