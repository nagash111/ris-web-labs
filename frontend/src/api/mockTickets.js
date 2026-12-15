const delay = (ms) => new Promise(resolve => setTimeout(resolve, ms))

let tickets = [
  {
    id: 1,
    number: 'R-101',
    title: 'Не запускается насос',
    siteId: 2,
    status: 'New'
  },
  {
    id: 2,
    number: 'R-102',
    title: 'Проверить состояние вентиля',
    siteId: 1,
    status: 'InProgress'
  }
]

let nextId = 3

export const mockSettings = {
  force500: false
}

export async function getMockTickets() {
  await delay(500)

  return {
    ok: true,
    status: 200,
    data: [...tickets]
  }
}

export async function createMockTicket(body) {
  await delay(500)

  if (!body.title || body.title.trim().length < 5) {
    return {
      ok: false,
      status: 400,
      data: {
        message: 'Проверьте поля'
      }
    }
  }

  if (mockSettings.force500) {
    return {
      ok: false,
      status: 500,
      data: {
        message: 'Сервер не смог обработать запрос'
      }
    }
  }

  const newTicket = {
    id: nextId,
    number: `R-${100 + nextId}`,
    title: body.title.trim(),
    siteId: body.siteId,
    description: body.description,
    status: 'New'
  }

  tickets.push(newTicket)
  nextId++

  return {
    ok: true,
    status: 201,
    data: newTicket
  }
}
