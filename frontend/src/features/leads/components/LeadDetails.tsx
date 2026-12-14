import { Briefcase, MapPin } from 'lucide-react'
import type { ReactNode } from 'react'
import type { LeadSummary } from '../types'

type LeadDetailsProps = {
  lead: LeadSummary
  children?: ReactNode
}

export function LeadDetails({ lead, children }: LeadDetailsProps) {
  return (
    <div className="lead-card__section lead-card__details">
      <span className="lead-card__detail">
        <MapPin size={16} aria-hidden="true" />
        {lead.suburb}
      </span>
      <span className="lead-card__detail">
        <Briefcase size={16} aria-hidden="true" />
        {lead.category}
      </span>
      <span className="lead-card__detail">Job ID: {lead.id}</span>
      {children}
    </div>
  )
}
