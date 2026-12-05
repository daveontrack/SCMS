import api from './api'

export async function getLoyaltySummary(customerId) {
  const { data } = await api.get(`/api/v1/customers/${customerId}/loyalty`)
  return data
}

export async function getLoyaltyTransactions(customerId, { page = 1, pageSize = 10 } = {}) {
  const { data } = await api.get(`/api/v1/customers/${customerId}/loyalty/transactions`, { params: { page, pageSize } })
  return data
}