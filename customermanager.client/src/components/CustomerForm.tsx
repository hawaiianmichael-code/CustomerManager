import React, { useEffect, useState, forwardRef, useImperativeHandle } from 'react'
import { getCustomer, createCustomer, updateCustomer } from '../services/customerService'

type Props = {
  id?: number | null
  onSaved?: () => void
}

export type CustomerFormHandle = {
  canClose: () => Promise<boolean>
}

const maxName = 100
const maxEmail = 254
const maxPhone = 20
const maxCompany = 200

const CustomerForm = forwardRef<CustomerFormHandle, Props>(({ id, onSaved }, ref) => {
  const [firstName, setFirstName] = useState('')
  const [lastName, setLastName] = useState('')
  const [email, setEmail] = useState('')
  const [phone, setPhone] = useState('')
  const [companyName, setCompanyName] = useState('')
  const [isActive, setIsActive] = useState(true)

  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string,string>>({})
  const [dirty, setDirty] = useState(false)

  useEffect(() => {
    if (!id) return
    setLoading(true)
    getCustomer(id)
      .then(c => {
        setFirstName(c.firstName ?? '')
        setLastName(c.lastName ?? '')
        setEmail(c.email ?? '')
        setPhone(c.phone ?? '')
        setCompanyName(c.companyName ?? '')
        setIsActive(c.isActive ?? true)
        setDirty(false)
      })
      .catch(e => setError(String(e)))
      .finally(() => setLoading(false))
  }, [id])

  useEffect(() => {
    const handler = (e: BeforeUnloadEvent) => {
      if (dirty) {
        e.preventDefault()
        e.returnValue = ''
      }
    }
    window.addEventListener('beforeunload', handler)
    return () => window.removeEventListener('beforeunload', handler)
  }, [dirty])

  useImperativeHandle(ref, () => ({
    canClose: async () => {
      if (!dirty) return true
      return confirm('You have unsaved changes. Discard them?')
    }
  }))

  function markDirty() { setDirty(true) }

  function validate(): boolean {
    const errors: Record<string,string> = {}
    if (!firstName.trim()) errors.firstName = 'First name is required'
    if (!lastName.trim()) errors.lastName = 'Last name is required'
    if (firstName.length > maxName) errors.firstName = `First name must be <= ${maxName}`
    if (lastName.length > maxName) errors.lastName = `Last name must be <= ${maxName}`
    if (email && email.length > maxEmail) errors.email = `Email must be <= ${maxEmail}`
    if (phone && phone.length > maxPhone) errors.phone = `Phone must be <= ${maxPhone}`
    if (companyName && companyName.length > maxCompany) errors.companyName = `Company must be <= ${maxCompany}`

    // basic email pattern
    if (email && !/^\S+@\S+\.\S+$/.test(email)) errors.email = 'Email is invalid'

    setFieldErrors(errors)
    return Object.keys(errors).length === 0
  }

  async function onSubmit(e: React.FormEvent) {
    e.preventDefault()
    setError(null)
    if (!validate()) return
    setLoading(true)
    try {
      const dto = {
        firstName: firstName.trim(),
        lastName: lastName.trim(),
        email: email ? email.trim() : undefined,
        phone: phone ? phone.trim() : undefined,
        companyName: companyName ? companyName.trim() : undefined,
        isActive,
      }

      if (id) {
        await updateCustomer(id, { customerId: id, ...dto })
      } else {
        await createCustomer(dto)
      }

      setDirty(false)
      onSaved?.()
    } catch (err: any) {
      setError(err?.message ?? String(err))
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={onSubmit} style={{ display: 'grid', gap: 8, minWidth: 320 }}>
      {error && <div style={{ color: 'crimson' }}>{error}</div>}
      <div>
        <label>First name</label><br />
        <input value={firstName} onChange={e => { setFirstName(e.target.value); markDirty() }} />
        {fieldErrors.firstName && <div style={{ color: 'crimson' }}>{fieldErrors.firstName}</div>}
      </div>
      <div>
        <label>Last name</label><br />
        <input value={lastName} onChange={e => { setLastName(e.target.value); markDirty() }} />
        {fieldErrors.lastName && <div style={{ color: 'crimson' }}>{fieldErrors.lastName}</div>}
      </div>
      <div>
        <label>Email</label><br />
        <input value={email} onChange={e => { setEmail(e.target.value); markDirty() }} />
        {fieldErrors.email && <div style={{ color: 'crimson' }}>{fieldErrors.email}</div>}
      </div>
      <div>
        <label>Phone</label><br />
        <input value={phone} onChange={e => { setPhone(e.target.value); markDirty() }} />
        {fieldErrors.phone && <div style={{ color: 'crimson' }}>{fieldErrors.phone}</div>}
      </div>
      <div>
        <label>Company</label><br />
        <input value={companyName} onChange={e => { setCompanyName(e.target.value); markDirty() }} />
        {fieldErrors.companyName && <div style={{ color: 'crimson' }}>{fieldErrors.companyName}</div>}
      </div>
      <div>
        <label><input type="checkbox" checked={isActive} onChange={e => { setIsActive(e.target.checked); markDirty() }} /> Active</label>
      </div>
      <div style={{ display: 'flex', gap: 8 }}>
        <button type="submit" disabled={loading}>{loading ? 'Saving...' : 'Save'}</button>
        <button type="button" onClick={async () => { if (await (ref as any)?.current?.canClose?.() ?? true) { onSaved?.() } }} disabled={loading}>Cancel</button>
      </div>
    </form>
  )
})

export default CustomerForm

