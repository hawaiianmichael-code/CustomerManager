import { useEffect, useState } from 'react'
import { searchCustomers } from '../services/customerService'
import type { CustomerDto, SearchParams } from '../services/customerService'

type Props = {
  onEdit?: (id: number) => void
  refreshKey?: number
}

export default function CustomerSearch({ onEdit, refreshKey }: Props = {}) {
  const [firstName, setFirstName] = useState('')
  const [lastName, setLastName] = useState('')
  const [email, setEmail] = useState('')
  const [phone, setPhone] = useState('')
  const [companyName, setCompanyName] = useState('')
  const [isActive, setIsActive] = useState<string>('')

  const [results, setResults] = useState<CustomerDto[]>([])
  const [totalCount, setTotalCount] = useState(0)
  const [pageNumber, setPageNumber] = useState(1)
  const [pageSize, setPageSize] = useState(10)
  const [sortColumn, setSortColumn] = useState<string | null>(null)
  const [sortDirection, setSortDirection] = useState<'ASC' | 'DESC'>('ASC')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    doSearch()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [pageNumber, pageSize, refreshKey])

  async function doSearch(overrides?: Partial<SearchParams>) {
    setLoading(true)
    setError(null)
    try {
      const params: SearchParams = {
        firstName: firstName || undefined,
        lastName: lastName || undefined,
        email: email || undefined,
        phone: phone || undefined,
        companyName: companyName || undefined,
        isActive: isActive === '' ? undefined : isActive === 'true',
        pageNumber,
        pageSize,
        sortColumn: sortColumn ?? undefined,
        sortDirection: sortDirection ?? undefined,
        ...overrides,
      }

      const resp = await searchCustomers(params)
      setResults(resp.data)
      setTotalCount(resp.totalCount)
    } catch (err: any) {
      setError(err?.message ?? 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  function onSearchClick(e: React.FormEvent) {
    e.preventDefault()
    setPageNumber(1)
    doSearch()
  }

  // map UI column to backend column names where needed
  const colMap: Record<string, string> = {
    Name: 'LastName',
    Email: 'Email',
    Phone: 'Phone',
    Company: 'CompanyName',
    Active: 'IsActive',
    Created: 'CreatedAt',
  }

  function onHeaderClick(column: string) {
    const mapped = colMap[column] ?? column

    if (sortColumn === mapped) {
      // toggle direction
      setSortDirection(d => (d === 'ASC' ? 'DESC' : 'ASC'))
    } else {
      setSortColumn(mapped)
      setSortDirection('ASC')
    }

    setPageNumber(1)
    // perform search with new sorting and reset page
    const newDirection = sortColumn === mapped ? (sortDirection === 'ASC' ? 'DESC' : 'ASC') : 'ASC'
    doSearch({ pageNumber: 1, sortColumn: mapped, sortDirection: newDirection })
  }

  function headerStyleFor(columnLabel: string) {
    const mapped = colMap[columnLabel] ?? columnLabel
    const base: React.CSSProperties = { textAlign: 'left', cursor: 'pointer', padding: '6px 4px' }
    if (sortColumn === mapped) {
      return { ...base, background: '#eef2ff', fontWeight: 600 }
    }
    return base
  }

  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize))

  return (
    <div>
      <form onSubmit={onSearchClick} style={{ display: 'grid', gap: 8, marginBottom: 12 }}>
        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
          <input placeholder="First name" value={firstName} onChange={e => setFirstName(e.target.value)} />
          <input placeholder="Last name" value={lastName} onChange={e => setLastName(e.target.value)} />
          <input placeholder="Email" value={email} onChange={e => setEmail(e.target.value)} />
          <input placeholder="Phone" value={phone} onChange={e => setPhone(e.target.value)} />
          <input placeholder="Company" value={companyName} onChange={e => setCompanyName(e.target.value)} />
          <select value={isActive} onChange={e => setIsActive(e.target.value)}>
            <option value="">Any</option>
            <option value="true">Active</option>
            <option value="false">Inactive</option>
          </select>
          <button type="submit">Search</button>
        </div>
      </form>

      {loading && <div>Loading...</div>}
      {error && <div style={{ color: 'crimson' }}>{error}</div>}

      <div style={{ marginTop: 12 }}>
        <div>Results: {totalCount} — Page {pageNumber} of {totalPages}</div>
        <table style={{ width: '100%', borderCollapse: 'collapse', marginTop: 8 }}>
          <thead>
            <tr>
              <th style={headerStyleFor('Name')} onClick={() => onHeaderClick('Name')}>
                Name {sortColumn === 'LastName' ? (sortDirection === 'ASC' ? '↑' : '↓') : ''}
              </th>
              <th style={headerStyleFor('Email')} onClick={() => onHeaderClick('Email')}>
                Email {sortColumn === 'Email' ? (sortDirection === 'ASC' ? '↑' : '↓') : ''}
              </th>
              <th style={headerStyleFor('Phone')} onClick={() => onHeaderClick('Phone')}>
                Phone {sortColumn === 'Phone' ? (sortDirection === 'ASC' ? '↑' : '↓') : ''}
              </th>
              <th style={headerStyleFor('Company')} onClick={() => onHeaderClick('Company')}>
                Company {sortColumn === 'CompanyName' ? (sortDirection === 'ASC' ? '↑' : '↓') : ''}
              </th>
              <th style={headerStyleFor('Active')} onClick={() => onHeaderClick('Active')}>
                Active {sortColumn === 'IsActive' ? (sortDirection === 'ASC' ? '↑' : '↓') : ''}
              </th>
              <th style={headerStyleFor('Created')} onClick={() => onHeaderClick('Created')}>
                Created {sortColumn === 'CreatedAt' ? (sortDirection === 'ASC' ? '↑' : '↓') : ''}
              </th>
              <th style={{ textAlign: 'left' }}>Actions</th>
            </tr>
          </thead>
          <tbody>
            {results.map(r => (
              <tr key={r.customerId}>
                <td>{r.firstName} {r.lastName}</td>
                <td>{r.email}</td>
                <td>{r.phone ?? ''}</td>
                <td>{r.companyName ?? ''}</td>
                <td>{r.isActive ? 'Yes' : 'No'}</td>
                <td>{new Date(r.createdAt).toLocaleDateString()}</td>
                <td>
                  <button onClick={() => onEdit && onEdit(r.customerId)}>Edit</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>

        <div style={{ display: 'flex', gap: 8, marginTop: 8, alignItems: 'center' }}>
          <button onClick={() => setPageNumber(p => Math.max(1, p - 1))} disabled={pageNumber <= 1}>Prev</button>
          <button onClick={() => setPageNumber(p => Math.min(totalPages, p + 1))} disabled={pageNumber >= totalPages}>Next</button>
          <label style={{ marginLeft: 8 }}>Page Size:
            <select value={pageSize} onChange={e => { setPageSize(Number(e.target.value)); setPageNumber(1); }}>
              <option value={5}>5</option>
              <option value={10}>10</option>
              <option value={25}>25</option>
              <option value={50}>50</option>
            </select>
          </label>
        </div>
      </div>
    </div>
  )
}
