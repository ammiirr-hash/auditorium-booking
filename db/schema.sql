
-- ЛР9: схема базы данных системы бронирования аудиторий

-- Удаление таблиц при учебном пересоздании схемы
DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;
DROP TABLE IF EXISTS sites CASCADE;

CREATE TABLE sites (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(500)
);

-- Справочник ролей
CREATE TABLE roles (
    id INTEGER PRIMARY KEY,
    code VARCHAR(30) NOT NULL UNIQUE,
    name VARCHAR(100) NOT NULL
);

-- Справочник статусов заявок
CREATE TABLE statuses (
    id INTEGER PRIMARY KEY,
    code VARCHAR(20) NOT NULL UNIQUE,
    name VARCHAR(50) NOT NULL
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    password_hash VARCHAR(500) NOT NULL DEFAULT '',
    role_id INTEGER NOT NULL REFERENCES roles(id)
);

CREATE TABLE tickets (
    id SERIAL PRIMARY KEY,
    number INTEGER NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL
        CHECK (char_length(title) BETWEEN 5 AND 80),
    description VARCHAR(500) NOT NULL
        CHECK (char_length(description) BETWEEN 10 AND 500),
    site_id INTEGER NOT NULL REFERENCES sites(id),
    status_id INTEGER NOT NULL REFERENCES statuses(id),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INTEGER NOT NULL REFERENCES users(id),
    assignee_user_id INTEGER REFERENCES users(id)
);

-- Индексы для поиска и фильтрации
CREATE INDEX tickets_status_id_idx ON tickets(status_id);
CREATE INDEX tickets_site_id_idx ON tickets(site_id);
