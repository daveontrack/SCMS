import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import PurchasesPage from '../pages/PurchasesPage'
import * as purchaseService from '../services/purchaseService'
import * as supplierService from '../services/supplierService'

vi.mock('../services/purchaseService', () => ({
  getPurchases: vi.fn(),
}))
vi.mock('../services/supplierService', () => ({
  getSuppliers: vi.fn(),
}))

function renderPage(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <PurchasesPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders purchase list', async () => {
  purchaseService.getPurchases.mockResolvedValue({ items: [{ id: '1', purchaseNumber: 'PO-1', supplierName: 'Sup', purchaseDate: '2026-01-01', status: 'Draft', totalAmount: 100 }], page: 1, pageSize: 20, totalCount: 1 })
  supplierService.getSuppliers.mockResolvedValue({ items: [] })
  renderPage(0)
  await waitFor(() => expect(screen.getByText('PO-1')).toBeInTheDocument())
})

test('admin sees create action', async () => {
  purchaseService.getPurchases.mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 })
  supplierService.getSuppliers.mockResolvedValue({ items: [] })
  renderPage(0)
  await waitFor(() => expect(screen.getByText('New Purchase')).toBeInTheDocument())
})

test('cashier hides create action', async () => {
  purchaseService.getPurchases.mockResolvedValue({ items: [], page: 1, pageSize: 20, totalCount: 0 })
  supplierService.getSuppliers.mockResolvedValue({ items: [] })
  renderPage(2)
  await waitFor(() => expect(screen.queryByText('New Purchase')).not.toBeInTheDocument())
})