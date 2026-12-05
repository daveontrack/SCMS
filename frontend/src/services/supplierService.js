import api from './api'

export async function getSuppliers({ search, isActive, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (search) params.search = search
  if (isActive !== undefined) params.isActive = isActive
  const { data } = await api.get('/api/v1/suppliers', { params })
  return data
}

export async function getSupplier(id) {
  const { data } = await api.get(`/api/v1/suppliers/${id}`)
  return data
}

export async function createSupplier(payload) {
  const { data } = await api.post('/api/v1/suppliers', payload)
  return data
}

export async function updateSupplier(id, payload) {
  const { data } = await api.put(`/api/v1/suppliers/${id}`, payload)
  return data
}

export async function deactivateSupplier(id) {
  await api.patch(`/api/v1/suppliers/${id}/deactivate`)
}