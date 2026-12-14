import { useAcceptedLeads } from '../hooks'
import { AcceptedLeadCard } from './AcceptedLeadCard'
import { LeadList } from './LeadList'

export function AcceptedLeadsTab() {
  const query = useAcceptedLeads()

  return (
    <LeadList
      query={query}
      emptyMessage="You have not accepted any leads yet."
      renderLead={(lead) => <AcceptedLeadCard lead={lead} />}
    />
  )
}
