import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { AcceptedLead } from '../types'
import { AcceptedLeadCard } from './AcceptedLeadCard'

const lead: AcceptedLead = {
  id: 5121931,
  contactFullName: 'Chris Sanderson',
  contactPhoneNumber: '04987654321',
  contactEmail: 'another.fake@hipmail.com',
  createdAt: '2018-08-30T11:14:00Z',
  suburb: 'Quinns Rocks 6030',
  category: 'Home Renovations',
  description: 'Convert the front building into a self contained living area.',
  price: 32,
}

describe('AcceptedLeadCard', () => {
  it('shows the full contact details', () => {
    render(<AcceptedLeadCard lead={lead} />)

    expect(screen.getByRole('heading', { name: 'Chris Sanderson' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: '04987654321' })).toHaveAttribute('href', 'tel:04987654321')
    expect(screen.getByRole('link', { name: 'another.fake@hipmail.com' })).toHaveAttribute(
      'href',
      'mailto:another.fake@hipmail.com',
    )
    expect(screen.getByText('$32.00')).toBeInTheDocument()
    expect(screen.queryByRole('button')).not.toBeInTheDocument()
  })
})
