import api from './api'

export async function getSales({ status, customerId, saleNumber, from, to, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (status) params.status = status
  if (customerId) params.customerId = customerId
  if (saleNumber) params.saleNumber = saleNumber
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/sales', { params })
  return data
}

export async function createSale(payload = {}) {
  const { data } = await api.post('/api/v1/sales', payload)
  return data
}

export async function getSale(id) {
  const { data } = await api.get(`/api/v1/sales/${id}`)
  return data
}

export async function addSaleItem(saleId, payload) {
  const { data } = await api.post(`/api/v1/sales/${saleId}/items`, payload)
  return data
}

export async function removeSaleItem(saleId, itemId) {
  await api.delete(`/api/v1/sales/${saleId}/items/${itemId}`)
}

export async function updateSale(saleId, payload) {
  const { data } = await api.put(`/api/v1/sales/${saleId}`, payload)
  return data
}

export async function addPayment(saleId, payload) {
  const { data } = await api.post(`/api/v1/sales/${saleId}/payments`, payload)
  return data
}

export async function getPayments(saleId) {
  const { data } = await api.get(`/api/v1/sales/${saleId}/payments`)
  return data
}

export async function completeSale(saleId) {
  const { data } = await api.post(`/api/v1/sales/${saleId}/complete`)
  return data
}

export async function getReceipt(saleId) {
  const { data } = await api.get(`/api/v1/sales/${saleId}/receipt`)
  return data
}