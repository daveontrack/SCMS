import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import SalesPage from '../pages/SalesPage'
import * as productService from '../services/productService'
import * as customerService from '../services/customerService'
import * as discountService from '../services/discountService'
import * as saleService from '../services/saleService'

vi.mock('../services/productService', () => ({ getProducts: vi.fn() }))
vi.mock('../services/customerService', () => ({ getCustomers: vi.fn() }))
vi.mock('../services/discountService', () => ({ getDiscounts: vi.fn() }))
vi.mock('../services/saleService', () => ({
  createSale: vi.fn(),
  addSaleItem: vi.fn(),
  removeSaleItem: vi.fn(),
  updateSale: vi.fn(),
  completeSale: vi.fn(),
  getReceipt: vi.fn(),
}))

function setup(qc) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role: 2 }, expiresAt: null }))
  productService.getProducts.mockResolvedValue({ items: [{ id: '1', name: 'Prod', sku: 'S1', sellingPrice: 10, currentStock: 5 }], totalCount: 1 })
  customerService.getCustomers.mockResolvedValue({ items: [] })
  discountService.getDiscounts.mockResolvedValue({ items: [] })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <SalesPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders products and cart empty', async () => {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  setup(qc)
  await waitFor(() => expect(screen.getByText('Prod')).toBeInTheDocument())
  expect(screen.getByText(/Cart is empty/)).toBeInTheDocument()
})

test('shows checkout button disabled when cart empty', async () => {
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  setup(qc)
  await waitFor(() => expect(screen.getByText('Prod')).toBeInTheDocument())
  expect(screen.getByText('Checkout')).toBeDisabled()
})