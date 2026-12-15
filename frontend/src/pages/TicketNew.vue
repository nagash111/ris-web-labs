<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { createTicket } from '../api/tickets.js'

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

const isSubmitting = ref(false)
const serverError = ref('')

async function onCreate() {
  if (isSubmitting.value) return

  errors.value = {
    title: '',
    siteId: '',
    description: ''
  }

  serverError.value = ''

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

  if (hasErrors) return

  isSubmitting.value = true

  try {
    const createdTicket = await createTicket({
      title,
      siteId,
      description
    })

    console.log('Созданная заявка:', createdTicket)

    form.value = {
      title: '',
      siteId: 0,
      description: ''
    }

    router.push('/')
  } catch (error) {
    if (error.status === 400) {
      serverError.value = 'Проверьте поля'
    } else if (error.status === 500) {
      serverError.value = 'Сервер не смог обработать запрос'
    } else {
      serverError.value = 'Нет связи с сервером'
    }
  } finally {
    isSubmitting.value = false
  }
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

        <small v-if="serverError" class="error-message">
          {{ serverError }}
        </small>

        <div class="form-actions">
          <button
            type="button"
            class="secondary-button"
            :disabled="isSubmitting"
            @click="router.push('/')"
          >
            Отмена
          </button>

          <button
            type="submit"
            class="primary-button"
            :disabled="isSubmitting"
          >
            {{ isSubmitting ? 'Создаём…' : 'Создать заявку' }}
          </button>
        </div>
      </form>
    </div>
  </section>
</template>