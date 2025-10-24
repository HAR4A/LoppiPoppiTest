# Loppi Poppi Test Task, MVP Calculator

Калькулятор с одной операцией, историей и сохранением состояния. Архитектура: MVP, DI, Bootstrap.

**Unity version used:** Unity 2022.3.59f1

## Возможности

- Поддержка выражений сложения, защита от переполнения.
  
- Постоянное состояние: полная история между сессиями, инпут очищается после запуска вычисления.

- Ошибки: вывод Error + модальное сообщение.
  
- История растёт и переходит в скролл при переполнении.

- Реализована возможность сбрасывать сохраненные данные через кастомный editor tool

## Модули (asmdef)

- ApplicationContracts — общие контракты и состояния приложения.

- BusinessLogic — чистая доменная логика (валидация, парсинг, вычисление).

- ApplicationLogic — координация сценариев (use-cases), презентер и сервисы приложения.

- DataProviders — сохранение/загрузка состояния (JSON, адаптеры хранилища).

- MessagesBoxLogic — диалоговое окно ошибок и сервис показа сообщений.

- UILayer — слой интерфейса и пользовательские события.

- Infrastructure — инициализация приложения и связывание модулей.


## Технологии

- Zenject – Dependency Injection framework

- UniTask – Async/await support in Unity

- Newtonsoft.Json (Json.NET) – JSON serialization and deserialization


## Screenshots

<img width="1572" height="879" alt="image" src="https://github.com/user-attachments/assets/ff934099-b96c-431c-9d7b-2a4c05b826ef" />
<img width="410" height="877" alt="image" src="https://github.com/user-attachments/assets/10bed0d8-8dd1-4d82-99f7-81eb0f73e606" />





