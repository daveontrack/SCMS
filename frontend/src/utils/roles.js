export const ROLE = {
  Administrator: 0,
  Manager: 1,
  Cashier: 2,
  InventoryStaff: 3,
}

export const ROLE_LABELS = {
  0: 'Administrator',
  1: 'Manager',
  2: 'Cashier',
  3: 'InventoryStaff',
}

export function navForRole(role) {
  const base = [{ to: '/app', label: 'Dashboard' }]
  if (role === ROLE.Administrator || role === ROLE.Manager) {
    base.push({ to: '/app/reports', label: 'Reports' })
  }
  if (role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.Cashier) {
    base.push({ to: '/app/sales', label: 'Sales / POS' })
    base.push({ to: '/app/sales/history', label: 'Sales History' })
  }
  if (role === ROLE.Administrator || role === ROLE.InventoryStaff || role === ROLE.Manager) {
    base.push({ to: '/app/inventory', label: 'Inventory' })
    base.push({ to: '/app/suppliers', label: 'Suppliers' })
    base.push({ to: '/app/purchases', label: 'Purchases' })
  }
  if (role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.InventoryStaff || role === ROLE.Cashier) {
    base.push({ to: '/app/products', label: 'Products' })
  }
  if (role === ROLE.Administrator || role === ROLE.Manager || role === ROLE.Cashier) {
    base.push({ to: '/app/customers', label: 'Customers' })
    base.push({ to: '/app/followups', label: 'Follow-ups' })
  }
  if (role === ROLE.Administrator || role === ROLE.Manager) {
    base.push({ to: '/app/discounts', label: 'Discounts' })
    base.push({ to: '/app/categories', label: 'Categories' })
    base.push({ to: '/app/master-data', label: 'Master Data' })
    base.push({ to: '/app/users', label: 'Users' })
  }
  return base
}