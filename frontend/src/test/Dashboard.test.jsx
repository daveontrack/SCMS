import { render, screen, fireEvent, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import DashboardPage from '../pages/DashboardPage'
import * as dashboardService from '../services/dashboardService'

vi.mock('../services/dashboardService', () => ({
  getDashboardSummary: vi.fn(),
}))

function renderDashboard(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'Admin', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <DashboardPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('shows loading then data', async () => {
  dashboardService.getDashboardSummary.mockResolvedValue({
    todaySalesRevenue: 100,
    todayCompletedSalesCount: 2,
    totalProducts: 5,
    totalCustomers: 3,
    totalSuppliers: 2,
    lowStockCount: 1,
    outOfStockCount: 0,
    currentInventoryValue: 500,
    salesTrend: [],
    recentSales: [],
  })
  renderDashboard(0)
  expect(screen.getByText(/loading dashboard/i)).toBeInTheDocument()
  await waitFor(() => expect(screen.getByText('Total Products')).toBeInTheDocument())
})

test('shows error and retry', async () => {
  dashboardService.getDashboardSummary.mockRejectedValue(new Error('fail'))
  renderDashboard(0)
  await waitFor(() => expect(screen.getByText(/failed to load dashboard/i)).toBeInTheDocument(), { timeout: 5000 })
  expect(screen.getByRole('button', { name: /retry/i })).toBeInTheDocument()
})

test('role-specific visibility hides admin cards for cashier? actually cashier sees sales', async () => {
  dashboardService.getDashboardSummary.mockResolvedValue({
    todaySalesRevenue: 100,
    todayCompletedSalesCount: 2,
    totalProducts: 5,
    totalCustomers: 3,
    totalSuppliers: 2,
    lowStockCount: 1,
    outOfStockCount: 0,
    currentInventoryValue: 500,
    salesTrend: [],
    recentSales: [],
  })
  renderDashboard(2) // Cashier
  await waitFor(() => expect(screen.getByText('Today Sales Revenue')).toBeInTheDocument())
  expect(screen.queryByText('Total Suppliers')).not.toBeInTheDocument()
})