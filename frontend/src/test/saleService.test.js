import { vi } from 'vitest'
import * as saleService from '../services/saleService'

vi.mock('../services/api', () => ({
  default: { get: vi.fn(), post: vi.fn(), put: vi.fn(), delete: vi.fn() },
}))

import api from '../services/api'

test('getSales calls api', async () => {
  api.get.mockResolvedValue({ data: { items: [], totalCount: 0 } })
  const res = await saleService.getSales({ page: 1 })
  expect(api.get).toHaveBeenCalled()
  expect(res.totalCount).toBe(0)
})

test('addPayment calls api', async () => {
  api.post.mockResolvedValue({ data: { id: 'p1' } })
  const res = await saleService.addPayment('s1', { paymentMethod: 0, amount: 5 })
  expect(api.post).toHaveBeenCalled()
  expect(res.id).toBe('p1')
})

test('getReceipt calls api', async () => {
  api.get.mockResolvedValue({ data: { saleNumber: 'S-1' } })
  const res = await saleService.getReceipt('s1')
  expect(res.saleNumber).toBe('S-1')
})