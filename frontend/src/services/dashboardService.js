import api from './api'

export async function getDashboardSummary() {
  const { data } = await api.get('/api/v1/dashboard/summary')
  return data
}