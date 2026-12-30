# FinTracker

**[Скачать v2.0.0](https://github.com/Code-Brew-Git-Hub/FinTracker/releases/tag/v2.0.0)** · [English](README.md) · [Все релизы](https://github.com/Code-Brew-Git-Hub/FinTracker/releases)

Загрузите банковскую выписку, распределите операции по категориям и тегам и сравните расходы за разные периоды. FinTracker работает локально и хранит данные в PostgreSQL.

Команда Code&Brew разработала FinTracker по заказу СКБ Контур в рамках дисциплины «Проектный практикум» в УрФУ. Во время летней практики команда продолжила работу над проектом и добавила в API регистрацию и вход в аккаунт.

![Главная страница FinTracker](docs/home.png)

## Запуск на Windows

1. Запустите Docker Desktop.
2. Скачайте и распакуйте [архив v2.0.0](https://github.com/Code-Brew-Git-Hub/FinTracker/archive/refs/tags/v2.0.0.zip).
3. Запустите **start.bat** и откройте [localhost:8080](http://localhost:8080). Для остановки используйте **stop.bat**.

4. Нажмите на значок профиля, выберите «Зарегистрироваться», создайте аккаунт и войдите. Для знакомства используйте тестовую выписку.

> Запускайте v2 из отдельной папки. При первом запуске создаются локальный ключ JWT и новый том PostgreSQL. Автоматического переноса данных из 1.x нет. Сохраните старую базу и файл .env.

## История проекта

| Этап | Результат |
| --- | --- |
| [v1.0.0](https://github.com/Code-Brew-Git-Hub/FinTracker/releases/tag/v1.0.0) | Версия для проектного практикума с учётом и анализом личных расходов. |
| [v1.1.0](https://github.com/Code-Brew-Git-Hub/FinTracker/releases/tag/v1.1.0) | Обновили бэкенд и добавили тесты сервисов. |
| v2.0.0 | Летняя практика. Регистрация, вход и выход, доступ к операциям через учётную запись. |

## Структура проекта

- [Бэкенд на ASP.NET Core](FinTracker.Backend) — обработка транзакций, импорт выписок и аналитика.
- [Веб-интерфейс](FinTracker.Frontend) — HTML, CSS и JavaScript.
- [Docker Compose](docker) — запуск компонентов приложения и PostgreSQL.
- [Аналитические материалы](docs/analitics) — требования и описание модулей.

## Команда

| Участник | Роль |
| --- | --- |
| [Дмитрий Максим](https://github.com/trydov1k) | Тимлид, бэкенд-разработчик |
| [Дмитрий Аксенов](https://github.com/MATFIX-coder) | UI/UX-дизайнер |
| [Алексей Еремин](https://github.com/Alexey-Eremin-lalala) | DevSecOps-инженер |
| [Александр Золотухин](https://github.com/Alexandr2807) | Системный аналитик |
| [@Omnifisans](https://github.com/Omnifisans) | Фронтенд-разработчик |
| [@RefGnom](https://github.com/RefGnom) | Куратор |
