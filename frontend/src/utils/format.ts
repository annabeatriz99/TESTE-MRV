const dateTimeFormat = new Intl.DateTimeFormat('en-US', {
  month: 'long',
  day: 'numeric',
  year: 'numeric',
  hour: 'numeric',
  minute: '2-digit',
  hour12: true,
})

const priceFormat = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' })

export function formatLeadDate(value: string, now: Date = new Date()): string {
  const date = new Date(value)
  const parts = Object.fromEntries(dateTimeFormat.formatToParts(date).map(({ type, value }) => [type, value]))
  const year = date.getFullYear() === now.getFullYear() ? '' : ` ${parts.year}`

  return `${parts.month} ${parts.day}${year} @ ${parts.hour}:${parts.minute} ${parts.dayPeriod.toLowerCase()}`
}

export function formatPrice(value: number): string {
  return priceFormat.format(value)
}
