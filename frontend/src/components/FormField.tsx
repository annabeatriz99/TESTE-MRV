import type { ReactNode } from 'react'

type ControlProps = {
  id: string
  name: string
  'aria-invalid': boolean
  'aria-describedby'?: string
}

type FormFieldProps = {
  name: string
  label: string
  errors?: string[]
  wide?: boolean
  children: (control: ControlProps) => ReactNode
}

export function FormField({ name, label, errors = [], wide = false, children }: FormFieldProps) {
  const errorId = `${name}-error`
  const hasErrors = errors.length > 0

  return (
    <div className={wide ? 'field field--wide' : 'field'}>
      <label className="field__label" htmlFor={name}>
        {label}
      </label>
      {children({ id: name, name, 'aria-invalid': hasErrors, 'aria-describedby': hasErrors ? errorId : undefined })}
      {hasErrors && (
        <p id={errorId} className="field__error">
          {errors.join(' ')}
        </p>
      )}
    </div>
  )
}
