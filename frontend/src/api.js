export async function getPatients() {
  const res = await fetch(`/api/patients`)
  if (!res.ok) throw new Error('failed to fetch patients')
  return await res.json()
}

export async function getOrders(patientId) {
  const res = await fetch(`/api/patients/${patientId}/orders`)
  if (!res.ok) throw new Error('failed to fetch orders')
  return await res.json()
}

export async function createOrder(patientId, message) {
  const res = await fetch(`/api/orders`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ patientId, message })
  })
  if (!res.ok) throw new Error('failed to create order')
  return await res.json()
}

export async function updateOrder(id, message) {
  const res = await fetch(`/api/orders/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message })
  })
  if (!res.ok) throw new Error('failed to update order')
}
