
<script setup>
import { ref } from 'vue'

const screen = ref('list')

const items = ref([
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

const newRepair = ref({
  title: '',
  siteId: '',
  description: ''
})

const login = ref('')
const password = ref('')

function createRepair() {
  items.value.push({
    id: items.value.length + 1,
    number: 'R-' + String(101 + items.value.length).padStart(3, '0'),
    title: newRepair.value.title,
    siteId: Number(newRepair.value.siteId),
    description: newRepair.value.description,
    status: 'New'
  })

  newRepair.value = {
    title: '',
    siteId: '',
    description: ''
  }

  screen.value = 'list'
}
</script>

<template>
  <div class="app">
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
        <button
          :class="{ active: screen === 'list' }"
          @click="screen = 'list'"
        >
          <span>▤</span> Список заявок
        </button>

        <button
          :class="{ active: screen === 'new' }"
          @click="screen = 'new'"
        >
          <span>＋</span> Создать заявку
        </button>

        <button
          :class="{ active: screen === 'login' }"
          @click="screen = 'login'"
        >
          <span>♙</span> Авторизация
        </button>
      </nav>

      <div class="sidebar-bottom">
        <div class="user-avatar">А</div>
        <div>
          <strong>Пользователь</strong>
          <span>Демонстрационный режим</span>
        </div>
      </div>
    </aside>

    <main class="main">
      <header class="topbar">
        <div>
          <span class="breadcrumb">Главная /</span>
          <strong>
            {{ screen === 'list' ? 'Заявки' :
               screen === 'new' ? 'Создание заявки' :
               'Авторизация' }}
          </strong>
        </div>
        <div class="topbar-label">Система учёта оборудования</div>
      </header>

      <section class="content">

        <!-- Экран списка заявок -->
        <section v-if="screen === 'list'">
          <div class="page-heading">
            <div>
              <h1>Заявки на ремонт</h1>
              <p>Управление заявками на обслуживание оборудования</p>
            </div>

            <button class="primary-button" @click="screen = 'new'">
              ＋ Создать заявку
            </button>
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

          <div class="table-card">
            <div class="table-heading">
              <h2>Список заявок</h2>
              <span>Демонстрационные данные</span>
            </div>

            <div class="table-wrapper">
              <table>
                <thead>
                  <tr>
                    <th>Номер</th>
                    <th>Тема заявки</th>
                    <th>Участок (siteId)</th>
                    <th>Статус</th>
                  </tr>
                </thead>

                <tbody>
                  <tr v-for="item in items" :key="item.id">
                    <td class="repair-number">{{ item.number }}</td>
                    <td>{{ item.title }}</td>
                    <td>{{ item.siteId }}</td>
                    <td>
                      <span
                        class="status"
                        :class="item.status === 'New' ? 'new' : 'progress'"
                      >
                        {{ item.status === 'New' ? 'Новая' : 'В работе' }}
                      </span>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </section>

        <section v-else-if="screen === 'new'">
          <div class="page-heading">
            <div>
              <h1>Создание заявки</h1>
              <p>Заполните информацию о неисправности оборудования</p>
            </div>
          </div>

          <div class="form-card">
            <h2>Информация о заявке</h2>
            <p class="form-description">
              Укажите основные сведения для регистрации заявки на ремонт.
            </p>

            <form @submit.prevent="createRepair">
              <div class="form-group">
                <label for="title">Тема заявки</label>
                <input
                  id="title"
                  name="title"
                  v-model="newRepair.title"
                  type="text"
                  minlength="5"
                  maxlength="80"
                  placeholder="Например, неисправность насоса"
                  required
                  autofocus
                />
                <small>От 5 до 80 символов</small>
              </div>

              <div class="form-group">
                <label for="siteId">Номер участка (siteId)</label>
                <input
                  id="siteId"
                  name="siteId"
                  v-model="newRepair.siteId"
                  type="number"
                  min="1"
                  step="1"
                  placeholder="Введите номер участка"
                  required
                />
              </div>

              <div class="form-group">
                <label for="description">Описание неисправности</label>
                <textarea
                  id="description"
                  name="description"
                  v-model="newRepair.description"
                  minlength="10"
                  maxlength="500"
                  rows="5"
                  placeholder="Подробно опишите проблему..."
                  required
                ></textarea>
                <small>От 10 до 500 символов</small>
              </div>

              <div class="form-actions">
                <button
                  type="button"
                  class="secondary-button"
                  @click="screen = 'list'"
                >
                  Отмена
                </button>

                <button type="submit" class="primary-button">
                  Создать заявку
                </button>
              </div>
            </form>
          </div>
        </section>

        <section v-else-if="screen === 'login'">
          <div class="login-container">
            <div class="login-card">
              <div class="login-icon">Р</div>
              <h1>Авторизация</h1>
              <p>Войдите в систему учёта заявок</p>

              <form @submit.prevent>
                <div class="form-group">
                  <label for="login">Логин</label>
                  <input
                    id="login"
                    name="login"
                    v-model="login"
                    type="text"
                    placeholder="Введите логин"
                    required
                    autofocus
                  />
                </div>

                <div class="form-group">
                  <label for="password">Пароль</label>
                  <input
                    id="password"
                    name="password"
                    v-model="password"
                    type="password"
                    placeholder="Введите пароль"
                    required
                  />
                </div>

                <button type="submit" class="primary-button login-button">
                  Войти в систему
                </button>
              </form>

              <span class="login-note">
                Демонстрационная форма. Авторизация пока не подключена.
              </span>
            </div>
          </div>
        </section>

      </section>
    </main>
  </div>
</template>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  font-family: Arial, sans-serif;
  background: #f4f6fa;
  color: #263247;
}

button,
input,
textarea {
  font: inherit;
}

button {
  cursor: pointer;
}

.app {
  min-height: 100vh;
  display: flex;
}

/* Боковая панель */

.sidebar {
  width: 250px;
  min-height: 100vh;
  background: #17243b;
  color: white;
  padding: 28px 18px;
  display: flex;
  flex-direction: column;
  flex-shrink: 0;
}

.logo {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 5px 35px;
}

.logo-icon,
.login-icon {
  width: 43px;
  height: 43px;
  border-radius: 12px;
  background: #3977d5;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 23px;
  font-weight: bold;
  color: white;
}

.logo h2 {
  font-size: 17px;
  margin: 0 0 5px;
}

.logo span {
  font-size: 12px;
  color: #aab7ca;
}

.menu-title {
  font-size: 10px;
  color: #8493aa;
  letter-spacing: 1px;
  padding: 0 10px;
  margin-bottom: 14px;
}

.navigation {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.navigation button {
  border: none;
  background: transparent;
  color: #c3ccda;
  padding: 13px;
  border-radius: 8px;
  text-align: left;
  font-size: 14px;
}

.navigation button span {
  margin-right: 10px;
  font-size: 17px;
}

.navigation button:hover,
.navigation button.active {
  background: #2b4265;
  color: white;
}

.sidebar-bottom {
  margin-top: auto;
  border-top: 1px solid #34435a;
  padding-top: 20px;
  display: flex;
  align-items: center;
  gap: 11px;
}

.user-avatar {
  width: 37px;
  height: 37px;
  border-radius: 50%;
  background: #3977d5;
  display: flex;
  align-items: center;
  justify-content: center;
}

.sidebar-bottom strong,
.sidebar-bottom span {
  display: block;
  font-size: 12px;
}

.sidebar-bottom span {
  color: #aab7ca;
  margin-top: 4px;
  font-size: 10px;
}

/* Основная область */

.main {
  flex: 1;
  min-width: 0;
}

.topbar {
  height: 70px;
  background: white;
  border-bottom: 1px solid #e8ebf0;
  padding: 0 35px;
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.breadcrumb {
  color: #8994a5;
  margin-right: 8px;
  font-size: 13px;
}

.topbar strong {
  font-size: 14px;
}

.topbar-label {
  color: #8a95a5;
  font-size: 12px;
}

.content {
  padding: 38px;
  max-width: 1250px;
  margin: auto;
}

.page-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  margin-bottom: 28px;
}

.page-heading h1 {
  font-size: 27px;
  margin: 0 0 9px;
}

.page-heading p {
  color: #8994a5;
  font-size: 14px;
  margin: 0;
}

/* Кнопки */

.primary-button {
  background: #3977d5;
  color: white;
  border: none;
  padding: 12px 20px;
  border-radius: 7px;
  font-size: 13px;
  font-weight: bold;
}

.primary-button:hover {
  background: #2864bb;
}

.secondary-button {
  background: white;
  color: #526176;
  border: 1px solid #dce2ea;
  padding: 12px 20px;
  border-radius: 7px;
  font-size: 13px;
}


.stat-card {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
  margin-bottom: 28px;
}

.stat-card > div {
  background: white;
  border: 1px solid #e9edf2;
  border-radius: 10px;
  padding: 22px;
}

.stat-card span,
.stat-card strong {
  display: block;
}

.stat-card span {
  font-size: 13px;
  color: #8994a5;
  margin-bottom: 12px;
}

.stat-card strong {
  font-size: 27px;
}

/* Таблица */

.table-card,
.form-card {
  background: white;
  border: 1px solid #e9edf2;
  border-radius: 10px;
  padding: 25px;
}

.table-heading {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.table-heading h2,
.form-card h2 {
  font-size: 17px;
  margin: 0;
}

.table-heading span {
  color: #8994a5;
  font-size: 12px;
}

.table-wrapper {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
  font-size: 13px;
}

th {
  color: #8994a5;
  font-weight: normal;
  background: #f8f9fb;
}

th,
td {
  padding: 16px 13px;
  border-bottom: 1px solid #edf0f4;
}

.repair-number {
  color: #3977d5;
  font-weight: bold;
}

.status {
  display: inline-block;
  padding: 6px 10px;
  border-radius: 20px;
  font-size: 11px;
}

.status.new {
  color: #2773c9;
  background: #e8f2ff;
}

.status.progress {
  color: #a46a13;
  background: #fff3d9;
}

/* Форма создания */

.form-card {
  max-width: 750px;
}

.form-description {
  color: #8994a5;
  font-size: 13px;
  margin: 9px 0 28px;
}

.form-group {
  display: flex;
  flex-direction: column;
  margin-bottom: 22px;
  gap: 9px;
}

.form-group label {
  font-size: 13px;
  font-weight: bold;
}

.form-group input,
.form-group textarea {
  width: 100%;
  border: 1px solid #dce2ea;
  border-radius: 7px;
  padding: 12px;
  outline: none;
  font-size: 13px;
  color: #263247;
  background: white;
}

.form-group input:focus,
.form-group textarea:focus {
  border-color: #3977d5;
}

.form-group small {
  color: #8994a5;
  font-size: 11px;
}

.form-group textarea {
  resize: vertical;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 28px;
}

/* Авторизация */

.login-container {
  min-height: 550px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.login-card {
  background: white;
  width: 100%;
  max-width: 420px;
  border: 1px solid #e9edf2;
  border-radius: 12px;
  padding: 35px;
}

.login-icon {
  margin: 0 auto 20px;
}

.login-card h1 {
  text-align: center;
  font-size: 23px;
  margin-bottom: 9px;
}

.login-card > p {
  text-align: center;
  color: #8994a5;
  font-size: 13px;
  margin-bottom: 30px;
}

.login-button {
  width: 100%;
  margin-top: 8px;
}

.login-note {
  display: block;
  text-align: center;
  color: #8994a5;
  font-size: 11px;
  margin-top: 20px;
}

/* Адаптация под небольшие экраны */

@media (max-width: 750px) {
  .sidebar {
    width: 75px;
    padding: 20px 10px;
  }

  .logo {
    justify-content: center;
    padding: 0 0 30px;
  }

  .logo > div:last-child,
  .menu-title,
  .navigation button:not(.active) span,
  .sidebar-bottom > div:last-child {
    display: none;
  }

  .navigation button {
    font-size: 0;
    text-align: center;
  }

  .navigation button span {
    font-size: 20px;
    margin: 0;
  }

  .sidebar-bottom {
    justify-content: center;
  }

  .topbar {
    padding: 0 15px;
  }

  .topbar-label {
    display: none;
  }

  .content {
    padding: 20px 14px;
  }

  .stat-card {
    grid-template-columns: 1fr;
    gap: 10px;
  }

  .page-heading {
    align-items: flex-start;
    flex-direction: column;
  }
}
</style>
