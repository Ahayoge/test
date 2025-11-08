# О сайте <img align="center" src="https://c.tenor.com/fYg91qBpDdgAAAAi/bongo-cat-transparent.gif"  width="30">

Веб-сервис с расчетом нагрузки сети на квартал / дом / секцию

[Ccылка на репозиторий backend части](https://github.com/HappyCode-Urfu/INPAD-STORE-SERVER)

## Авторы

<a href="https://github.com/HappyCode-Urfu/INPAD-STORE-CLIENT/graphs/contributors">
  <img alt="icons" src="https://contrib.rocks/image?repo=HappyCode-Urfu/INPAD-STORE-CLIENT" />
</a>

## 📜 Содержание

- [Стек Frontend приложения](#стек-frontend-приложения)
- [Структура проекта](#структура-проекта-img-srchttpsmedia2giphycommediaqssgempkyeohbcb7e1giphygifcidecf05e47a0n3gi1bfqntqmob8g9aid1oyj2wr3ds3mg700blridgiphygif-width-20)
- [Docker](#docker)
- [Команды](#команды-img-srchttpsmedia2giphycommediaqssgempkyeohbcb7e1giphygifcidecf05e47a0n3gi1bfqntqmob8g9aid1oyj2wr3ds3mg700blridgiphygif-width-20)
- [.env режимы](#импорт-для-envрежим)
- [Environment variables](#environment-variables)

## Стек Frontend приложения

- ![React](https://img.shields.io/badge/react-%2320232a.svg?style=for-the-badge&logo=react&logoColor=%2361DAFB)
- ![SCSS](https://img.shields.io/badge/SCSS-hotpink.svg?style=for-the-badge&logo=SASS&logoColor=white)
- ![TypeScript](https://img.shields.io/badge/typescript-%23007ACC.svg?style=for-the-badge&logo=typescript&logoColor=white)
- ![Axios](https://img.shields.io/badge/Axios-5A29E4.svg?style=for-the-badge&logo=Axios&logoColor=white)
- ![Tanstack-query](https://img.shields.io/badge/React%20Query-FF4154.svg?style=for-the-badge&logo=React-Query&logoColor=white)
- ![React Router Dom](https://img.shields.io/badge/React%20Router-CA4245.svg?style=for-the-badge&logo=React-Router&logoColor=white)
- ![Recoil](https://img.shields.io/badge/Recoil-3578E5.svg?style=for-the-badge&logo=Recoil&logoColor=white)
- ![Vite](https://img.shields.io/badge/Vite-646CFF.svg?style=for-the-badge&logo=Vite&logoColor=white)
- ![Yarn](https://img.shields.io/badge/Yarn-2C8EBB?style=for-the-badge&logo=yarn&logoColor=white)


## Структура проекта <img src="https://media2.giphy.com/media/QssGEmpkyEOhBCb7e1/giphy.gif?cid=ecf05e47a0n3gi1bfqntqmob8g9aid1oyj2wr3ds3mg700bl&rid=giphy.gif" width ="20">

```
.
└── .../
    ├── .env.production
    ├── .env.development
    ├── dist/ - Сборка проекта
    ├── public/ - Каталог, в котором лежат файлы, изменяемые и перемещаемые бандлером
    └── src/ - Корневая папка с кодом
        ├── assets/
        ├  ├── fonts/ - шрифты
        ├  ├── icons/ - иконки svg
        ├  └── images/ - картинки png 
        ├── enums/ - переиспользуемые enum
        ├── navigation/ - навигация
        ├── screens/ - страницы
        ├── services/ - сервисы (HTTP, EventBus)
        ├── shared/ - Переиспользуемые компоненты, кастомные хуки
        ├── store/ - state
        ├── styles/ - глобальные стили
        ├── types/ - глобальные типы
        ├── utils/ - утилиты
        ├── App.tsx
        ├── config.ts - конфиг
        ├── vite-env.d.ts
        └── main.tsx
```

## Docker

```
# Сборка
docker build -t client .

# Запуск
docker run -p 3000:80 client
```

или

```
# Сборка
make build

# Запуск
make run
```

## Команды <img src="https://media2.giphy.com/media/QssGEmpkyEOhBCb7e1/giphy.gif?cid=ecf05e47a0n3gi1bfqntqmob8g9aid1oyj2wr3ds3mg700bl&rid=giphy.gif" width ="20">

> Заметка: запускать через `yarn «имя команды»`

| Команда      | Описание                                       |
|--------------|------------------------------------------------|
| `install`    | Установить зависимости                         |
| `dev`        | Запустить React приложение                     |
| `lint`       | Проверяет наличие ошибок во всём проекте       |
| `lint --fix` | исправление ошибок во всём проекте             |
| `build`      | Собрать проект                                 |
| `preview`    | Просмотр собранного проекта                    |
| `format`     | форматирование всего кода по правилам prettier |
| `serv-json`  | запуск локального fake api                     |

## Импорт для .env.[режим]

```
import.meta.env.[название]
```

Открытыми являются переменные, начинающиеся с VITE_

Например:

```
PASSWORD=qwerty
VITE_SOME_KEY=some-public-value
```

В данном случае в клиентский код попадет только VITE_SOME_KEY

## Environment variables

_Примечание: Переменные, не имеющие значений по умолчанию, являются обязательными_

| Name         | Default value          | Description                        |
|--------------|------------------------|------------------------------------|
| NODE_ENV     | development            |                                    |
| VITE_API_URL | http://localhost:10000 | Хост, на котором развернут API.    |
| CLIENT_URL   | http://localhost:3000  | Хост, на котором развернут Клиент. |

