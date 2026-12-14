<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import AppHeader from './components/AppHeader.vue'

const route = useRoute()

const pageTitle = computed(() => {
  if (route.path === '/') return 'Заявки'
  if (route.path === '/new') return 'Создание заявки'
  if (route.path === '/login') return 'Авторизация'

  return 'Страница не найдена'
})
</script>

<template>
  <div class="app">
    <AppHeader />

    <main class="main">
      <header class="topbar">
        <div>
          <span class="breadcrumb">Главная /</span>
          <strong>{{ pageTitle }}</strong>
        </div>

        <div class="topbar-label">Система учёта оборудования</div>
      </header>

      <section class="content">
        <router-view />
      </section>
    </main>
  </div>
</template>
