import { describe, expect, it } from 'vitest'
import { formatLeadDate, formatPrice } from './format'

describe('formatLeadDate', () => {
  const now = new Date(2026, 11, 14, 9, 0)

  it('omits the year for dates in the current year', () => {
    const createdAt = new Date(2026, 0, 4, 14, 37).toISOString()

    expect(formatLeadDate(createdAt, now)).toBe('January 4 @ 2:37 pm')
  })

  it('includes the year for dates in previous years', () => {
    const createdAt = new Date(2018, 8, 5, 10, 36).toISOString()

    expect(formatLeadDate(createdAt, now)).toBe('September 5 2018 @ 10:36 am')
  })
})

describe('formatPrice', () => {
  it('formats values as US dollars', () => {
    expect(formatPrice(62)).toBe('$62.00')
    expect(formatPrice(1250.5)).toBe('$1,250.50')
  })
})
