# Информационная система бронирования аудиторий преподавателями университета КГЭУ

## Тема

**Основная тема:** Информационная система бронирования аудиторий преподавателями университета.

**Запасной вариант:** Система управления заявками на бронирование аудиторий.

## Автор

**ФИО:** Салахов Амир

**Группа:** ТРИС-3-23

## Стек технологий

- Vue 3
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- JWT Authentication

## Статус проекта

Проект находится на этапе разработки в рамках лабораторных работ.

Реализованы:
- Создание и просмотр заявок на бронирование аудиторий.
- Хранение данных в PostgreSQL.
- Авторизация пользователей по email и паролю.
- Хеширование паролей.
- Авторизация с использованием JWT.
- Разграничение прав доступа по ролям Admin, Operator и Teacher.
- Проверка прав пользователя при изменении статуса заявки.
- Защита от выполнения вредоносного HTML при отображении пользовательских данных.

## Документация

- [Описание проекта](docs/project-proposal.md)
- [Требования ЛР1](docs/lab-01-requirements.md)
- [ER-модель](docs/lab-02-er.md)
- [API-контракт](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Архитектура](docs/architecture.md)
- [Матрица ролей и прав доступа](docs/role-matrix.md)
- [Отчёт ЛР11](docs/reports/lab-11.md)
- [Чек-лист приёмки](docs/acceptance-check.md)
- [Известные дефекты](docs/known-defects.md)
- [Отчёт ЛР12](docs/reports/lab-12.md)
- [Чек-лист предзащиты ЛР13](docs/predefense-check.md)
- [Пояснительная записка](docs/kursovaya-zapiska.md)
- [Отчёт ЛР13](docs/reports/lab-13.md)

## Запуск клиента

Клиент и сервер запускаются одновременно в двух отдельных терминалах PowerShell.

Перед первым запуском создать файл `frontend/.env` на основе `frontend/.env.example`.
Перейти в папку frontend:

```bash
cd frontend
```

Установить зависимости:

```bash
npm install
```

Запустить клиент:

```bash
npm run dev
```

Открыть адрес Vite, обычно http://localhost:5173.

## Запуск серверной части (ASP.NET Core Web API)

Открыть второе окно PowerShell из корневой папки проекта.

Перейти в папку backend:

```bash
cd backend
```

Восстановить зависимости:

```bash
dotnet restore
```

Запустить сервер:

```bash
dotnet run
```

После запуска:

- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Проверка доступности: http://localhost:5000/health
- Информация о приложении: http://localhost:5000/info

## Создание базы данных и первичная настройка

### Требования

- PostgreSQL 16;
- .NET SDK 10;
- установленный инструмент dotnet-ef 10;
- Node.js 22.18.0 или новее из поддерживаемых версий.

### Создание базы данных

Создать пустую базу данных PostgreSQL с именем `course_tickets`.

### Настройка секретов

Перейти в папку backend:

```powershell
cd backend
```

Настроить строку подключения:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=course_tickets;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

Настроить JWT:

```powershell
dotnet user-secrets set "Jwt:Key" "ВАШ_СЕКРЕТНЫЙ_КЛЮЧ"
dotnet user-secrets set "Jwt:Issuer" "AuditoriumBooking"
dotnet user-secrets set "Jwt:Audience" "AuditoriumBooking"
```

Настроить начальные пароли пользователей:

```powershell
dotnet user-secrets set "InitialPasswords:petrov@example.com" "ПАРОЛЬ_ОПЕРАТОРА"
dotnet user-secrets set "InitialPasswords:ivanov@example.com" "ПАРОЛЬ_ПРЕПОДАВАТЕЛЯ"
```

### Применение миграций и заполнение данными

Применить миграции из папки backend:

```powershell
dotnet ef database update
```

Вернуться в корень проекта:

```powershell
cd ..
```

В pgAdmin открыть Query Tool базы `course_tickets` и выполнить содержимое файла `db/seed.sql`.

Миграции автоматически создают таблицы, роли и статусы. Файл `seed.sql` добавляет аудитории, учебных пользователей и заявки.

**Важно:** не выполнять `db/schema.sql` после применения миграций. Этот файл удаляет существующие таблицы и предназначен для отдельного учебного пересоздания схемы.

## Авторизация и безопасность

- Для авторизации используется JWT.
- Пароли хранятся в виде хешей с помощью ASP.NET Core Identity PasswordHasher.
- Неавторизованные запросы получают HTTP 401.
- Пользователи без необходимых прав получают HTTP 403.
- Проверка принадлежности заявки исполнителю выполняется на сервере.
- Пользовательский HTML выводится через Vue-интерполяцию без использования `v-html`.

## Лабораторные работы

- ЛР9 — добавление справочников ролей и статусов.
- ЛР10 — подключение Entity Framework Core и PostgreSQL.
- ЛР11 — авторизация и разграничение прав доступа.

## Версии технологий
- .NET SDK 10
- ASP.NET Core 10
- Entity Framework Core 10.0.0
- Npgsql EF Core Provider 10.0.0
- Vue 3.5.42
- Vue Router 5.4.0
- Vite 8.2.2
- PostgreSQL 16
- Node.js 22.18.0 или 24.12.0 и новее
- dotnet-ef 10.0.0

## Настройка frontend

Создать файл `.env` на основе `.env.example`.

Пример настроек:

```env
VITE_API_BASE_URL=http://localhost:5000
```

Рабочий режим использует API, mock отключён.

## Проверочный сценарий ЛР12

1. Войти под пользователем Operator.
2. Создать заявку через Vue.
3. Назначить исполнителя Teacher.
4. Войти под пользователем Teacher.
5. Изменить статус назначенной заявки на `InProgress`.
6. Проверить один и тот же ID в интерфейсе, Network и PostgreSQL.
7. Перезапустить API и убедиться, что заявка сохранилась.

## Известные ограничения

- Проект предназначен для локального учебного использования.
- Для запуска необходимы PostgreSQL, .NET SDK и Node.js.
- Секреты и пароли задаются локально через User Secrets и не хранятся в Git.

## Лабораторная работа 12

- ЛР12 — сквозная сборка Vue, ASP.NET Core Web API и PostgreSQL.
- Отчёт: [ЛР12](docs/reports/lab-12.md).
