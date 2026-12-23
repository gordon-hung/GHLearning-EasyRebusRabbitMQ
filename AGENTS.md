# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-rebus-rabbitmq-sample**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-rebus-rabbitmq-sample`
- Solution: `GHLearning.RebusRabbitMQSample.slnx`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `GHLearning.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/GHLearning.RebusRabbitMQSample.Application/GHLearning.RebusRabbitMQSample.Application.csproj` (library/app)
  - `src/GHLearning.RebusRabbitMQSample.Domain/GHLearning.RebusRabbitMQSample.Domain.csproj` (library/app)
  - `src/GHLearning.RebusRabbitMQSample.Infrastructure/GHLearning.RebusRabbitMQSample.Infrastructure.csproj` (library/app)
  - `src/GHLearning.RebusRabbitMQSample.SharedKernel/GHLearning.RebusRabbitMQSample.SharedKernel.csproj` (library/app)
  - `src/GHLearning.RebusRabbitMQSample.WebApi/GHLearning.RebusRabbitMQSample.WebApi.csproj` (web)
  - `tests/GHLearning.RebusRabbitMQSample.ApplicationTests/GHLearning.RebusRabbitMQSample.ApplicationTests.csproj` (tests)
  - `tests/GHLearning.RebusRabbitMQSample.DomainTests/GHLearning.RebusRabbitMQSample.DomainTests.csproj` (tests)
  - `tests/GHLearning.RebusRabbitMQSample.WebApiTests/GHLearning.RebusRabbitMQSample.WebApiTests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real RabbitMQ broker or database, OpenTelemetry collector or any other external service. Replace clients with substitutes or in-memory implementations, and start the app through `IsolatedAppFactory`. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- Tests use xUnit + NSubstitute. Do not introduce other test or mocking frameworks (NUnit, MSTest, Moq, FakeItEasy). Add or update tests together with behaviour changes.
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).

## Architecture rules (DDD)

Dependencies point inwards: WebApi → Application → Domain. Infrastructure implements the interfaces declared in Domain and SharedKernel.

- **Domain** (`GHLearning.RebusRabbitMQSample.Domain`): entities, domain events and repository interfaces. It must not reference EF Core, Rebus or any other infrastructure package.
- **Application**: service interfaces live in `Abstractions/Services` and implementations in `Services`. DTOs are in `Dtos`. Services coordinate domain entities to carry out use cases.
- **Infrastructure**: EF Core `NotificationDbContext`, persistence entities, repository implementations, `SqlUnitOfWork`, `RebusEventBus` and the Rebus message handlers. The repository maps domain entities to persistence entities and back.
- **WebApi**: controllers, filters and `Program.cs` only. Controllers receive HTTP requests and call Application interfaces; they contain no business logic.
- **SharedKernel**: shared abstractions such as `IDomainEvent`, `IEventBus`, `IGuidGenerator` and `ISqlUnitOfWork`.

## Coding conventions

- Classes, methods and properties use `PascalCase`; private fields use `_camelCase`; locals use `camelCase`; interfaces start with `I`.
- All I/O is `async`/`await`, and async methods end with `Async`.
- Prefer constructor injection. Controllers depend on Application interfaces only.
- Domain entity properties use `private set` and change state through methods. Domain entities carry no EF Core attributes; configure EF Core with the Fluent API.

## Messaging

- `Program.cs` registers three named Rebus buses (`notification_service_bus`, `notification_bus`, `urgent_notification_bus`). Send or publish through `IEventBus` with the bus key; do not resolve `IBus` directly in Application code.
- New message handlers implement `IHandleMessages<T>` in Infrastructure; they are picked up by `AutoRegisterHandlersFromAssemblyOf`.
- If you add a new queue or bus, update the messaging table in both READMEs.

## Testing rules

- Test projects must reference `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk` and `NSubstitute`, and use only `[Fact]` and `[Theory]`.
- All mocks, stubs and spies use NSubstitute.
- NUnit, MSTest, Moq, FakeItEasy, Rhino Mocks and any other unapproved test or mocking framework are forbidden. A PR that adds one must not be merged.

## Pull requests

- Use Conventional Commits for the title, for example `feat(notification): implement send notification use case`.
- Do not break the dependency rules above (Domain must never reference Infrastructure).
- Include new or updated unit tests.
