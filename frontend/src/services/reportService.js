import api from './api'

export async function getTopCustomers({ from, to, limit = 5 } = {}) {
  const params = { limit }
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/top-customers', { params })
  return data
}

export async function getRepeatCustomers({ from, to, limit = 100 } = {}) {
  const params = { limit }
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/repeat-customers', { params })
  return data
}

export async function getSalesReport({ from, to, groupBy = 'day' } = {}) {
  const params = { groupBy }
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/sales', { params })
  return data
}

export async function getTopProducts({ from, to, limit = 10 } = {}) {
  const params = { limit }
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/top-products', { params })
  return data
}

export async function getSalesByCategory({ from, to } = {}) {
  const params = {}
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/sales-by-category', { params })
  return data
}

export async function getSalesByPaymentMethod({ from, to } = {}) {
  const params = {}
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/sales-by-payment-method', { params })
  return data
}

export async function getInventoryReport({ categoryId, lowStockOnly, isActive, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (categoryId) params.categoryId = categoryId
  if (lowStockOnly !== undefined) params.lowStockOnly = lowStockOnly
  if (isActive !== undefined) params.isActive = isActive
  const { data } = await api.get('/api/v1/reports/inventory', { params })
  return data
}

export async function getLowStockReport() {
  const { data } = await api.get('/api/v1/reports/low-stock')
  return data
}

export async function getOutOfStockReport() {
  const { data } = await api.get('/api/v1/reports/out-of-stock')
  return data
}

export async function getMovementsReport({ productId, movementType, from, to, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (productId) params.productId = productId
  if (movementType !== undefined && movementType !== null && movementType !== '') params.movementType = movementType
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/movements', { params })
  return data
}

export async function getReconciliationReport() {
  const { data } = await api.get('/api/v1/reports/reconciliation')
  return data
}

export async function getPurchaseReport({ from, to, supplierId, status, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (from) params.from = from
  if (to) params.to = to
  if (supplierId) params.supplierId = supplierId
  if (status) params.status = status
  const { data } = await api.get('/api/v1/reports/purchases', { params })
  return data
}

export async function getPurchaseSummary({ from, to } = {}) {
  const params = {}
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/purchases/summary', { params })
  return data
}

export async function getPurchasesBySupplier({ from, to } = {}) {
  const params = {}
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/purchases/by-supplier', { params })
  return data
}

export async function getReceivingHistory({ from, to, page = 1, pageSize = 20 } = {}) {
  const params = { page, pageSize }
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/purchases/receiving-history', { params })
  return data
}

export async function getPaymentsSummary({ from, to } = {}) {
  const params = {}
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/payments', { params })
  return data
}

export async function getProfitability({ from, to } = {}) {
  const params = {}
  if (from) params.from = from
  if (to) params.to = to
  const { data } = await api.get('/api/v1/reports/profitability', { params })
  return data
}