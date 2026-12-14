<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { items } from '../ticketsStore.js'

const router = useRouter()

const newRepair = ref({
  title: '',
  siteId: '',
  description: ''
})

function createRepair() {
  items.value.push({
    id: items.value.length + 1,
    number: 'R-' + String(101 + items.value.length).padStart(3, '0'),
    title: newRepair.value.title,
    siteId: Number(newRepair.value.siteId),
    description: newRepair.value.description,
    status: 'New'
  })

  router.push('/')
}
</script>

<template>
  <section>
    <div class="page-heading">
      <div>
        <h1>Создание заявки</h1>
        <p>Заполните информацию о неисправности оборудования</p>
      </div>
    </div>

    <div class="form-card">
      <form @submit.prevent="createRepair">
        <div class="form-group">
          <label for="title">Название неисправности</label>
          <input
            id="title"
            v-model="newRepair.title"
            type="text"
            placeholder="Например, не запускается насос"
            minlength="5"
            maxlength="80"
            required
          >
        </div>

        <div class="form-group">
          <label for="siteId">Номер участка</label>
          <input
            id="siteId"
            v-model="newRepair.siteId"
            type="number"
            min="1"
            placeholder="Введите номер участка"
            required
          >
        </div>

        <div class="form-group">
          <label for="description">Описание проблемы</label>
          <textarea
            id="description"
            v-model="newRepair.description"
            placeholder="Подробно опишите неисправность..."
            minlength="10"
            maxlength="500"
            required
          ></textarea>
        </div>

        <div class="form-actions">
          <button type="button" class="secondary-button" @click="router.push('/')">
            Отмена
          </button>

          <button type="submit" class="primary-button">
            Создать заявку
          </button>
        </div>
      </form>
    </div>
  </section>
</template>
