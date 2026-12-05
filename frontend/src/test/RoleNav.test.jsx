import { navForRole, ROLE } from '../utils/roles'

test('administrator sees users link', () => {
  const items = navForRole(ROLE.Administrator)
  expect(items.some((i) => i.label === 'Users')).toBe(true)
})

test('cashier does not see users link', () => {
  const items = navForRole(ROLE.Cashier)
  expect(items.some((i) => i.label === 'Users')).toBe(false)
})