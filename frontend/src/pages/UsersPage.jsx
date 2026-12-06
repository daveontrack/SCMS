import { useState, useEffect } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useAuth } from '../context/AuthContext'
import { ROLE } from '../utils/roles'
import { formatETB } from '../utils/format'
import { getUsers } from '../services/userService'

export default function UsersPage() {
  const { user } = useAuth()
  const qc = useQueryClient()
  const isAdmin = user?.role === ROLE.Administrator

  const { data: users, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['users'],
    queryFn: () => getUsers(),
    enabled: isAdmin,
  })

  const [showForm, setShowForm] = useState(false)
  const [editing, setEditing] = useState(null)
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false)
  const [deletingId, setDeletingId] = useState(null)

  const [form, setForm] = useState({
    fullName: '',
    username: '',
    email: '',
    password: '',
    role: ROLE.Cashier,
    isActive: true,
  })

  const createMutation = useMutation({
    mutationFn: (payload) => createUser(payload),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['users'] })
      setShowForm(false)
      setForm({ fullName: '', username: '', email: '', password: '', role: ROLE.Cashier, isActive: true })
    },
  })

  const updateMutation = useMutation({
    mutationFn: ({ id, payload }) => updateUser(id, payload),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['users'] })
      setEditing(null)
      setShowForm(false)
    },
  })

  const deleteMutation = useMutation({
    mutationFn: (id) => deleteUser(id),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['users'] })
      setShowDeleteConfirm(false)
    },
  })

  const handleDelete = (id) => {
    setDeletingId(id)
    setShowDeleteConfirm(true)
  }

  const onSubmit = () => {
    const payload = {
      fullName: form.fullName,
      username: form.username,
      email: form.email,
      password: form.password,
      role: form.role,
      isActive: form.isActive,
    }
    if (editing) {
      updateMutation.mutate({ id: editing.id, payload })
    } else {
      createMutation.mutate(payload)
    }
  }

  return (
    <div className="space-y-4">
      <h1 className="text-2xl font-semibold text-primary-dark">Users</h1>

      <div className="flex items-center justify-between">
        {isAdmin && (
          <button
            onClick={() => {
              setEditing(null)
              setForm({ fullName: '', username: '', email: '', password: '', role: ROLE.Cashier, isActive: true })
              setShowForm(true)
            }}
            className="rounded bg-primary px-3 py-2 text-sm text-white"
          >
            Add User
          </button>
        )}
      </div>

      {isAdmin && (
        <div className="mt-4 flex flex-wrap gap-2">
          <input
            placeholder="Search users..."
            onChange={(e) => {
              // Client-side filtering handled by re-fetching or future server-side search
            }}
            className="rounded border px-3 py-2"
          />
          <select
            onChange={(e) => {
              // Filter by role - future enhancement
            }}
            className="rounded border px-3 py-2"
          >
            <option value="">All roles</option>
            {Object.values(ROLE).map((r) => (
              <option key={r} value={r}>
                {ROLE_LABELS[r]}
              </option>
            ))}
          </select>
        </div>
      )}

      {isError && (
        <div className="mt-4 rounded border border-red-200 bg-red-50 p-3 text-red-700">
          <p>{error?.response?.data?.message || 'Failed to load users.'}</p>
          <button onClick={() => refetch()} className="mt-2 rounded bg-primary px-3 py-1 text-sm text-white">
            Retry
          </button>
        </div>
      )}

      {isLoading && !users && (
        <p className="mt-4 text-gray-500">Loading...</p>
      )}

      {!isLoading && !isError && (!users || users.length === 0) && (
        <p className="mt-4 text-gray-500">No users found.</p>
      )}

      {users && users.length > 0 && (
        <div className="overflow-x-auto rounded border bg-white">
          <table className="min-w-full text-sm">
            <thead className="bg-gray-50">
              <tr className="text-left text-xs text-gray-500 uppercase border-b">
                <th className="py-2">Full Name</th>
                <th className="py-2">Username</th>
                <th className="py-2">Email</th>
                <th className="py-2">Role</th>
                <th className="py-2">Status</th>
                <th className="py-2 text-right">Actions</th>
              </tr>
            </thead>
            <tbody>
              {users.map((u) => (
                <tr key={u.id} className="border-b">
                  <td className="py-2">{u.fullName}</td>
                  <td className="py-2">{u.username}</td>
                  <td className="py-2">{u.email}</td>
                  <td className="py-2">
                    <span className={`
                      inline-block px-2 py-1 text-xs font-medium rounded ${u.role === 0 ? 'bg-primary text-white' : u.role === 1 ? 'bg-secondary text-white' : u.role === 2 ? 'bg-success text-white' : 'bg-neutral-500 text-white'}
                    `}>
                      {ROLE_LABELS[u.role]}
                    </span>
                  </td>
                  <td className="py-2">
                    {u.isActive ? (
                      <span className="text-green-600">Active</span>
                    ) : (
                      <span className="text-red-600">Inactive</span>
                    )}
                  </td>
                  <td className="py-2 text-right">
                    {isAdmin && (
                      <>
                        <button
                          onClick={() => {
                            setEditing(u)
                            setForm({
                              fullName: u.fullName,
                              username: u.username,
                              email: u.email,
                              password: '',
                              role: u.role,
                              isActive: u.isActive,
                            })
                            setShowForm(true)
                          }}
                          className="mr-1 text-primary text-sm"
                        >
                          Edit
                        </button>
                        {u.isActive ? (
                          <button
                            onClick={() => handleDelete(u.id)}
                            className="mr-1 text-red-600 text-sm"
                            onclick="return confirm('Are you sure you want to deactivate this user?')"
                          >
                            Deactivate
                          </button>
                        ) : (
                          <button
                            onClick={() => handleDelete(u.id)}
                            className="mr-1 text-red-600 text-sm"
                            onclick="return confirm('Are you sure you want to activate this user?')"
                          >
                            Activate
                          </button>
                        )}
                        <button
                          onClick={() => handleDelete(u.id)}
                          className="text-red-600 text-sm"
                          onclick="return confirm('Are you sure you want to delete this user?')"
                        >
                          Delete
                        </button>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showForm && (
        <div className="fixed inset-0 z-40 flex items-center justify-center bg-black/40">
          <form
            onSubmit={(e) => {
              e.preventDefault()
              onSubmit()
            }}
            className="w-full max-w-md rounded-lg bg-white p-6 shadow"
          >
            <h2 className="mb-4 text-lg font-semibold text-primary-dark">
              {editing ? 'Edit User' : 'Add User'}
            </h2>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Full Name</label>
              <input
                value={form.fullName}
                onChange={(e) =>
                  setForm({ ...form, fullName: e.target.value })
                }
                className="w-full rounded border px-3 py-2"
                required
              />
              {form.fullName && form.fullName.length < 2 && (
                <p className="mt-1 text-xs text-red-600">Full name must be at least 2 characters.</p>
              )}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Username</label>
              <input
                value={form.username}
                onChange={(e) =>
                  setForm({ ...form, username: e.target.value })
                }
                className="w-full rounded border px-3 py-2"
                required
              />
              {form.username && form.username.length < 3 && (
                <p className="mt-1 text-xs text-red-600">Username must be at least 3 characters.</p>
              )}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Email</label>
              <input
                value={form.email}
                onChange={(e) =>
                  setForm({ ...form, email: e.target.value })
                }
                type="email"
                className="w-full rounded border px-3 py-2"
              />
              {form.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email) && (
                <p className="mt-1 text-xs text-red-600">Enter a valid email address.</p>
              )}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Password</label>
              <input
                value={form.password}
                onChange={(e) => setForm({ ...form, password: e.target.value })}
                type="password"
                className="w-full rounded border px-3 py-2"
                minLength={8}
                placeholder="Leave blank to keep current password"
              />
              {form.password && form.password.length < 8 && (
                <p className="mt-1 text-xs text-red-600">Password must be at least 8 characters.</p>
              )}
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Role</label>
              <select
                value={form.role}
                onChange={(e) => setForm({ ...form, role: Number(e.target.value ) })}
                className="w-full rounded border px-3 py-2"
              >
                <option value={ROLE.Administrator}>Administrator</option>
                <option value={ROLE.Manager}>Manager</option>
                <option value={ROLE.Cashier}>Cashier</option>
                <option value={ROLE.InventoryStaff}>InventoryStaff</option>
              </select>
            </div>
            <div className="mb-3">
              <label className="mb-1 block text-sm">Status</label>
              <div className="flex items-center gap-2">
                <input
                  type="checkbox"
                  checked={form.isActive}
                  onChange={(e) =>
                    setForm({ ...form, isActive: e.target.checked })
                  }
                  className="rounded"
                />
                <span className="text-sm">Active</span>
              </div>
            </div>
            <div className="flex justify-end gap-2">
              <button
                type="button"
                onClick={() => setShowForm(false)}
                className="rounded border px-3 py-2"
              >
                Cancel
              </button>
              <button
                type="submit"
                disabled={createMutation.isPending || updateMutation.isPending}
                className="rounded bg-primary px-3 py-2 text-white disabled:opacity-50"
              >
                {editing ? 'Update' : 'Save'}
              </button>
            </div>
            {(createMutation.isError || updateMutation.isError) && (
              <p className="mt-2 text-sm text-red-600">
                {(createMutation.error || updateMutation.error)?.message}
              </p>
            )}
          </form>
        </div>
      )}

      {showDeleteConfirm && (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40">
          <div className="rounded-lg bg-white p-6 shadow text-center">
            <h3 className="mb-4 text-lg font-semibold text-primary-dark">Confirm Deletion</h3>
            <p className="mb-4">Are you sure you want to delete this user?</p>
            <div className="mt-4 flex justify-end gap-2">
              <button
                type="button"
                onClick={() => setShowDeleteConfirm(false)}
                className="rounded border px-3 py-2"
              >
                Cancel
              </button>
              <button
                onClick={() => {
                  deleteMutation.mutate(deletingId)
                  setShowDeleteConfirm(false)
                }}
                className="rounded bg-red-600 px-3 py-2 text-white"
              >
                Delete
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}