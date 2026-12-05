import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import DiscountsPage from '../pages/DiscountsPage'
import * as discountService from '../services/discountService'

vi.mock('../services/discountService', () => ({
  getDiscounts: vi.fn(),
  createDiscount: vi.fn(),
  updateDiscount: vi.fn(),
}))

function renderPage(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <DiscountsPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders discount list', async () => {
  discountService.getDiscounts.mockResolvedValue({ items: [{ id: '1', name: 'D1', type: 0, scope: 0, value: 10, startDate: '2026-01-01T00:00:00Z', endDate: '2026-12-31T23:59:59Z', isActive: true }], totalCount: 1 })
  renderPage(0)
  await waitFor(() => expect(screen.getByText('D1')).toBeInTheDocument())
})

test('inventory staff cannot access', async () => {
  discountService.getDiscounts.mockResolvedValue({ items: [], totalCount: 0 })
  renderPage(3)
  await waitFor(() => expect(screen.getByText(/not authorized/i)).toBeInTheDocument())
})