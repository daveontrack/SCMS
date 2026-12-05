import api from './api'

export async function getDiscounts({ page = 1, pageSize = 20, active } = {}) {
  const params = { page, pageSize }
  if (active !== undefined) params.active = active
  const { data } = await api.get('/api/v1/discounts', { params })
  return data
}

export async function getDiscount(id) {
  const { data } = await api.get(`/api/v1/discounts/${id}`)
  return data
}

export async function createDiscount(payload) {
  const { data } = await api.post('/api/v1/discounts', payload)
  return data
}

export async function updateDiscount(id, payload) {
  const { data } = await api.put(`/api/v1/discounts/${id}`, payload)
  return data
}