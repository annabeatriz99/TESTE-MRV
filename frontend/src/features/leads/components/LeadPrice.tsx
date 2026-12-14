import { formatPrice } from '../../../utils/format'

export function LeadPrice({ price }: { price: number }) {
  return (
    <span className="lead-card__price">
      <strong>{formatPrice(price)}</strong> Lead Invitation
    </span>
  )
}
