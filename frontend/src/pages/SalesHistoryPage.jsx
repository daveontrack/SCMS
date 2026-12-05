import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { formatETB } from '../utils/format'
import { getSales } from '../services/saleService'
import { getCustomers } from '../services/customerService'

const STATUSES = ['Draft','Completed','Cancelled']

export default function SalesHistoryPage() {
  const { user } = useAuth()
  const [page, setPage] = useState(1)
  const [status, setStatus] = useState('')
  const [customerId, setCustomerId] = useState('')
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')

  const { data: customers } = useQuery({ queryKey: ['customers-all'], queryFn: () => getCustomers({ pageSize: 100 }) })

  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['sales-history', page, status, customerId, from, to],
    queryFn: () => getSales({ status: status || undefined, customerId: customerId || undefined, from: from || undefined, to: to || undefined, page, pageSize: 20 }),
  })

  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">Sales History</h1>
      <div className="flex flex-wrap gap-2">
        <select value={status} onChange={(e) => { setStatus(e.target.value); setPage(1) }} className="rounded border px-2 py-1">
          <option value="">All statuses</option>
          {STATUSES.map((s) => <option key={s} value={s}>{s}</option>)}
        </select>
        <select value={customerId} onChange={(e) => { setCustomerId(e.target.value); setPage(1) }} className="rounded border px-2 py-1">
          <option value="">All customers</option>
          {(customers?.items ?? []).map((c) => <option key={c.id} value={c.id}>{c.name}</option>)}
        </select>
        <input type="date" value={from} onChange={(e) => { setFrom(e.target.value); setPage(1) }} className="rounded border px-2 py-1" />
        <input type="date" value={to} onChange={(e) => { setTo(e.target.value); setPage(1) }} className="rounded border px-2 py-1" />
      </div>
      {isLoading && <p>Loading...</p>}
      {isError && <p className="text-red-600">{error?.message}</p>}
      <table className="w-full text-sm">
        <thead><tr className="border-b text-left"><th className="py-2">Sale #</th><th>Customer</th><th>Date</th><th>Status</th><th>Total</th></tr></thead>
        <tbody>
          {(data?.items ?? []).map((s) => (
            <tr key={s.id} className="border-b">
              <td className="py-2">{s.saleNumber}</td>
              <td>{s.customerName || 'Walk-in'}</td>
              <td>{new Date(s.createdAt).toLocaleDateString()}</td>
              <td>{s.status}</td>
              <td>{formatETB(s.totalAmount)}</td>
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