import api from './api'

export async function getCustomerActivities(customerId, { page = 1, pageSize = 10, type, from, to } = {}) {
  const params = { page, pageSize }
  if (type !== undefined && type !== null && type !== '') params.type = type
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get(`/api/v1/customers/${customerId}/activities`, { params })
  return data
}

export async function createCustomerActivity(customerId, payload) {
  const { data } = await api.post(`/api/v1/customers/${customerId}/activities`, payload)
  return data
}

export async function updateCustomerActivity(customerId, activityId, payload) {
  const { data } = await api.put(`/api/v1/customers/${customerId}/activities/${activityId}`, payload)
  return data
}