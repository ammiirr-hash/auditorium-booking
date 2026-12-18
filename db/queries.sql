
-- 1. Фильтрация и сортировка новых заявок
SELECT
    t.number,
    t.title,
    s.name AS status,
    t.created_at
FROM tickets t
JOIN statuses s ON s.id = t.status_id
WHERE s.code = 'New'
ORDER BY t.created_at DESC;

-- 2. JOIN: заявки, аудитории, статусы и создатели
SELECT
    t.number,
    t.title,
    si.name AS site_name,
    st.name AS status,
    u.full_name AS creator
FROM tickets t
JOIN sites si ON si.id = t.site_id
JOIN statuses st ON st.id = t.status_id
JOIN users u ON u.id = t.created_by_user_id
ORDER BY t.created_at DESC;

-- 3. GROUP BY: количество заявок по статусам
SELECT
    st.name AS status,
    COUNT(*) AS ticket_count
FROM tickets t
JOIN statuses st ON st.id = t.status_id
GROUP BY st.id, st.name
ORDER BY st.id;

-- 4. Пользователи и их роли
SELECT
    u.full_name,
    u.email,
    r.name AS role
FROM users u
JOIN roles r ON r.id = u.role_id
ORDER BY u.id;
-- 5. Проверка сквозного сценария ЛР12 по номеру заявки
SELECT
    t.id,
    t.number,
    t.title,
    st.code AS status,
    t.assignee_user_id
FROM tickets t
JOIN statuses st ON st.id = t.status_id
WHERE t.id = 8;