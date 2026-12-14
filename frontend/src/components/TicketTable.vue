<script setup>
defineProps({
  items: {
    type: Array,
    required: true
  }
})
</script>

<template>
  <div class="table-card">
    <div class="table-heading">
      <h2>Список заявок</h2>
      <span>Демонстрационные данные</span>
    </div>

    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Описание</th>
          <th>Участок</th>
          <th>Статус</th>
        </tr>
      </thead>

      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <td>Участок {{ item.siteId }}</td>
          <td>
            <span
              class="status"
              :class="item.status === 'New' ? 'status-new' : 'status-progress'"
            >
              {{ item.status === 'New' ? 'Новая' : 'В работе' }}
            </span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
