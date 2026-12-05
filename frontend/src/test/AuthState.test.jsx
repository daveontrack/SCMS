import { render, screen, fireEvent } from '@testing-library/react'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { MemoryRouter } from 'react-router-dom'
import { AuthProvider, useAuth } from '../context/AuthContext'

function Consumer() {
  const { isAuthenticated, login, logout } = useAuth()
  return (
    <div>
      <span>{isAuthenticated ? 'authed' : 'anon'}</span>
      <button onClick={() => login('t', { fullName: 'A', role: 0 })}>login</button>
      <button onClick={logout}>logout</button>
    </div>
  )
}

test('auth state transitions', () => {
  const qc = new QueryClient()
  render(
    <QueryClientProvider client={qc}>
      <AuthProvider>
        <MemoryRouter>
          <Consumer />
        </MemoryRouter>
      </AuthProvider>
    </QueryClientProvider>,
  )
  expect(screen.getByText('anon')).toBeInTheDocument()
  fireEvent.click(screen.getByText('login'))
  expect(screen.getByText('authed')).toBeInTheDocument()
  fireEvent.click(screen.getByText('logout'))
  expect(screen.getByText('anon')).toBeInTheDocument()
})