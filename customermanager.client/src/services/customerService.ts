export interface CustomerDto {
  customerId: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string | null;
  companyName?: string | null;
  isActive: boolean;
  createdAt: string;
  modifiedAt?: string | null;
}

export async function getCustomer(id: number): Promise<CustomerDto> {
  const res = await fetch(`/api/customer/${id}`);
  if (!res.ok) {
    const txt = await res.text();
    throw new Error(`Get customer failed: ${res.status} ${txt}`);
  }
  return await res.json();
}

export type CustomerCreate = {
  firstName: string;
  lastName: string;
  email?: string | null;
  phone?: string | null;
  companyName?: string | null;
  isActive?: boolean;
};

export type CustomerUpdate = {
  customerId: number;
  firstName?: string | null;
  lastName?: string | null;
  email?: string | null;
  phone?: string | null;
  companyName?: string | null;
  isActive?: boolean | null;
};

export async function createCustomer(dto: CustomerCreate): Promise<number> {
  const res = await fetch('/api/customer', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dto),
  });
  if (!res.ok) {
    const txt = await res.text();
    throw new Error(`Create failed: ${res.status} ${txt}`);
  }
  const json = await res.json();
  return json.customerId ?? json.CustomerId ?? json?.CustomerId ?? json?.customerId;
}

export async function updateCustomer(id: number, dto: CustomerUpdate): Promise<void> {
  const res = await fetch(`/api/customer/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(dto),
  });
  if (!res.ok) {
    const txt = await res.text();
    throw new Error(`Update failed: ${res.status} ${txt}`);
  }
}

export interface SearchResponse {
  data: CustomerDto[];
  totalCount: number;
}

export type SearchParams = Partial<{
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  companyName: string;
  isActive: boolean | null;
  pageNumber: number;
  pageSize: number;
  sortColumn: string;
  sortDirection: string;
}>;

export async function searchCustomers(params: SearchParams): Promise<SearchResponse> {
  const qs = new URLSearchParams();
  if (params.firstName) qs.append('firstName', params.firstName);
  if (params.lastName) qs.append('lastName', params.lastName);
  if (params.email) qs.append('email', params.email);
  if (params.phone) qs.append('phone', params.phone);
  if (params.companyName) qs.append('companyName', params.companyName);
  if (params.isActive !== undefined && params.isActive !== null) qs.append('isActive', String(params.isActive));
  qs.append('pageNumber', String(params.pageNumber ?? 1));
  qs.append('pageSize', String(params.pageSize ?? 25));
  if (params.sortColumn) qs.append('sortColumn', params.sortColumn);
  if (params.sortDirection) qs.append('sortDirection', params.sortDirection);

  const res = await fetch(`/api/customer/search?${qs.toString()}`);
  if (!res.ok) {
    const txt = await res.text();
    throw new Error(`Search request failed: ${res.status} ${txt}`);
  }

  const json = await res.json();
  return {
    data: json.data ?? [],
    totalCount: json.totalCount ?? 0,
  };
}
