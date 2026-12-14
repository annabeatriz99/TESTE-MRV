import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import type { InvitedLead } from '../types'
import { InvitedLeadCard } from './InvitedLeadCard'

const lead: InvitedLead = {
  id: 5577421,
  contactFirstName: 'Bill',
  createdAt: '2026-01-04T14:37:00Z',
  suburb: 'Yanderra 2574',
  category: 'Painters',
  description: 'Need to paint 2 aluminum windows and a sliding glass door',
  price: 62,
}

describe('InvitedLeadCard', () => {
  it('shows the lead information without the contact details', () => {
    render(<InvitedLeadCard lead={lead} onAccept={vi.fn()} onDecline={vi.fn()} />)

    expect(screen.getByRole('heading', { name: 'Bill' })).toBeInTheDocument()
    expect(screen.getByText('Yanderra 2574')).toBeInTheDocument()
    expect(screen.getByText('Painters')).toBeInTheDocument()
    expect(screen.getByText('Job ID: 5577421')).toBeInTheDocument()
    expect(screen.getByText(lead.description)).toBeInTheDocument()
    expect(screen.getByText('$62.00')).toBeInTheDocument()
    expect(screen.queryByRole('link')).not.toBeInTheDocument()
  })

  it('calls the matching handler for each action', async () => {
    const onAccept = vi.fn()
    const onDecline = vi.fn()
    render(<InvitedLeadCard lead={lead} onAccept={onAccept} onDecline={onDecline} />)

    await userEvent.click(screen.getByRole('button', { name: 'Accept' }))
    await userEvent.click(screen.getByRole('button', { name: 'Decline' }))

    expect(onAccept).toHaveBeenCalledOnce()
    expect(onDecline).toHaveBeenCalledOnce()
  })

  it('disables the actions while submitting and shows errors', () => {
    render(
      <InvitedLeadCard lead={lead} onAccept={vi.fn()} onDecline={vi.fn()} isSubmitting error="Lead was already accepted." />,
    )

    expect(screen.getByRole('button', { name: 'Accept' })).toBeDisabled()
    expect(screen.getByRole('button', { name: 'Decline' })).toBeDisabled()
    expect(screen.getByRole('alert')).toHaveTextContent('Lead was already accepted.')
  })
})
