
-- Роли пользователей
INSERT INTO roles (id, code, name) VALUES
(1, 'Admin', 'Администратор'),
(2, 'Teacher', 'Преподаватель'),
(3, 'Operator', 'Оператор');

-- Статусы заявок
INSERT INTO statuses (id, code, name) VALUES
(1, 'New', 'Новая'),
(2, 'InProgress', 'В работе'),
(3, 'Closed', 'Закрыта'),
(4, 'Cancelled', 'Отменена');

-- Учебные аудитории
INSERT INTO sites (name, description) VALUES
('Аудитория 205', 'Учебная аудитория на втором этаже'),
('Аудитория 310', 'Компьютерный класс');

-- Учебные пользователи
INSERT INTO users (full_name, email, role_id) VALUES
('Иванов Иван', 'ivanov@example.com', 2),
('Петров Пётр', 'petrov@example.com', 3);

-- Учебные заявки
INSERT INTO tickets
(number, title, description, site_id, status_id, created_by_user_id, assignee_user_id)
VALUES
(1001, 'Бронирование аудитории 205',
 'Заявка на проведение учебного занятия', 1, 1, 1, NULL),

(1002, 'Бронирование аудитории 310',
 'Заявка на проведение лабораторной работы', 2, 2, 1, 2),

(1003, 'Заявка на аудиторию 205',
 'Необходимо помещение для консультации', 1, 3, 2, 1),

(1004, 'Отмена бронирования 310',
 'Отмена ранее созданной заявки на аудиторию', 2, 4, 2, NULL);
