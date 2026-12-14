import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { renderWithQueryClient } from '../../../test/renderWithQueryClient'
import type { InvitedLead } from '../types'
import { InvitedLeadsTab } from './InvitedLeadsTab'

const bill: InvitedLead = {
  id: 5577421,
  contactFirstName: 'Bill',
  createdAt: '2026-01-04T14:37:00Z',
  suburb: 'Yanderra 2574',
  category: 'Painters',
  description: 'Need to paint 2 aluminum windows and a sliding glass door',
  price: 62,
}

function stubLeadsApi(initialLeads: InvitedLead[]) {
  let invitedLeads = initialLeads

  const fetchMock = vi.fn(async (path: string, init?: RequestInit) => {
    if (init?.method === 'POST') {
      invitedLeads = invitedLeads.filter((lead) => !path.startsWith(`/api/leads/${lead.id}/`))
      return new Response(null, { status: 204 })
    }

    return Response.json(invitedLeads)
  })

  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

describe('InvitedLeadsTab', () => {
  it('accepts a lead and removes it from the list', async () => {
    const fetchMock = stubLeadsApi([bill])
    renderWithQueryClient(<InvitedLeadsTab />)

    await userEvent.click(await screen.findByRole('button', { name: 'Accept' }))

    expect(await screen.findByText('There are no new lead invitations.')).toBeInTheDocument()
    expect(fetchMock).toHaveBeenCalledWith('/api/leads/5577421/accept', { method: 'POST' })
  })

  it('shows the error returned by the API', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn(async () => Response.json({ title: 'Server error', detail: 'Database is unavailable.' }, { status: 500 })),
    )
    renderWithQueryClient(<InvitedLeadsTab />)

    expect(await screen.findByRole('alert')).toHaveTextContent('Could not load leads: Database is unavailable.')
  })
})
