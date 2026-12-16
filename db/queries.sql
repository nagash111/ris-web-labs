-- Лабораторная работа № 9
-- Запросы для выборки и анализа заявок.

-- 1. Заявки со статусом New, сортировка по дате создания.
SELECT number, title, status, created_at
FROM repairs
WHERE status = 'New'
ORDER BY created_at DESC;

-- 2. Список заявок с названиями участков (JOIN).
SELECT
    r.number,
    r.title,
    s.name AS site_name,
    r.status
FROM repairs AS r
JOIN sites AS s ON s.id = r.site_id
ORDER BY r.created_at DESC;

-- 3. Количество заявок по каждому статусу (GROUP BY).
SELECT
    status,
    COUNT(*) AS count
FROM repairs
GROUP BY status
ORDER BY status;

-- 4. Проверка ограничения CHECK.
-- Для проверки вручную раскомментировать запрос и выполнить отдельно.
-- Ожидается ошибка: нарушено ограничение repairs_status_check.
--
-- INSERT INTO repairs (
--     number, title, description, site_id, status, created_by_user_id
-- ) VALUES (
--     'REP-TEST', 'Тестовая заявка',
--     'Проверка недопустимого статуса.',
--     1, 'Done', 1
-- );
