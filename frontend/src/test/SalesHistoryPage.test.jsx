import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import SalesHistoryPage from '../pages/SalesHistoryPage'
import * as saleService from '../services/saleService'

vi.mock('../services/saleService', () => ({ getSales: vi.fn() }))
vi.mock('../services/customerService', () => ({ getCustomers: vi.fn().mockResolvedValue({ items: [] }) }))

test('renders sales history empty', async () => {
  saleService.getSales.mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 })
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role: 0 }, expiresAt: null }))
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <SalesHistoryPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
  await waitFor(() => expect(screen.getByText('Sales History')).toBeInTheDocument())
})

test('renders sales history error', async () => {
  saleService.getSales.mockRejectedValue(new Error('fail'))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role: 0 }, expiresAt: null }))
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <SalesHistoryPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
  await waitFor(() => expect(screen.getByText(/fail/i)).toBeInTheDocument())
})