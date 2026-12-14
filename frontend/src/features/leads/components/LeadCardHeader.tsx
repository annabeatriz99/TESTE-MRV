import { formatLeadDate } from '../../../utils/format'

type LeadCardHeaderProps = {
  name: string
  createdAt: string
}

export function LeadCardHeader({ name, createdAt }: LeadCardHeaderProps) {
  return (
    <header className="lead-card__header">
      <span className="lead-card__avatar" aria-hidden="true">
        {name.charAt(0).toUpperCase()}
      </span>
      <div>
        <h2 className="lead-card__name">{name}</h2>
        <time className="lead-card__date" dateTime={createdAt}>
          {formatLeadDate(createdAt)}
        </time>
      </div>
    </header>
  )
}
