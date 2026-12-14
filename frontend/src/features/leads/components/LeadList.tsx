import type { UseQueryResult } from '@tanstack/react-query'
import type { ReactNode } from 'react'

type LeadListProps<T extends { id: number }> = {
  query: UseQueryResult<T[]>
  emptyMessage: string
  renderLead: (lead: T) => ReactNode
}

export function LeadList<T extends { id: number }>({ query, emptyMessage, renderLead }: LeadListProps<T>) {
  if (query.isPending) {
    return <p className="lead-list__status">Loading leads…</p>
  }

  if (query.isError) {
    return (
      <div className="lead-list__status" role="alert">
        <p>Could not load leads: {query.error.message}</p>
        <button type="button" className="button button--secondary" onClick={() => void query.refetch()}>
          Try again
        </button>
      </div>
    )
  }

  if (query.data.length === 0) {
    return <p className="lead-list__status">{emptyMessage}</p>
  }

  return (
    <ul className="lead-list">
      {query.data.map((lead) => (
        <li key={lead.id}>{renderLead(lead)}</li>
      ))}
    </ul>
  )
}
