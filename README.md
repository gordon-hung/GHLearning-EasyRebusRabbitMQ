# ghlearning-rebus-rabbitmq-sample

**English** | [繁體中文](README.zh-TW.md)

A notification service built with **Domain-Driven Design** that stores notifications in SQLite (EF Core) and sends domain events over **RabbitMQ** with **[Rebus](https://github.com/rebus-org/Rebus)**.

## Messaging

`Program.cs` registers three named Rebus buses, and `RebusEventBus` picks one by key through `IBusRegistry`:

| Bus key | Input queue | Used for |
|---|---|---|
| `notification_service_bus` | `notification_service` | `Publish` of `NotificationSentEvent` |
| `notification_bus` | `notification_queue` | `Send` of `NotificationSentEvent` |
| `urgent_notification_bus` | `urgent_notification_queue` | `Send` of `UrgentNotificationEvent` |

Handlers in the Infrastructure project (`NotificationSentEventHandler`, `NotificationSentHandler`, `UrgentNotificationEventHandler`) implement `IHandleMessages<T>` and are registered with `AutoRegisterHandlersFromAssemblyOf`.

## Endpoints

| Method | Path | Description |
|---|---|---|
| `POST` | `/api/Notification/notification` | Save a notification and send/publish `NotificationSentEvent` |
| `POST` | `/api/Notification/urgent-notification` | Save an urgent notification and send `UrgentNotificationEvent` |
| `GET` | `/api/Notification/{id}` | Get a notification (404 if not found) |

Swagger UI: `/swagger` (Development).

## Project structure

| Project | Layer |
|---|---|
| `GHLearning.RebusRabbitMQSample.Domain` | `Notification` entity, domain events, `INotificationRepository` - no external dependencies |
| `GHLearning.RebusRabbitMQSample.Application` | `INotificationService` / `NotificationService`, DTOs |
| `GHLearning.RebusRabbitMQSample.Infrastructure` | `NotificationDbContext`, persistence entities, repository, `SqlUnitOfWork`, `RebusEventBus`, message handlers |
| `GHLearning.RebusRabbitMQSample.SharedKernel` | `IDomainEvent`, `IEventBus`, `IGuidGenerator`, `ISqlUnitOfWork` |
| `GHLearning.RebusRabbitMQSample.WebApi` | `NotificationController`, `Program.cs` |
| `tests/*` | `DomainTests`, `ApplicationTests`, `WebApiTests` (xUnit + NSubstitute). No RabbitMQ server is needed. |

Dependencies point inwards: WebApi → Application → Domain. The Domain layer never references Infrastructure.

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and RabbitMQ on `localhost:5672` (`guest`/`guest`). The SQLite file `notification.db` is created on start-up (`EnsureCreated`).

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:management
dotnet build
dotnet test
dotnet run --project src/GHLearning.RebusRabbitMQSample.WebApi
```

## For AI agents

See [AGENTS.md](AGENTS.md) for architecture rules, testing rules and commands.
