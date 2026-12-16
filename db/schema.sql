
-- ЛР9: схема базы данных системы бронирования аудиторий

DROP TABLE IF EXISTS tickets CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS sites CASCADE;

CREATE TABLE sites (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(500)
);

CREATE TABLE users (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE tickets (
    id SERIAL PRIMARY KEY,
    number INTEGER NOT NULL UNIQUE,
    title VARCHAR(80) NOT NULL
        CHECK (char_length(title) BETWEEN 5 AND 80),
    description VARCHAR(500) NOT NULL
        CHECK (char_length(description) BETWEEN 10 AND 500),
    site_id INTEGER NOT NULL REFERENCES sites(id),
    status VARCHAR(20) NOT NULL DEFAULT 'New'
        CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by_user_id INTEGER NOT NULL REFERENCES users(id),
    assignee_user_id INTEGER REFERENCES users(id)
);

-- Ускоряет фильтрацию заявок по статусу
CREATE INDEX tickets_status_idx ON tickets (status);

-- Ускоряет поиск заявок по аудитории
CREATE INDEX tickets_site_id_idx ON tickets (site_id);
