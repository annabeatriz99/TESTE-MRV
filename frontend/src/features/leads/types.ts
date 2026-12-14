export type LeadSummary = {
  id: number
  createdAt: string
  suburb: string
  category: string
  description: string
  price: number
}

export type InvitedLead = LeadSummary & {
  contactFirstName: string
}

export type AcceptedLead = LeadSummary & {
  contactFullName: string
  contactPhoneNumber: string
  contactEmail: string
}

export type NewLead = {
  contactFirstName: string
  contactLastName: string
  contactPhoneNumber: string
  contactEmail: string
  suburb: string
  category: string
  description: string
  price: number
}

export type CreatedLead = {
  id: number
  contactEmail: string
}
