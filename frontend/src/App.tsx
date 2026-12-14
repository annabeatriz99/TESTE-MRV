import { useState } from 'react'
import { Tabs, type Tab } from './components/Tabs'
import { AcceptedLeadsTab } from './features/leads/components/AcceptedLeadsTab'
import { InvitedLeadsTab } from './features/leads/components/InvitedLeadsTab'
import { NewLeadForm } from './features/leads/components/NewLeadForm'
import type { CreatedLead } from './features/leads/types'

type LeadTab = 'invited' | 'accepted'

const tabs: Tab<LeadTab>[] = [
  { id: 'invited', label: 'Invited' },
  { id: 'accepted', label: 'Accepted' },
]

export function App() {
  const [activeTab, setActiveTab] = useState<LeadTab>('invited')
  const [isCreatingLead, setIsCreatingLead] = useState(false)
  const [notice, setNotice] = useState<string>()

  function openNewLeadForm() {
    setNotice(undefined)
    setIsCreatingLead(true)
  }

  function handleLeadCreated({ id, contactEmail }: CreatedLead) {
    setIsCreatingLead(false)
    setActiveTab('invited')
    setNotice(`Lead ${id} created. An invitation email was sent to ${contactEmail}.`)
  }

  return (
    <main className="app">
      <header className="app__header">
        <h1 className="app__title">Leads</h1>
        {!isCreatingLead && (
          <button type="button" className="button button--primary" onClick={openNewLeadForm}>
            New lead
          </button>
        )}
      </header>

      {notice && (
        <p className="app__notice" role="status">
          {notice}
        </p>
      )}

      {isCreatingLead && <NewLeadForm onCreated={handleLeadCreated} onCancel={() => setIsCreatingLead(false)} />}

      <Tabs tabs={tabs} activeTab={activeTab} onChange={setActiveTab} />
      <section role="tabpanel" aria-labelledby={`tab-${activeTab}`}>
        {activeTab === 'invited' ? <InvitedLeadsTab /> : <AcceptedLeadsTab />}
      </section>
    </main>
  )
}
