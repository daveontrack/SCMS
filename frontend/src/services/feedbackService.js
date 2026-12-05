import api from './api'

export async function getCustomerFeedback(customerId, { page = 1, pageSize = 10, type, status, category, from, to } = {}) {
  const params = { page, pageSize }
  if (type !== undefined && type !== null && type !== '') params.type = type
  if (status !== undefined && status !== null && status !== '') params.status = status
  if (category !== undefined && category !== null && category !== '') params.category = category
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get(`/api/v1/customers/${customerId}/feedback`, { params })
  return data
}

export async function getFeedback(id) {
  const { data } = await api.get(`/api/v1/feedback/${id}`)
  return data
}

export async function createFeedback(customerId, payload) {
  const { data } = await api.post(`/api/v1/customers/${customerId}/feedback`, payload)
  return data
}

export async function updateFeedback(id, payload) {
  const { data } = await api.put(`/api/v1/feedback/${id}`, payload)
  return data
}