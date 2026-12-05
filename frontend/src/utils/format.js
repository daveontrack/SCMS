export function formatETB(value) {
  const n = Number(value ?? 0)
  return new Intl.NumberFormat('en-ET', { style: 'currency', currency: 'ETB' }).format(n)
}