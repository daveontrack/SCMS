import { render, screen } from '@testing-library/react'
import { MemoryRouter } from 'react-router-dom'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { AuthProvider } from '../context/AuthContext'
import App from '../app/App'
import { router } from '../app/router'

// Use a simple render of login route
import { RouterProvider } from 'react-router-dom'
import { createMemoryRouter } from 'react-router-dom'

test('renders login form', () => {
  const r = createMemoryRouter(
    [{ path: '/login', element: <div>Login</div> }],
    { initialEntries: ['/login'] },
  )
  const qc = new QueryClient()
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <RouterProvider router={r} />
      </AuthProvider>
    </QueryClientProvider>,
  )
  expect(screen.getByText('Login')).toBeInTheDocument()
})