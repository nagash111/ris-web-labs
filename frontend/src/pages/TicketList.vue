<script setup>
import { ref, onMounted } from 'vue'
import { getTickets } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'

const items = ref([])
const screen = ref('loading')
const errorMessage = ref('')

async function loadTickets() {
  screen.value = 'loading'
  errorMessage.value = ''

  try {
    items.value = await getTickets()

    if (items.value.length === 0) {
      screen.value = 'empty'
    } else {
      screen.value = 'data'
    }
  } catch (error) {
    screen.value = 'error'

    if (error.status === 400) {
      errorMessage.value = 'Проверьте поля'
    } else if (error.status === 500) {
      errorMessage.value = 'Сервер не смог обработать запрос'
    } else {
      errorMessage.value = 'Нет связи с сервером'
    }
  }
}

onMounted(loadTickets)
</script>

<template>
  <section>
    <div class="page-heading">
      <div>
        <h1>Заявки на ремонт</h1>
        <p>Управление заявками на обслуживание оборудования</p>
      </div>

      <router-link to="/new" class="primary-button">
        ＋ Создать заявку
      </router-link>
    </div>

    <div v-if="screen === 'loading'" class="table-card">
      <p>Загрузка…</p>
    </div>

    <div v-else-if="screen === 'empty'" class="table-card">
      <p>Записей пока нет</p>
    </div>

    <div v-else-if="screen === 'error'" class="table-card">
      <p class="error-message">{{ errorMessage }}</p>

      <button class="primary-button" @click="loadTickets">
        Повторить
      </button>
    </div>

    <template v-else-if="screen === 'data'">
      <div class="stat-card">
        <div>
          <span>Всего заявок</span>
          <strong>{{ items.length }}</strong>
        </div>

        <div>
          <span>Новые</span>
          <strong>{{ items.filter(item => item.status === 'New').length }}</strong>
        </div>

        <div>
          <span>В работе</span>
          <strong>{{ items.filter(item => item.status === 'InProgress').length }}</strong>
        </div>
      </div>

      <TicketTable :items="items" />
    </template>
  </section>
</template>