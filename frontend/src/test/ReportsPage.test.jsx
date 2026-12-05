import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import ReportsPage from '../pages/ReportsPage'
import * as reportService from '../services/reportService'

vi.mock('../services/reportService', () => ({
  getSalesReport: vi.fn(),
  getTopProducts: vi.fn(),
  getSalesByCategory: vi.fn(),
  getSalesByPaymentMethod: vi.fn(),
  getProfitability: vi.fn(),
}))

test('renders reports page', async () => {
  reportService.getSalesReport.mockResolvedValue([])
  reportService.getTopProducts.mockResolvedValue([])
  reportService.getSalesByCategory.mockResolvedValue([])
  reportService.getSalesByPaymentMethod.mockResolvedValue([])
  reportService.getProfitability.mockResolvedValue({ revenue: 10, costOfGoodsSold: 4, grossProfit: 6, grossMargin: 0.6 })
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role: 0 }, expiresAt: null }))
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <ReportsPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
  await waitFor(() => expect(screen.getByText('Reports')).toBeInTheDocument())
})