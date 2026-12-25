# Low-level design and repository conventions
```text
SelfGrid/
  apps/api/
    SelfGrid.sln
    Directory.Build.props
    Directory.Packages.props
    src/SelfGrid.Api/
    src/BuildingBlocks/
    src/Modules/{Module}/
      Domain/
      Application/Features/{UseCase}/
      Infrastructure/Persistence/
      Presentation/Endpoints/
      Contracts/
    tests/{Unit,Integration,Architecture,Functional}/
  apps/web/
    src/app/core/{auth,config,interceptors,realtime}/
    src/app/shared/{ui,utilities}/
    src/app/layouts/
    src/app/features/{feature}/{pages,components,data-access,state,models}/
    src/styles/
  infrastructure/{docker,nginx,postgres,redis,monitoring}/
  tests/{e2e,performance,security}/
  docs/
  scripts/
  .github/workflows/
```
Use separate assemblies for substantial modules, not empty projects. Domain independent; Application depends on domain/contracts; Infrastructure implements ports; API composition root. Feature handlers validate, authorize, execute domain rules, persist via EF Core. No generic repository merely wrapping EF. Angular standalone, strict TS, lazy routes, Signals and RxJS, Tailwind/CDK, ECharts.
Task completion: lock/version-check task, transition, write activity and outbox in one transaction; XP consumer uses unique source ID; UI reconciles eventual update. Financial transfers atomic. Recurrence uses unique occurrence keys. Use RFC 9457 errors and cancellation tokens.
