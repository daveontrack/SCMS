import { NavLink } from 'react-router-dom'
import { useAuth } from '../../context/AuthContext'
import { navForRole } from '../../utils/roles'

export default function Sidebar({ open, onClose }) {
  const { user } = useAuth()
  const items = navForRole(user?.role ?? -1)

  return (
    <>
      <div
        className={`fixed inset-0 z-20 bg-black/40 md:hidden ${open ? 'block' : 'hidden'}`}
        onClick={onClose}
      />
      <aside
        className={`fixed z-30 h-full w-64 transform bg-primary-dark text-white transition-transform md:static md:translate-x-0 ${
          open ? 'translate-x-0' : '-translate-x-full'
        }`}
      >
        <div className="px-4 py-4 text-lg font-semibold">SCMS</div>
        <nav className="space-y-1 px-2">
          {items.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              onClick={onClose}
              className={({ isActive }) =>
                `block rounded px-3 py-2 text-sm ${isActive ? 'bg-primary' : 'hover:bg-primary'}`
              }
            >
              {item.label}
            </NavLink>
          ))}
        </nav>
      </aside>
    </>
  )
}