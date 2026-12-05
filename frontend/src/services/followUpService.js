import api from './api'

export async function getFollowUps({ page = 1, pageSize = 10, customerId, assignedToUserId, status, priority, from, to, overdue } = {}) {
  const params = { page, pageSize }
  if (customerId) params.customerId = customerId
  if (assignedToUserId) params.assignedToUserId = assignedToUserId
  if (status !== undefined && status !== null && status !== '') params.status = status
  if (priority !== undefined && priority !== null && priority !== '') params.priority = priority
  if (from) params.from = from
  if (to) params.to = to
  if (overdue !== undefined) params.overdue = overdue
  const { data } = await api.get('/api/v1/followups', { params })
  return data
}

export async function getFollowUp(id) {
  const { data } = await api.get(`/api/v1/followups/${id}`)
  return data
}

export async function createFollowUp(payload) {
  const { data } = await api.post('/api/v1/followups', payload)
  return data
}

export async function updateFollowUp(id, payload) {
  const { data } = await api.put(`/api/v1/followups/${id}`, payload)
  return data
}

export async function completeFollowUp(id, notes) {
  const { data } = await api.patch(`/api/v1/followups/${id}/complete`, notes)
  return data
}

export async function cancelFollowUp(id) {
  const { data } = await api.patch(`/api/v1/followups/${id}/cancel`)
  return data
}