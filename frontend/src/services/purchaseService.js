import api from './api'

export async function getPurchases({ status, supplierId, from, to, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (status) params.status = status
  if (supplierId) params.supplierId = supplierId
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/purchases', { params })
  return data
}

export async function getPurchase(id) {
  const { data } = await api.get(`/api/v1/purchases/${id}`)
  return data
}

export async function createPurchase(payload) {
  const { data } = await api.post('/api/v1/purchases', payload)
  return data
}

export async function updatePurchase(id, payload) {
  const { data } = await api.put(`/api/v1/purchases/${id}`, payload)
  return data
}

export async function orderPurchase(id) {
  const { data } = await api.post(`/api/v1/purchases/${id}/order`)
  return data
}

export async function receivePurchase(id, payload) {
  const { data } = await api.post(`/api/v1/purchases/${id}/receive`, payload)
  return data
}

export async function cancelPurchase(id) {
  await api.post(`/api/v1/purchases/${id}/cancel`)
}

export async function getReceivings(id) {
  const { data } = await api.get(`/api/v1/purchases/${id}/receivings`)
  return data
}