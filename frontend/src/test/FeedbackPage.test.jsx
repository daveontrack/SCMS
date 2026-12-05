import { render, screen, waitFor } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider } from '../context/AuthContext'
import FeedbackPage from '../pages/FeedbackPage'
import * as feedbackService from '../services/feedbackService'

vi.mock('../services/feedbackService', () => ({
  getCustomerFeedback: vi.fn(),
  createFeedback: vi.fn(),
  updateFeedback: vi.fn(),
  getFeedback: vi.fn(),
}))

test('renders reports? no', async () => {
  feedbackService.getCustomerFeedback.mockResolvedValue({ items: [] })
  const qc = new QueryClient({ defaultOptions: { queries: { retry: false } } })
  localStorage.setItem('scms_auth', JSON.stringify({ token: 't', user: { fullName: 'User', role: 0 }, expiresAt: null }))
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <FeedbackPage customerId="11111111-1111-1111-1111-111111111111" />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
  await waitFor(() => expect(screen.getByText('Customer Feedback')).toBeInTheDocument())
})