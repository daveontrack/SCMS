import { api } from '../services/api'

test('api instance has baseURL', () => {
  expect(api.defaults.baseURL).toBeDefined()
})