import api from './api'

export async function getProducts({ search, categoryId, isActive, page = 1, pageSize = 20 } = {}) {
  const { data } = await api.get('/api/v1/products', {
    params: { search, categoryId, isActive, page, pageSize },
  })
  return data
}

export async function getProduct(id) {
  const { data } = await api.get(`/api/v1/products/${id}`)
  return data
}

export async function createProduct(payload) {
  const { data } = await api.post('/api/v1/products', payload)
  return data
}

export async function updateProduct(id, payload) {
  const { data } = await api.put(`/api/v1/products/${id}`, payload)
  return data
}

export async function deactivateProduct(id) {
  await api.patch(`/api/v1/products/${id}/deactivate`)
}