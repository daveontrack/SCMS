import { render, screen } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { AuthProvider } from '../context/AuthContext'
import { createMemoryRouter, RouterProvider } from 'react-router-dom'
import ProtectedRoute from '../components/common/ProtectedRoute'

test('redirects unauthenticated user to login', () => {
  const router = createMemoryRouter(
    [
      { path: '/login', element: <div>Login Page</div> },
      { element: <ProtectedRoute />, children: [{ path: '/app', element: <div>App</div> }] },
    ],
    { initialEntries: ['/app'] },
  )
  const qc = new QueryClient()
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <RouterProvider router={router} />
      </AuthProvider>
    </QueryClientProvider>,
  )
  expect(screen.getByText('Login Page')).toBeInTheDocument()
})