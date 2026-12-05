import api from './api'

export async function login(username, password) {
  const { data } = await api.post('/api/v1/auth/login', { username, password })
  return data
}