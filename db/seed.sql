-- Лабораторная работа № 9
-- Заполнение базы начальными учебными данными.

INSERT INTO sites (id, name, address) VALUES
    (1, 'Механический участок', 'Корпус 1'),
    (2, 'Электрический участок', 'Корпус 2');

INSERT INTO users (id, full_name, email) VALUES
    (1, 'Иванов Иван Иванович', 'ivanov@example.com'),
    (2, 'Петров Петр Петрович', 'petrov@example.com'),
    (3, 'Сидоров Алексей Сергеевич', 'sidorov@example.com');

INSERT INTO repairs (
    number, title, description, site_id, status,
    created_at, created_by_user_id, assignee_user_id
) VALUES
    (
        'REP-001', 'Ремонт станка',
        'Необходимо проверить работу станка.',
        1, 'New', CURRENT_TIMESTAMP - INTERVAL '4 days', 1, NULL
    ),
    (
        'REP-002', 'Замена кабеля',
        'Требуется заменить поврежденный кабель.',
        2, 'InProgress', CURRENT_TIMESTAMP - INTERVAL '3 days', 2, 1
    ),
    (
        'REP-003', 'Проверка двигателя',
        'Необходимо провести диагностику двигателя.',
        1, 'Closed', CURRENT_TIMESTAMP - INTERVAL '2 days', 1, 2
    ),
    (
        'REP-004', 'Настройка оборудования',
        'Требуется выполнить настройку оборудования.',
        2, 'Cancelled', CURRENT_TIMESTAMP - INTERVAL '1 day', 3, 2
    );

-- Синхронизация последовательностей после явного указания ID.
SELECT setval(pg_get_serial_sequence('sites', 'id'),
              (SELECT MAX(id) FROM sites));
SELECT setval(pg_get_serial_sequence('users', 'id'),
              (SELECT MAX(id) FROM users));
