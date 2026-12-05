import api from './api'

export async function getStock({ productId, categoryId, lowStock, isActive, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (productId) params.productId = productId
  if (categoryId) params.categoryId = categoryId
  if (lowStock !== undefined) params.lowStock = lowStock
  if (isActive !== undefined) params.isActive = isActive
  const { data } = await api.get('/api/v1/inventory/stock', { params })
  return data
}

export async function getStockByProduct(productId) {
  const { data } = await api.get(`/api/v1/inventory/stock/${productId}`)
  return data
}

export async function getMovements({ productId, movementType, from, to, performedBy, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (productId) params.productId = productId
  if (movementType !== undefined && movementType !== null && movementType !== '') params.movementType = movementType
  if (from) params.from = from
  if (to) params.to = to
  if (performedBy) params.performedBy = performedBy
  const { data } = await api.get('/api/v1/inventory/movements', { params })
  return data
}

export async function recordAdjustment(payload) {
  const { data } = await api.post('/api/v1/inventory/adjustments', payload)
  return data
}

export async function reverseMovement(id, reason) {
  const { data } = await api.post(`/api/v1/inventory/movements/${id}/reverse`, { reason })
  return data
}

export async function getLowStock() {
  const { data } = await api.get('/api/v1/inventory/low-stock')
  return data
}

export async function setThreshold(productId, lowStockThreshold) {
  const { data } = await api.put(`/api/v1/inventory/thresholds/${productId}`, { lowStockThreshold })
  return data
}

export async function reconcile() {
  const { data } = await api.get('/api/v1/inventory/reconcile')
  return data
}