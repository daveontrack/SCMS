import api from './api'

export async function getCategories(includeInactive = false) {
  const { data } = await api.get('/api/v1/categories', { params: { includeInactive } })
  return data
}

export async function createCategory(payload) {
  const { data } = await api.post('/api/v1/categories', payload)
  return data
}

export async function updateCategory(id, payload) {
  const { data } = await api.put(`/api/v1/categories/${id}`, payload)
  return data
}

export async function deactivateCategory(id) {
  await api.patch(`/api/v1/categories/${id}/deactivate`)
}