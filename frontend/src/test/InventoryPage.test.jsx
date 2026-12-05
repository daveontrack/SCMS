import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import InventoryPage from '../pages/InventoryPage'
import * as inventoryService from '../services/inventoryService'

vi.mock('../services/inventoryService', () => ({
  getStock: vi.fn(),
  getMovements: vi.fn(),
  recordAdjustment: vi.fn(),
  reverseMovement: vi.fn(),
  getLowStock: vi.fn(),
  setThreshold: vi.fn(),
  reconcile: vi.fn(),
  getStockByProduct: vi.fn(),
}))

function renderPage(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <InventoryPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders stock list', async () => {
  inventoryService.getStock.mockResolvedValue({ items: [{ productId: '1', sku: 'S1', name: 'Prod', unit: 'pcs', currentStock: 5, lowStockThreshold: 2, isLowStock: false, isActive: true }], page: 1, pageSize: 20, totalCount: 1 })
  inventoryService.getLowStock.mockResolvedValue([])
  renderPage(0)
  await waitFor(() => expect(screen.getByText('Prod')).toBeInTheDocument())
})

test('cashier hides restricted controls', async () => {
  inventoryService.getStock.mockResolvedValue({ items: [{ productId: '1', sku: 'S1', name: 'Prod', unit: 'pcs', currentStock: 5, lowStockThreshold: 2, isLowStock: false, isActive: true }], page: 1, pageSize: 20, totalCount: 1 })
  inventoryService.getLowStock.mockResolvedValue([])
  renderPage(2)
  await waitFor(() => expect(screen.getByText('Prod')).toBeInTheDocument())
  expect(screen.queryByText('Movements')).not.toBeInTheDocument()
})