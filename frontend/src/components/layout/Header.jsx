import { useState } from 'react'
import { useAuth } from '../../context/AuthContext'
import { ROLE_LABELS } from '../../utils/roles'

export default function Header({ onMenu }) {
  const { user, logout } = useAuth()
  const [open, setOpen] = useState(false)

  return (
    <header className="flex items-center justify-between border-b bg-white px-4 py-3">
      <button className="md:hidden" onClick={onMenu} aria-label="Open menu">
        ☰
      </button>
      <div className="text-sm font-medium text-primary-dark">Dashboard</div>
      <div className="relative">
        <button
          onClick={() => setOpen((v) => !v)}
          className="rounded border px-3 py-1 text-sm"
        >
          {user?.fullName ?? 'User'} ({ROLE_LABELS[user?.role] ?? ''})
        </button>
        {open && (
          <div className="absolute right-0 mt-2 w-32 rounded border bg-white shadow">
            <button
              onClick={() => {
                logout()
                setOpen(false)
              }}
              className="block w-full px-3 py-2 text-left text-sm hover:bg-gray-100"
            >
              Logout
            </button>
          </div>
        )}
      </div>
    </header>
  )
}