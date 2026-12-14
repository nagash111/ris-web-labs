<script setup>
import { ref } from 'vue'

const login = ref('')
const password = ref('')
</script>

<template>
  <section class="login-page">
    <div class="login-card">
      <div class="login-icon">Р</div>

      <h1>Авторизация</h1>
      <p>Войдите в систему учёта оборудования</p>

      <form @submit.prevent>
        <div class="form-group">
          <label for="login">Логин</label>
          <input
            id="login"
            v-model="login"
            type="text"
            placeholder="Введите логин"
            required
          >
        </div>

        <div class="form-group">
          <label for="password">Пароль</label>
          <input
            id="password"
            v-model="password"
            type="password"
            placeholder="Введите пароль"
            required
          >
        </div>

        <button type="submit" class="primary-button">
          Войти
        </button>
      </form>

      <div class="login-note">
        Демонстрационный режим. Проверка учётных данных пока не реализована.
      </div>
    </div>
  </section>
</template>
