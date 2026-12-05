import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import PurchaseDetailsPage from '../pages/PurchaseDetailsPage'
import * as purchaseService from '../services/purchaseService'

vi.mock('../services/purchaseService', () => ({
  getPurchase: vi.fn(),
  orderPurchase: vi.fn(),
  cancelPurchase: vi.fn(),
  receivePurchase: vi.fn(),
  getReceivings: vi.fn(),
}))

function renderPage(role = 0) {
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role }, expiresAt: null }))
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  return render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter initialEntries={['/app/purchases/1']}>
          <Routes>
            <Route path="/app/purchases/:id" element={<PurchaseDetailsPage />} />
          </Routes>
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
}

test('renders purchase details', async () => {
  purchaseService.getPurchase.mockResolvedValue({ id: '1', purchaseNumber: 'PO-1', supplierName: 'Sup', status: 'Draft', purchaseDate: '2026-01-01', subtotal: 100, discountAmount: 0, totalAmount: 100, items: [{ id: 'i1', productName: 'Prod', orderedQuantity: 5, receivedQuantity: 0, remainingQuantity: 5, unitCost: 10, lineTotal: 50 }] })
  purchaseService.getReceivings.mockResolvedValue([])
  renderPage(0)
  await waitFor(() => expect(screen.getByText('PO-1')).toBeInTheDocument())
})

test('shows receiving history', async () => {
  purchaseService.getPurchase.mockResolvedValue({ id: '1', purchaseNumber: 'PO-1', supplierName: 'Sup', status: 'Ordered', purchaseDate: '2026-01-01', subtotal: 100, discountAmount: 0, totalAmount: 100, items: [{ id: 'i1', productName: 'Prod', orderedQuantity: 5, receivedQuantity: 2, remainingQuantity: 3, unitCost: 10, lineTotal: 50 }] })
  purchaseService.getReceivings.mockResolvedValue([{ id: 'r1', receivingNumber: 'RCV-1', receivedAt: '2026-01-02', items: [{ id: 'ri1', quantityReceived: 2, unitCostSnapshot: 10 }] }])
  renderPage(0)
  await waitFor(() => expect(screen.getByText(/RCV-1/)).toBeInTheDocument())
})