import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { leadsApi } from './api'

type LeadDecision = 'accept' | 'decline'

const leadKeys = {
  all: ['leads'] as const,
  invited: ['leads', 'invited'] as const,
  accepted: ['leads', 'accepted'] as const,
}

export function useInvitedLeads() {
  return useQuery({ queryKey: leadKeys.invited, queryFn: leadsApi.getInvited })
}

export function useAcceptedLeads() {
  return useQuery({ queryKey: leadKeys.accepted, queryFn: leadsApi.getAccepted })
}

export function useCreateLead() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: leadsApi.create,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: leadKeys.all }),
  })
}

export function useLeadDecision(leadId: number) {
  const queryClient = useQueryClient()

  const { mutate, isPending, error } = useMutation({
    mutationFn: (decision: LeadDecision) => leadsApi[decision](leadId),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: leadKeys.all }),
  })

  return {
    accept: () => mutate('accept'),
    decline: () => mutate('decline'),
    isPending,
    error: error?.message,
  }
}
