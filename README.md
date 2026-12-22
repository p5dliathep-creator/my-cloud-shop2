# Практическая работа №3 — CloudShop

ASP.NET Core 10, REST API, PostgreSQL, Docker Compose и GitHub Actions/GHCR.

## Запуск онлайн

1. Создать публичный репозиторий `my-cloud-shop` на GitHub с README.
2. Загрузить в корень репозитория все файлы этого проекта, включая папки с точками
   `.github` и `.devcontainer`. Не загружать ZIP целиком и не создавать лишнюю вложенную папку.
3. Code → Codespaces → Create codespace on main. В случае вопроса о конфигурации
   выбрать конфигурацию проекта (.NET 10 и Docker).
4. В терминале Codespaces (в корне репозитория):

```bash
docker compose up --build -d
docker compose ps
```

5. В Ports открыть порт 8080 в браузере (при необходимости добавить вручную).
   Сначала использовать Private; для демонстрации по ссылке сменить Port Visibility
   на Public только на время показа учебного каталога. Не вводить личные данные.
6. Добавить 2–3 товара. Обновить страницу, затем перезапустить контейнеры:

```bash
docker compose down
docker compose up -d
```

Данные в PostgreSQL сохраняются в томе postgres_data (не используйте down -v).

## CI/CD

При push в main GitHub Actions собирает проект и публикует образ в GHCR.
На GitHub открыть Actions → CI-CD Build and Push. Если публикация не разрешена:
Settings → Actions → General → Workflow permissions, включить необходимые права
в соответствии с заданием. Пайплайн запрашивает contents: read и packages: write.
После успешной сборки в Packages появится my-cloud-shop:latest.

В настройках пакета (Package settings) сделать его Public, если необходимо
скачивание без авторизации. В Codespaces:

```bash
docker compose down
docker run --name cloud-shop-demo -d -p 8080:80 --pull always ghcr.io/YOUR_LOGIN/my-cloud-shop:latest
```

YOUR_LOGIN — ваш логин GitHub строчными буквами. Открыть порт 8080.
Это автономный режим без PostgreSQL: два тестовых товара, данные в памяти.
При перезапуске контейнера изменения пропадут. Для возвращения к PostgreSQL:

```bash
docker rm -f cloud-shop-demo
docker compose up -d
```

## Что показать преподавателю

- GitHub-репозиторий и историю коммитов.
- Codespaces: два сервиса в docker compose ps, сайт на 8080, добавление товара.
- Сохранение товара после перезапуска Compose.
- Зелёный запуск Actions и опубликованный пакет GHCR.
- Запуск скачанного образа и демонстрационный каталог.
- По окончании остановить Codespace, чтобы не расходовать квоту.

Пароли PostgreSQL в Compose — только учебные, база не проброшена наружу.
