import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import ProductsPage from '../pages/ProductsPage'
import * as productService from '../services/productService'
import * as categoryService from '../services/categoryService'

vi.mock('../services/productService', () => ({
  getProducts: vi.fn(),
  createProduct: vi.fn(),
  updateProduct: vi.fn(),
  deactivateProduct: vi.fn(),
}))
vi.mock('../services/categoryService', () => ({
  getCategories: vi.fn(),
}))

function renderPage(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'Admin', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <ProductsPage />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders product list', async () => {
  productService.getProducts.mockResolvedValue({ items: [{ id: '1', sku: 'S1', name: 'Prod', categoryId: 'c', categoryName: 'Cat', unit: 'pcs', costPrice: 1, sellingPrice: 2, isActive: true }], totalCount: 1 })
  categoryService.getCategories.mockResolvedValue([{ id: 'c', name: 'Cat', isActive: true }])
  renderPage(0)
  await waitFor(() => expect(screen.getByText('Prod')).toBeInTheDocument())
})

test('read-only hides cost column for cashier', async () => {
  productService.getProducts.mockResolvedValue({ items: [{ id: '1', sku: 'S1', name: 'Prod', categoryId: 'c', categoryName: 'Cat', unit: 'pcs', costPrice: 1, sellingPrice: 2, isActive: true }], totalCount: 1 })
  categoryService.getCategories.mockResolvedValue([{ id: 'c', name: 'Cat', isActive: true }])
  renderPage(2)
  await waitFor(() => expect(screen.getByText('Prod')).toBeInTheDocument())
  expect(screen.queryByText('Cost')).not.toBeInTheDocument()
})