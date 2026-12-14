import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { App } from './App'
import { renderWithQueryClient } from './test/renderWithQueryClient'

describe('App', () => {
  it('creates a lead and confirms that the invitation email was sent', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn(async (_path: string, init?: RequestInit) =>
        init?.method === 'POST' ? Response.json({ id: 6000000 }, { status: 201 }) : Response.json([]),
      ),
    )
    renderWithQueryClient(<App />)

    await userEvent.click(screen.getByRole('button', { name: 'New lead' }))
    await userEvent.type(screen.getByLabelText('First name'), 'Laura')
    await userEvent.type(screen.getByLabelText('Phone'), '0412000111')
    await userEvent.type(screen.getByLabelText('Email'), 'laura.smith@example.com')
    await userEvent.type(screen.getByLabelText('Suburb'), 'Bondi 2026')
    await userEvent.type(screen.getByLabelText('Category'), 'Electricians')
    await userEvent.type(screen.getByLabelText('Price (USD)'), '180')
    await userEvent.type(screen.getByLabelText('Description'), 'Install 6 LED downlights')
    await userEvent.click(screen.getByRole('button', { name: 'Create lead' }))

    expect(await screen.findByRole('status')).toHaveTextContent(
      'Lead 6000000 created. An invitation email was sent to laura.smith@example.com.',
    )
    expect(screen.queryByRole('form')).not.toBeInTheDocument()
  })
})
