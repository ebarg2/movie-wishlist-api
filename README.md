# Movie Service API

ASP.NET CORE Web API для управление списка фильмов пользователями

## Стек

- .NET 8
- ASP.NET CORE
- Emtity Framework Core
- SQLite
- JWT Authentication
- BCrypt

## Запуск проекта

1. Клонировать репозиторий
2. Восстановить зависимость: 'dotnet restore'
3. Запустить: 'dotnet run'
4. Открыть Swagger: 'https://localhost:5001/swagger' (или порт, указанный в консоли)

## API Endpoints

### Auth
- 'POST /api/user/register' - Регистрация пользователя
- 'POST /api/user/login' - Авторизация пользователя
- 'GET /api/user/me - Получения данных авторизированного пользователя'

### Movies (Доступ только после авторизации)
- 'GET /api/movie - Получить весь список добавленных фильмов пользователя'
- 'POST /api/movie - Добавить фильм'
- 'GET /api/movie/{id} - Получить информацию о фильме по id'
- 'PUT /api/movie/{id} - Обновить информацию о фильме по id'
- 'PATCH /api/movie/{id} - Изменить переменную Watcher на противоположную'
- 'DELETE /api/movie/{id} - Удалить информацию о фильме по id' 

## Фролов Михаил