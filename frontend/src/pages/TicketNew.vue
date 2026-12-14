
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore.js'

const router = useRouter()

const form = ref({
  title: '',
  siteId: 0,
  description: ''
})

const errors = ref({
  title: '',
  siteId: '',
  description: ''
})

function onCreate() {
  errors.value = {
    title: '',
    siteId: '',
    description: ''
  }

  const title = form.value.title.trim()
  const description = form.value.description.trim()
  const siteId = form.value.siteId

  let hasErrors = false

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема: от 5 до 80 символов'
    hasErrors = true
  }

  if (!Number.isInteger(siteId) || siteId <= 0) {
    errors.value.siteId = 'Номер участка должен быть целым числом больше нуля'
    hasErrors = true
  }

  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание: от 10 до 500 символов'
    hasErrors = true
  }

  if (hasErrors) {
    return
  }

  addItem({
    title,
    siteId,
    description
  })

  form.value = {
    title: '',
    siteId: 0,
    description: ''
  }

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
      <form @submit.prevent="onCreate">
        <div class="form-group">
          <label for="title">Название неисправности</label>
          <input
            id="title"
            v-model="form.title"
            type="text"
            placeholder="Например, не запускается насос"
            autofocus
          >
          <small v-if="errors.title" class="error-message">
            {{ errors.title }}
          </small>
        </div>

        <div class="form-group">
          <label for="siteId">Номер участка</label>
          <input
            id="siteId"
            v-model.number="form.siteId"
            type="number"
            placeholder="Введите номер участка"
          >
          <small v-if="errors.siteId" class="error-message">
            {{ errors.siteId }}
          </small>
        </div>

        <div class="form-group">
          <label for="description">Описание проблемы</label>
          <textarea
            id="description"
            v-model="form.description"
            placeholder="Подробно опишите неисправность..."
          ></textarea>
          <small v-if="errors.description" class="error-message">
            {{ errors.description }}
          </small>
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
