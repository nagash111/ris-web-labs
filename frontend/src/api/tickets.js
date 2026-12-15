import {
  getMockTickets,
  createMockTicket
} from './mockTickets.js'

const USE_MOCK = true
const baseUrl = import.meta.env.VITE_API_BASE_URL

async function handleResponse(response) {
  if (!response.ok) {
    const error = new Error(
      response.status === 400
        ? 'Проверьте поля'
        : response.status === 500
          ? 'Сервер не смог обработать запрос'
          : 'Произошла ошибка при выполнении запроса'
    )

    error.status = response.status
    throw error
  }

  return response.data ?? await response.json()
}

export async function getTickets() {
  let response

  if (USE_MOCK) {
    response = await getMockTickets()
  } else {
    response = await fetch(`${baseUrl}/api/tickets`)
  }

  return handleResponse(response)
}

export async function createTicket(body) {
  let response

  if (USE_MOCK) {
    response = await createMockTicket(body)
  } else {
    response = await fetch(`${baseUrl}/api/tickets`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(body)
    })
  }

  return handleResponse(response)
}
