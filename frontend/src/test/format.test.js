import { formatETB } from '../utils/format'

test('formats zero', () => {
  expect(formatETB(0)).toContain('0')
})

test('formats decimal', () => {
  expect(formatETB(12.5)).toContain('12')
})