import api from './api'

export async function getUsers() {
  const { data } = await api.get('/api/v1/users')
  return data
}

export async function createUser(payload) {
  const { data } = await api.post('/api/v1/users', payload)
  return data
}

export async function updateUser(id, payload) {
  const { data } = await api.put(`/api/v1/users/${id}`, payload)
  return data
}

export async function deleteUser(id) {
  const { data } = await api.delete(`/api/v1/users/${id}`)
  return data
}