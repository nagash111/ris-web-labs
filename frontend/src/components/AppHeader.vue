<script setup>
import { useRoute } from 'vue-router'

const route = useRoute()
</script>

<template>
  <aside class="sidebar">
    <div class="logo">
      <div class="logo-icon">Р</div>
      <div>
        <h2>RepairSystem</h2>
        <span>Система заявок</span>
      </div>
    </div>

    <div class="menu-title">ГЛАВНОЕ МЕНЮ</div>

    <nav class="navigation">
      <router-link
        to="/"
        :class="{ active: route.path === '/' }"
      >
        <span>▤</span> Список заявок
      </router-link>

      <router-link
        to="/new"
        :class="{ active: route.path === '/new' }"
      >
        <span>＋</span> Создать заявку
      </router-link>

      <router-link
        to="/login"
        :class="{ active: route.path === '/login' }"
      >
        <span>♙</span> Авторизация
      </router-link>
    </nav>

    <div class="sidebar-bottom">
      <div class="user-avatar">А</div>
      <div>
        <strong>Пользователь</strong>
        <span>Демонстрационный режим</span>
      </div>
    </div>
  </aside>
</template>
