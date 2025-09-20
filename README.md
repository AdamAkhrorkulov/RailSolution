# RailSolution

Система для работы с железнодорожными поездами и вагонами, включающая библиотеку нормализации индексов поездов, консольное приложение и REST API.

# Структура проекта

RailSolution/
  Rail.Indexing/           # Библиотека нормализации индексов поездов
  rail-cli/               # Консольное приложение
  Rail.Api/               # REST API сервис
  Rail.Indexing.Tests/    # Юнит-тесты
  wagons.csv             # Пример CSV файла с данными

# Компоненты системы

# 1. Rail.Indexing - Библиотека нормализации
 Нормализация индексов поездов в формат `XXXX YYY ZZZZ`
 Поддержка различных разделителей (пробел, тире, слеш)
 Автоматическое определение порядка частей индекса
 Собственные исключения для ошибок валидации

# 2. rail-cli - Консольное приложение
 Команда `normalize` - нормализация индекса поезда
 Команда `stats` - анализ CSV файла с вагонами

# 3. Rail.Api - REST API
 Загрузка CSV файлов с асинхронной обработкой
 Получение списка поездов с фильтрацией и пагинацией
 Статистика по поездам с кэшированием
 Swagger документация

# Требования

 .NET 8.0 SDK
 SQLite (встроенный в EF Core)
 Visual Studio 2022 или VS Code

# Установка и запуск

# 1. Клонирование и восстановление зависимостей

```bash
git clone <repository-url>
cd RailSolution
dotnet restore
```

# 2. Запуск тестов

```bash
# Запуск всех тестов
dotnet test

# Запуск тестов с покрытием кода
dotnet test --collect:"XPlat Code Coverage"
```

# 3. Сборка проекта

```bash
# Сборка всего решения
dotnet build

# Сборка в режиме Release
dotnet build --configuration Release
```

# Использование консольного приложения (rail-cli)

# Нормализация индекса поезда

```bash
# Переход в папку CLI приложения
cd rail-cli

# Сборка приложения
dotnet build

# Нормализация индекса
dotnet run --project rail-cli -- normalize 74785/35-69803
```

# Анализ CSV файла

```bash
# Анализ файла wagons.csv
dotnet run --project rail-cli -- stats --file wagons.csv

# Анализ любого CSV файла
dotnet run stats --file "path/to/your/file.csv"
```

# Использование REST API

# 1. Запуск API сервера

```bash
cd Rail.Api
dotnet run
```

API будет доступен по адресу:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

# 2. Swagger документация

После запуска API откройте в браузере:
- `https://localhost:5001/swagger` (HTTPS)
- `http://localhost:5000/swagger` (HTTP)

# 3. Основные эндпоинты

# Загрузка CSV файла
```bash
POST /api/v1/upload/csv
Content-Type: multipart/form-data

# Используйте curl или Postman для загрузки файла
curl -X POST "https://localhost:5001/api/v1/upload/csv" \
  -H "accept: */*" \
  -H "Content-Type: multipart/form-data" \
  -F "file=@wagons.csv"
```

# Получение списка поездов
```bash
GET /api/v1/trains?page=1&pageSize=10&sortBy=CreatedAt&sortOrder=desc

# С фильтрацией по дате
GET /api/v1/trains?fromDate=2024-01-01&toDate=2024-12-31

# Поиск по индексу
GET /api/v1/trains?search=7478
```

# Статистика по поезду
```bash
GET /api/v1/trains/7478 035 6980/stats
```

# Настройка базы данных

База данных SQLite создается автоматически при первом запуске API в файле `rail.db`.

# Миграции

```bash
cd Rail.Api

# Создание новой миграции (если изменили модели)
dotnet ef migrations add MigrationName

# Применение миграций
dotnet ef database update
```

# Конфигурация

# appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=rail.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```
# Особенности реализации

# Кэширование
- Статистика поездов кэшируется на 60 секунд
- Кэш автоматически инвалидируется при добавлении новых данных

# Фоновые задачи
- CSV файлы обрабатываются асинхронно в фоновом режиме
- Очередь обработки с автоматическим retry

# Валидация
- FluentValidation для параметров запросов
- Валидация индексов поездов с подробными сообщениями об ошибках

# Логирование
- Структурированное логирование через ILogger
- Логирование всех операций с базой данных

# Разработка

# Структура кода
- Repository pattern для доступа к данным
- Service layer для бизнес-логики
- DTO для передачи данных через API
- Dependency Injection для всех сервисов


# Troubleshooting

# Проблемы с SSL сертификатом

```bash
# Создание доверенного сертификата для разработки
dotnet dev-certs https --trust
```

# Проблемы с базой данных

```bash
# Удаление и пересоздание базы данных
rm Rail.Api/rail.db
dotnet ef database update
```

# Проблемы с портами

Измените порты в `Rail.Api/Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```