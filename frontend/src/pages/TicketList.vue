<script setup>
import { items } from '../ticketsStore.js'
import TicketTable from '../components/TicketTable.vue'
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
  </section>
</template>
