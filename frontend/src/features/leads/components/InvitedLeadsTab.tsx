import { useInvitedLeads, useLeadDecision } from '../hooks'
import type { InvitedLead } from '../types'
import { InvitedLeadCard } from './InvitedLeadCard'
import { LeadList } from './LeadList'

export function InvitedLeadsTab() {
  const query = useInvitedLeads()

  return (
    <LeadList
      query={query}
      emptyMessage="There are no new lead invitations."
      renderLead={(lead) => <InvitedLeadItem lead={lead} />}
    />
  )
}

function InvitedLeadItem({ lead }: { lead: InvitedLead }) {
  const { accept, decline, isPending, error } = useLeadDecision(lead.id)

  return (
    <InvitedLeadCard lead={lead} onAccept={accept} onDecline={decline} isSubmitting={isPending} error={error} />
  )
}
