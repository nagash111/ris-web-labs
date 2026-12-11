# Матрица требований (ЛР2)

Три обязательных критерия приёмки из `docs/lab-01-requirements.md` связаны с моделью и API.

| Требование ЛР1 | Поле или сущность | Запрос | Критерий |
| :--- | :--- | :--- | :---: |
| Создать заявку (ФТ-1): диспетчер, `title` 5–80, `siteId` > 0, `description` 10–500, итог `New` + `number` | `Repair`: `title`, `siteId`, `description`; сервер ставит `id`, `number`, `status = New` | `POST /api/repairs` → `201` | 1 |
| Назначить исполнителя (ФТ-3): инженер, отдельное действие, статус остаётся `New` | `Repair.assigneeUserId` → `User.id` | `PATCH /api/repairs/{id}/assignee` → `200` | 2 |
| Назначенный инженер переводит `New → InProgress` (ФТ-4), чужой логин не может (ФТ-8) | `Repair.status`, сравнение `assigneeUserId` с текущим пользователем | `PATCH /api/repairs/{id}/status` → `200` или `409` | 3 |

## Остальные требования ЛР1

| Требование ЛР1 | Поле или сущность | Запрос |
| :--- | :--- | :--- |
| ФТ-2: список с фильтром по статусу и участку | `Repair.status`, `Repair.siteId`, `Site.name` | `GET /api/repairs` |
| ФТ-5: `InProgress → Closed` | `Repair.status` | `PATCH /api/repairs/{id}/status` |
| ФТ-6: диспетчер отменяет до работы (`Cancelled`) | `Repair.status` | `PATCH /api/repairs/{id}/status` |
| ФТ-7: инженер не создаёт заявки | `User.role` | `POST /api/repairs` (проверка роли, ЛР11) |
| НФТ-1: данные сохраняются после рестарта | таблицы PostgreSQL | все запросы (ЛР9–10) |
