import { getJson, post, postJson } from '../../api/http'
import type { AcceptedLead, InvitedLead, NewLead } from './types'

export const leadsApi = {
  getInvited: () => getJson<InvitedLead[]>('/api/leads/invited'),
  getAccepted: () => getJson<AcceptedLead[]>('/api/leads/accepted'),
  create: (lead: NewLead) => postJson<{ id: number }>('/api/leads', lead),
  accept: (id: number) => post(`/api/leads/${id}/accept`),
  decline: (id: number) => post(`/api/leads/${id}/decline`),
}
