import { useQuery } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE, ROLE_LABELS } from '../utils/roles'
import { formatETB } from '../utils/format'
import { getDashboardSummary } from '../services/dashboardService'
import { getTopCustomers, getRepeatCustomers } from '../services/reportService'
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  Tooltip,
  ResponsiveContainer,
} from 'recharts'

export default function DashboardPage() {
  const { user } = useAuth()
  const role = user?.role
  const {
    data,
    isLoading,
    isError,
    error,
    refetch,
    isFetching,
  } = useQuery({
    queryKey: ['dashboard', 'summary'],
    queryFn: getDashboardSummary,
    retry: 1,
  })

  const isAdminOrManager = role === ROLE.Administrator || role === ROLE.Manager
  const { data: topCustomers } = useQuery({
    queryKey: ['reports', 'top-customers'],
    queryFn: () => getTopCustomers({ limit: 5 }),
    enabled: isAdminOrManager,
  })

  const { data: repeatCustomers } = useQuery({
    queryKey: ['reports', 'repeat-customers'],
    queryFn: () => getRepeatCustomers({ limit: 5 }),
    enabled: isAdminOrManager,
  })

  return (
    <div>
      <h1 className="text-2xl font-semibold text-primary-dark">SCMS Dashboard</h1>
      <p className="mt-1 text-sm text-gray-500">
        Welcome{user?.fullName ? `, ${user.fullName}` : ''} · {ROLE_LABELS[role] ?? ''}
      </p>

      {isLoading && <p className="mt-4 text-gray-500">Loading dashboard...</p>}

      {isError && (
        <div className="mt-4 rounded border border-red-200 bg-red-50 p-3 text-red-700">
          <p>{error?.response?.data?.message || 'Failed to load dashboard.'}</p>
          <button
            onClick={() => refetch()}
            className="mt-2 rounded bg-primary px-3 py-1 text-sm text-white"
          >
            Retry
          </button>
        </div>
      )}

      {!isLoading && !isError && !data && (
        <p className="mt-4 text-gray-500">No dashboard data available.</p>
      )}

      {data && (
        <>
          <div className="mt-6 grid gap-4 md:grid-cols-2 lg:grid-cols-4">
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.Cashier) && (
              <Card title="Today Sales Revenue" value={formatETB(data.todaySalesRevenue)} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.Cashier) && (
              <Card title="Today Completed Sales" value={data.todayCompletedSalesCount} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.InventoryStaff) && (
              <Card title="Total Products" value={data.totalProducts} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.Cashier) && (
              <Card title="Total Customers" value={data.totalCustomers} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager) && (
              <Card title="Total Suppliers" value={data.totalSuppliers} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.InventoryStaff) && (
              <Card title="Low Stock Count" value={data.lowStockCount} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.InventoryStaff) && (
              <Card title="Out of Stock Count" value={data.outOfStockCount} />
            )}
            {(role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.InventoryStaff) && (
              <Card title="Inventory Value" value={formatETB(data.currentInventoryValue)} />
            )}
          </div>

          {data.salesTrend?.length > 0 && (
            <section className="mt-8 rounded-lg border bg-white p-4 shadow-sm">
              <h2 className="mb-2 text-lg font-semibold text-primary-dark">Sales Trend</h2>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={data.salesTrend}>
                    <XAxis dataKey="label" />
                    <YAxis />
                    <Tooltip />
                    <Bar dataKey="revenue" fill="#2E7D32" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </section>
          )}

          {isAdminOrManager && topCustomers?.length > 0 && (
            <section className="mt-8">
              <h2 className="mb-2 text-lg font-semibold text-primary-dark">Top Customers</h2>
              <ul className="divide-y rounded border bg-white">
                {topCustomers.map((c) => (
                  <li key={c.customerId} className="flex justify-between px-3 py-2 text-sm">
                    <span>{c.customerName}</span>
                    <span>{formatETB(c.totalRevenue)} ({c.salesCount})</span>
                  </li>
                ))}
              </ul>
            </section>
          )}

          {isAdminOrManager && repeatCustomers?.length > 0 && (
            <section className="mt-8">
              <h2 className="mb-2 text-lg font-semibold text-primary-dark">Repeat Customers</h2>
              <ul className="divide-y rounded border bg-white">
                {repeatCustomers.map((c) => (
                  <li key={c.customerId} className="flex justify-between px-3 py-2 text-sm">
                    <span>{c.customerName}</span>
                    <span>{c.salesCount} purchases · {formatETB(c.totalRevenue)}</span>
                  </li>
                ))}
              </ul>
            </section>
          )}

          {data.recentSales?.length > 0 && (
            <section className="mt-8">
              <h2 className="mb-2 text-lg font-semibold text-primary-dark">Recent Sales</h2>
              <ul className="divide-y rounded border bg-white">
                {data.recentSales.map((s) => (
                  <li key={s.id} className="flex justify-between px-3 py-2 text-sm">
                    <span>{s.saleNumber}</span>
                    <span>{formatETB(s.totalAmount)}</span>
                  </li>
                ))}
              </ul>
            </section>
          )}

          {isFetching && <p className="mt-2 text-xs text-gray-400">Refreshing...</p>}
        </>
      )}
    </div>
  )
}

function Card({ title, value }) {
  return (
    <div className="rounded-lg border bg-white p-4 shadow-sm">
      <p className="text-xs uppercase text-gray-500">{title}</p>
      <p className="mt-1 text-xl font-semibold text-primary-dark">{value}</p>
    </div>
  )
}