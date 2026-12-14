import { Mail, Phone } from 'lucide-react'
import type { AcceptedLead } from '../types'
import { LeadCardHeader } from './LeadCardHeader'
import { LeadDetails } from './LeadDetails'
import { LeadPrice } from './LeadPrice'

export function AcceptedLeadCard({ lead }: { lead: AcceptedLead }) {
  return (
    <article className="lead-card">
      <LeadCardHeader name={lead.contactFullName} createdAt={lead.createdAt} />
      <LeadDetails lead={lead}>
        <LeadPrice price={lead.price} />
      </LeadDetails>
      <div className="lead-card__section">
        <div className="lead-card__contacts">
          {lead.contactPhoneNumber && (
            <a className="lead-card__contact" href={`tel:${lead.contactPhoneNumber}`}>
              <Phone size={16} aria-hidden="true" />
              {lead.contactPhoneNumber}
            </a>
          )}
          {lead.contactEmail && (
            <a className="lead-card__contact" href={`mailto:${lead.contactEmail}`}>
              <Mail size={16} aria-hidden="true" />
              {lead.contactEmail}
            </a>
          )}
        </div>
        <p className="lead-card__description">{lead.description}</p>
      </div>
    </article>
  )
}
