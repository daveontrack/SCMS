import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import CustomersPage from '../pages/CustomersPage'
import * as customerService from '../services/customerService'

vi.mock('../services/customerService', () => ({
  getCustomers: vi.fn(),
  createCustomer: vi.fn(),
  updateCustomer: vi.fn(),
  deactivateCustomer: vi.fn(),
}))

function renderPage(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'Admin', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <CustomersPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders customer list', async () => {
  customerService.getCustomers.mockResolvedValue({ items: [{ id: '1', name: 'Cust', phone: '123', isActive: true, phoneDuplicate: false }], totalCount: 1 })
  renderPage(0)
  await waitFor(() => expect(screen.getByText('Cust')).toBeInTheDocument())
})

test('inventory staff sees unauthorized message', async () => {
  customerService.getCustomers.mockResolvedValue({ items: [], totalCount: 0 })
  renderPage(3)
  expect(screen.getByText(/not authorized/i)).toBeInTheDocument()
})