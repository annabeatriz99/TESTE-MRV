import { screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { renderWithQueryClient } from '../../../test/renderWithQueryClient'
import type { NewLead } from '../types'
import { NewLeadForm } from './NewLeadForm'

const newLead: NewLead = {
  contactFirstName: 'Laura',
  contactLastName: 'Smith',
  contactPhoneNumber: '0412 000 111',
  contactEmail: 'laura.smith@example.com',
  suburb: 'Bondi 2026',
  category: 'Electricians',
  description: 'Install 6 LED downlights',
  price: 180.5,
}

async function fillForm() {
  await userEvent.type(screen.getByLabelText('First name'), newLead.contactFirstName)
  await userEvent.type(screen.getByLabelText('Last name'), newLead.contactLastName)
  await userEvent.type(screen.getByLabelText('Phone'), newLead.contactPhoneNumber)
  await userEvent.type(screen.getByLabelText('Email'), newLead.contactEmail)
  await userEvent.type(screen.getByLabelText('Suburb'), newLead.suburb)
  await userEvent.type(screen.getByLabelText('Category'), newLead.category)
  await userEvent.type(screen.getByLabelText('Price (USD)'), String(newLead.price))
  await userEvent.type(screen.getByLabelText('Description'), newLead.description)
}

describe('NewLeadForm', () => {
  it('sends the lead to the API and reports the created id', async () => {
    const fetchMock = vi.fn(async (_path: string, _init?: RequestInit) => Response.json({ id: 6000000 }, { status: 201 }))
    vi.stubGlobal('fetch', fetchMock)
    const onCreated = vi.fn()
    renderWithQueryClient(<NewLeadForm onCreated={onCreated} onCancel={vi.fn()} />)

    await fillForm()
    await userEvent.click(screen.getByRole('button', { name: 'Create lead' }))

    await waitFor(() => expect(onCreated).toHaveBeenCalledWith({ id: 6000000, contactEmail: newLead.contactEmail }))
    const [path, init] = fetchMock.mock.calls[0]
    expect(path).toBe('/api/leads')
    expect(init?.method).toBe('POST')
    expect(JSON.parse(String(init?.body))).toEqual(newLead)
  })

  it('shows the validation errors returned by the API next to each field', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn(async () =>
        Response.json(
          { title: 'One or more fields are invalid', errors: { contactEmail: ["'Contact Email' is not a valid email address."] } },
          { status: 400 },
        ),
      ),
    )
    const onCreated = vi.fn()
    renderWithQueryClient(<NewLeadForm onCreated={onCreated} onCancel={vi.fn()} />)

    await fillForm()
    await userEvent.click(screen.getByRole('button', { name: 'Create lead' }))

    expect(await screen.findByText("'Contact Email' is not a valid email address.")).toBeInTheDocument()
    expect(screen.getByLabelText('Email')).toHaveAttribute('aria-invalid', 'true')
    expect(onCreated).not.toHaveBeenCalled()
  })

  it('shows a general message when the API fails without field errors', async () => {
    vi.stubGlobal('fetch', vi.fn(async () => Response.json({ title: 'Server error' }, { status: 500 })))
    renderWithQueryClient(<NewLeadForm onCreated={vi.fn()} onCancel={vi.fn()} />)

    await fillForm()
    await userEvent.click(screen.getByRole('button', { name: 'Create lead' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Server error')
  })

  it('calls onCancel when the user cancels', async () => {
    const onCancel = vi.fn()
    renderWithQueryClient(<NewLeadForm onCreated={vi.fn()} onCancel={onCancel} />)

    await userEvent.click(screen.getByRole('button', { name: 'Cancel' }))

    expect(onCancel).toHaveBeenCalledOnce()
  })
})
