import './App.css'
import CustomerSearch from './components/CustomerSearch'
import CustomerForm from './components/CustomerForm'
import type { CustomerFormHandle } from './components/CustomerForm'
import { useState, useRef } from 'react'

function Modal({ children, onClose }: { children: React.ReactNode; onClose?: () => void }) {
  return (
    <div style={{ position: 'fixed', left: 0, top: 0, right: 0, bottom: 0, background: 'rgba(0,0,0,0.4)', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
      <div style={{ background: 'white', padding: 16, borderRadius: 6, minWidth: 360 }}>
        {children}
        <div style={{ marginTop: 8 }}>
          <button onClick={onClose}>Close</button>
        </div>
      </div>
    </div>
  )
}

function App() {
  const [editingId, setEditingId] = useState<number | null>(null)
  const [showForm, setShowForm] = useState(false)
  const [refreshKey, setRefreshKey] = useState(0)
  const modalRef = useRef<CustomerFormHandle | null>(null)

  return (
    <div style={{ padding: 16 }}>
      <h1>Customer Search</h1>
      {!showForm && (
        <div style={{ marginBottom: 12 }}>
          <button onClick={() => { setEditingId(null); setShowForm(true); }}>Add New Customer</button>
        </div>
      )}

      {showForm ? (
        <Modal onClose={async () => {
          // ask form if it's safe to close
          const shouldClose = await (modalRef.current?.canClose?.() ?? true)
          if (shouldClose) setShowForm(false)
        }}>
          <CustomerForm ref={modalRef} id={editingId} onSaved={() => { setShowForm(false); setRefreshKey(k=>k+1); }} />
        </Modal>
      ) : (
        <CustomerSearch onEdit={(id) => { setEditingId(id); setShowForm(true); }} refreshKey={refreshKey} />
      )}
    </div>
  )
}

export default App
