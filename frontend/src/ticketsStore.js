import { ref } from 'vue'

export const items = ref([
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
])

let nextId = 3

export function addItem({ title, siteId, description }) {
  const newItem = {
    id: nextId,
    number: `TMP-${nextId}`,
    title,
    siteId,
    description,
    status: 'New'
  }

  items.value.push(newItem)
  nextId++

  return newItem
}