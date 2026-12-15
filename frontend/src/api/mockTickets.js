
let mockItems = [
  {
    id: 1,
    number: 'B-001',
    title: 'Защита курсовой работы',
    auditoriumId: 2,
    status: 'New'
  },
  {
    id: 2,
    number: 'B-002',
    title: 'Лекция для первого курса',
    auditoriumId: 1,
    status: 'InProgress'
  }
]

let nextId = 3

function delay() {
  return new Promise(resolve => setTimeout(resolve, 500))
}

export async function mockGetTickets() {
  await delay()

  return {
    ok: true,
    status: 200,
    data: [...mockItems]
  }
}

export async function mockCreateTicket(body) {
  await delay()

  if (body.force500) {
    return {
      ok: false,
      status: 500,
      data: { message: 'Серверная ошибка' }
    }
  }

  if (!body.title || body.title.trim().length < 5 ||
      body.title.trim().length > 80) {
    return {
      ok: false,
      status: 400,
      data: { message: 'Проверьте поля' }
    }
  }

  const item = {
    id: nextId,
    number: `B-${String(nextId).padStart(3, '0')}`,
    title: body.title.trim(),
    auditoriumId: body.auditoriumId,
    description: body.description,
    status: 'New'
  }

  nextId++
  mockItems.push(item)

  return {
    ok: true,
    status: 201,
    data: item
  }
}
