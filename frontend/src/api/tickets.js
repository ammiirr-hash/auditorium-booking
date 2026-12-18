
import {
  mockGetTickets,
  mockCreateTicket
} from './mockTickets.js'

// true — учебный mock, false — настоящий fetch
const USE_MOCK = false

const baseUrl = import.meta.env.VITE_API_BASE_URL

function getAuthHeaders() {
  const token = localStorage.getItem('token')

  return token
    ? { Authorization: `Bearer ${token}` }
    : {}
}

export async function getTickets() {
  if (USE_MOCK) {
    const result = await mockGetTickets()

    if (!result.ok) {
      throw new Error(result.data?.message || `HTTP ${result.status}`)
    }

    return result.data
  }

  const response = await fetch(`${baseUrl}/api/tickets`, {
    headers: getAuthHeaders()
  })

  if (!response.ok) {
    throw new Error(`HTTP ${response.status}`)
  }

  return await response.json()
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const result = await mockCreateTicket(body)

    if (!result.ok) {
      const error = new Error(
        result.data?.message || `HTTP ${result.status}`
      )
      error.status = result.status
      throw error
    }

    return result.data
  }

  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...getAuthHeaders()
    },
    body: JSON.stringify(body)
  })

  if (!response.ok) {
    const error = new Error(`HTTP ${response.status}`)
    error.status = response.status
    throw error
  }

  return await response.json()
}
