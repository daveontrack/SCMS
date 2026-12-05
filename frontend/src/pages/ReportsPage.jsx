import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { formatETB } from '../utils/format'
import { getSalesReport, getTopProducts, getSalesByCategory, getSalesByPaymentMethod, getProfitability } from '../services/reportService'

export default function ReportsPage() {
  const { user } = useAuth()
  const [from, setFrom] = useState('')
  const [to, setTo] = useState('')
  const [tab, setTab] = useState('sales')

  const canView = user?.role === ROLE.Administrator || user?.role === ROLE.Manager || user?.role === ROLE.Cashier

  const { data: sales } = useQuery({ queryKey: ['report-sales', from, to], queryFn: () => getSalesReport({ from: from || undefined, to: to || undefined }), enabled: canView && tab === 'sales' })
  const { data: topProducts } = useQuery({ queryKey: ['report-top', from, to], queryFn: () => getTopProducts({ from: from || undefined, to: to || undefined }), enabled: canView && tab === 'top' })
  const { data: categories } = useQuery({ queryKey: ['report-cat', from, to], queryFn: () => getSalesByCategory({ from: from || undefined, to: to || undefined }), enabled: canView && tab === 'cat' })
  const { data: payments } = useQuery({ queryKey: ['report-pay', from, to], queryFn: () => getSalesByPaymentMethod({ from: from || undefined, to: to || undefined }), enabled: canView && tab === 'pay' })
  const { data: profit } = useQuery({ queryKey: ['report-profit', from, to], queryFn: () => getProfitability({ from: from || undefined, to: to || undefined }), enabled: (user?.role === ROLE.Administrator || user?.role === ROLE.Manager) && tab === 'profit' })

  if (!canView) return <p className="text-red-600">Not authorized.</p>

  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">Reports</h1>
      <div className="flex gap-2">
        <input type="date" value={from} onChange={(e) => setFrom(e.target.value)} className="rounded border px-2 py-1" />
        <input type="date" value={to} onChange={(e) => setTo(e.target.value)} className="rounded border px-2 py-1" />
      </div>
      <div className="flex gap-2">
        <button onClick={() => setTab('sales')} className={`rounded px-3 py-1 ${tab === 'sales' ? 'bg-primary text-white' : 'border'}`}>Sales</button>
        <button onClick={() => setTab('top')} className={`rounded px-3 py-1 ${tab === 'top' ? 'bg-primary text-white' : 'border'}`}>Top Products</button>
        <button onClick={() => setTab('cat')} className={`rounded px-3 py-1 ${tab === 'cat' ? 'bg-primary text-white' : 'border'}`}>Categories</button>
        <button onClick={() => setTab('pay')} className={`rounded px-3 py-1 ${tab === 'pay' ? 'bg-primary text-white' : 'border'}`}>Payments</button>
        {(user?.role === ROLE.Administrator || user?.role === ROLE.Manager) && <button onClick={() => setTab('profit')} className={`rounded px-3 py-1 ${tab === 'profit' ? 'bg-primary text-white' : 'border'}`}>Profitability</button>}
      </div>

      {tab === 'sales' && (
        <table className="w-full text-sm">
          <thead><tr className="border-b text-left"><th className="py-2">Period</th><th>Revenue</th><th>Count</th></tr></thead>
          <tbody>
            {(sales ?? []).map((r) => <tr key={r.period} className="border-b"><td className="py-2">{r.period}</td><td>{formatETB(r.revenue)}</td><td>{r.transactionCount}</td></tr>)}
          </tbody>
        </table>
      )}
      {tab === 'top' && (
        <table className="w-full text-sm">
          <thead><tr className="border-b text-left"><th className="py-2">Product</th><th>Qty</th><th>Revenue</th></tr></thead>
          <tbody>
            {(topProducts ?? []).map((r) => <tr key={r.productId} className="border-b"><td className="py-2">{r.name}</td><td>{r.quantitySold}</td><td>{formatETB(r.revenue)}</td></tr>)}
          </tbody>
        </table>
      )}
      {tab === 'cat' && (
        <table className="w-full text-sm">
          <thead><tr className="border-b text-left"><th className="py-2">Category</th><th>Revenue</th><th>Qty</th></tr></thead>
          <tbody>
            {(categories ?? []).map((r) => <tr key={r.categoryName} className="border-b"><td className="py-2">{r.categoryName}</td><td>{formatETB(r.revenue)}</td><td>{r.quantitySold}</td></tr>)}
          </tbody>
        </table>
      )}
      {tab === 'pay' && (
        <table className="w-full text-sm">
          <thead><tr className="border-b text-left"><th className="py-2">Method</th><th>Total</th><th>Count</th></tr></thead>
          <tbody>
            {(payments ?? []).map((r, i) => <tr key={i} className="border-b"><td className="py-2">{r.paymentMethod}</td><td>{formatETB(r.totalAmount)}</td><td>{r.count}</td></tr>)}
          </tbody>
        </table>
      )}
      {tab === 'profit' && profit && (
        <div className="rounded border bg-white p-4">
          <p>Revenue: {formatETB(profit.revenue)}</p>
          <p>COGS: {formatETB(profit.costOfGoodsSold)}</p>
          <p>Gross Profit: {formatETB(profit.grossProfit)}</p>
          <p>Gross Margin: {(profit.grossMargin * 100).toFixed(2)}%</p>
        </div>
      )}
    </div>
  )
}