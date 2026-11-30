# Mini Order Processing API

Учебный REST API на C# для создания и поиска заказов, расчёта скидок и имитации оплаты. Проект показывает, как паттерны проектирования применяются к небольшим задачам в ASP.NET Core.

Стек проекта — **.NET 8**, **ASP.NET Core Minimal API**, **Swagger UI** и **xUnit**. Заказы хранятся в памяти и сбрасываются при перезапуске приложения. Оплата имитируется внутри API.

## Запуск

Установи .NET 8 SDK и выполни из корня репозитория:

```bash
dotnet run --project MiniOrderProcessingApi --launch-profile http
```

Открой [Swagger UI](http://localhost:5127/swagger). Профиль `http` запускает приложение в окружении `Development`, в котором доступен Swagger.

## Маршруты API

| Метод и путь | Пример тела запроса | Результат |
| --- | --- | --- |
| `POST /orders` | `{"productName":"Книга"}` | `201 Created` с ID заказа и заголовком `Location` |
| `GET /orders/{id}` | — | `200 OK` с заказом или `404`, если заказ отсутствует |
| `POST /orders/quote` | `{"price":1000,"discountType":"promo"}` | `200 OK` с `{"finalPrice":900}` или `400` для неизвестного типа скидки |
| `POST /orders/{id}/pay` | `{"method":"card"}` | `200 OK` с ID заказа и статусом оплаты. Для неизвестного заказа возвращается `404`, для неизвестного способа оплаты — `400` |

Для проверки в Swagger создай заказ через `POST /orders`, скопируй `id` из ответа и используй его в маршрутах чтения и оплаты. Расчёт цены можно вызвать отдельно. Тип `standard` сохраняет исходную цену, а `promo` применяет скидку 10%. При оплате `card` возвращается статус `approved`, при `bankTransfer` — `pending`. Результат оплаты картой с ID заказа записывается в консоль.

## Паттерны в проекте

| Паттерн | Где применяется |
| --- | --- |
| Repository | `IOrderRepository` задаёт операции сохранения и поиска. `InMemoryOrderRepository` хранит заказы в памяти. |
| Strategy | `IDiscountStrategy` объединяет варианты расчёта цены. Маршрут выбирает стратегию по `discountType`. |
| Factory Method | Подклассы `PaymentFlow` создают обработчик оплаты через `CreateProcessor()`. Общий процесс описан в `Pay()`. |
| Builder | `OrderBuilder` собирает заказы для тестов и создаёт новый экземпляр при каждом вызове `Build()`. |
| Adapter | `CardPaymentProcessor` передаёт ID заказа в `FakeCardGateway` в виде строки и переводит код ответа в статус приложения. |
| Decorator | `LoggingPaymentProcessor` оборачивает обработчик оплаты картой и логирует результат вызова. |
| Singleton | `AddSingleton` регистрирует общий экземпляр репозитория в DI-контейнере. Тест проверяет, что две области DI получают один экземпляр. |

## Структура и тесты

- [`MiniOrderProcessingApi/`](MiniOrderProcessingApi/) — маршруты в `Program.cs`, модели, DTO, репозиторий и сервисы оплаты и скидок.
- [`MiniOrderProcessingApi.Tests/`](MiniOrderProcessingApi.Tests/) — тесты xUnit для репозитория, сборщика заказов, адаптера оплаты и срока жизни Singleton в DI.
- [`LEARNING_PROGRESS.md`](LEARNING_PROGRESS.md) — журнал упражнений и выводов.

Запуск тестов из корня репозитория:

```bash
dotnet test MiniOrderProcessingApi.Tests
```
