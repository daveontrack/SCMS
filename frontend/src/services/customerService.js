import api from './api'

export async function getCustomers({ search, isActive, page = 1, pageSize = 20 } = {}) {
  const { data } = await api.get('/api/v1/customers', { params: { search, isActive, page, pageSize } })
  return data
}

export async function getCustomer(id) {
  const { data } = await api.get(`/api/v1/customers/${id}`)
  return data
}

export async function createCustomer(payload) {
  const { data } = await api.post('/api/v1/customers', payload)
  return data
}

export async function updateCustomer(id, payload) {
  const { data } = await api.put(`/api/v1/customers/${id}`, payload)
  return data
}

export async function deactivateCustomer(id) {
  await api.patch(`/api/v1/customers/${id}/deactivate`)
}

export async function getCustomerSales(id, { page = 1, pageSize = 10 } = {}) {
  const { data } = await api.get(`/api/v1/customers/${id}/sales`, { params: { page, pageSize } })
  return data
}