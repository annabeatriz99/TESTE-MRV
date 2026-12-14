import type { InvitedLead } from '../types'
import { LeadCardHeader } from './LeadCardHeader'
import { LeadDetails } from './LeadDetails'
import { LeadPrice } from './LeadPrice'

type InvitedLeadCardProps = {
  lead: InvitedLead
  onAccept: () => void
  onDecline: () => void
  isSubmitting?: boolean
  error?: string
}

export function InvitedLeadCard({ lead, onAccept, onDecline, isSubmitting = false, error }: InvitedLeadCardProps) {
  return (
    <article className="lead-card" aria-busy={isSubmitting}>
      <LeadCardHeader name={lead.contactFirstName} createdAt={lead.createdAt} />
      <LeadDetails lead={lead} />
      <p className="lead-card__section lead-card__description">{lead.description}</p>
      <footer className="lead-card__section lead-card__actions">
        <button type="button" className="button button--primary" onClick={onAccept} disabled={isSubmitting}>
          Accept
        </button>
        <button type="button" className="button button--secondary" onClick={onDecline} disabled={isSubmitting}>
          Decline
        </button>
        <LeadPrice price={lead.price} />
      </footer>
      {error && (
        <p className="lead-card__error" role="alert">
          {error}
        </p>
      )}
    </article>
  )
}
