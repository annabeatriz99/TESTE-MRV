import type { FormEvent } from 'react'
import { ApiError } from '../../../api/http'
import { FormField } from '../../../components/FormField'
import { useCreateLead } from '../hooks'
import type { CreatedLead, NewLead } from '../types'

type NewLeadFormProps = {
  onCreated: (lead: CreatedLead) => void
  onCancel: () => void
}

export function NewLeadForm({ onCreated, onCancel }: NewLeadFormProps) {
  const { mutate, isPending, error } = useCreateLead()
  const fieldErrors = error instanceof ApiError ? error.fieldErrors : {}
  const formError = error && Object.keys(fieldErrors).length === 0 ? error.message : undefined

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const lead = toNewLead(new FormData(event.currentTarget))

    mutate(lead, { onSuccess: ({ id }) => onCreated({ id, contactEmail: lead.contactEmail }) })
  }

  return (
    <form className="lead-form" aria-labelledby="new-lead-title" onSubmit={handleSubmit}>
      <h2 id="new-lead-title" className="lead-form__title">
        New lead
      </h2>

      <div className="lead-form__grid">
        <FormField name="contactFirstName" label="First name" errors={fieldErrors.contactFirstName}>
          {(control) => <input {...control} required maxLength={100} autoComplete="given-name" />}
        </FormField>
        <FormField name="contactLastName" label="Last name" errors={fieldErrors.contactLastName}>
          {(control) => <input {...control} maxLength={100} autoComplete="family-name" />}
        </FormField>
        <FormField name="contactPhoneNumber" label="Phone" errors={fieldErrors.contactPhoneNumber}>
          {(control) => <input {...control} type="tel" required maxLength={30} autoComplete="tel" />}
        </FormField>
        <FormField name="contactEmail" label="Email" errors={fieldErrors.contactEmail}>
          {(control) => <input {...control} type="email" required maxLength={254} autoComplete="email" />}
        </FormField>
        <FormField name="suburb" label="Suburb" errors={fieldErrors.suburb}>
          {(control) => <input {...control} required maxLength={100} placeholder="Yanderra 2574" />}
        </FormField>
        <FormField name="category" label="Category" errors={fieldErrors.category}>
          {(control) => <input {...control} required maxLength={100} placeholder="Painters" />}
        </FormField>
        <FormField name="price" label="Price (USD)" errors={fieldErrors.price}>
          {(control) => <input {...control} type="number" required min={0} step={0.01} />}
        </FormField>
        <FormField name="description" label="Description" errors={fieldErrors.description} wide>
          {(control) => <textarea {...control} required maxLength={2000} rows={3} />}
        </FormField>
      </div>

      {formError && (
        <p className="lead-form__error" role="alert">
          {formError}
        </p>
      )}

      <div className="lead-form__actions">
        <button type="submit" className="button button--primary" disabled={isPending}>
          {isPending ? 'Creating…' : 'Create lead'}
        </button>
        <button type="button" className="button button--secondary" onClick={onCancel} disabled={isPending}>
          Cancel
        </button>
      </div>
    </form>
  )
}

function toNewLead(data: FormData): NewLead {
  const text = (name: keyof NewLead) => String(data.get(name) ?? '').trim()

  return {
    contactFirstName: text('contactFirstName'),
    contactLastName: text('contactLastName'),
    contactPhoneNumber: text('contactPhoneNumber'),
    contactEmail: text('contactEmail'),
    suburb: text('suburb'),
    category: text('category'),
    description: text('description'),
    price: Number(text('price')),
  }
}
