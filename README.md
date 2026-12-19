# Stop Scout

**PL:** Stop Scout pokazuje żywe odjazdy komunikacji miejskiej w Gdańsku (otwarte dane ZTM). Aplikacja jest projektowana jako offline-first, do pracy w terenie.

**EN:** Stop Scout shows live public-transport arrivals for Gdańsk using ZTM open data. It is designed to stay usable in the field with poor network.

Current build: searchable list of 750 stops, live departures per pole with delays, pull-to-refresh, background polling, offline copy of the stop list, local accounts and favourite stops in SQLite. The map is not wired yet.

---

## Run

Requires [.NET 10 SDK](https://dotnet.microsoft.com/) and the MAUI Android workload (`dotnet workload install maui`).

```bash
dotnet workload restore
dotnet build StopScout.sln
dotnet test
dotnet build src/StopScout.Maui/StopScout.Maui.csproj -f net10.0-android
```

Deploy to an Android emulator (example AVD `pixel_7_-_api_36_0`):

```bash
dotnet build src/StopScout.Maui/StopScout.Maui.csproj -f net10.0-android -t:Run
```

Windows MAUI (`net10.0-windows10.0.19041.0`) is included. iOS / Mac Catalyst TFMs can be added on a Mac.

`ApplicationId`: `pl.edu.pg.student.stopscout`.

---

## Architecture

```mermaid
flowchart LR
  Tests[tests/StopScout.Tests xUnit] --> Infrastructure
  Maui[src/StopScout.Maui composition root, MVVM] --> Application
  Maui --> Infrastructure
  Infrastructure[src/StopScout.Infrastructure repositories, HTTP, SQLite] --> Application
  Infrastructure --> Domain
  Application[src/StopScout.Application use cases, ports] --> Domain
  Domain[src/StopScout.Domain entities, formatters, rules]
```

- **Domain** references nothing beyond the BCL: entities, formatters and rules.
- **Application** references Domain. It holds use cases and the ports they need (`IStopRepository`, `IDepartureRepository`, `IUserRepository`, `IPasswordHasher`, …) and the shared state, `AppStore`.
- **Infrastructure** implements the ports. `ZtmStopRepository` and `ZtmDepartureRepository` map ZTM JSON to domain entities, so DTOs never leave this layer. SQLite rows are mapped the same way: the domain carries no database attributes.
- **MAUI** is the composition root (`MauiProgram.cs`). Views bind to ViewModels; ViewModels take use cases.

### Navigation

Tabs are Shell content. Departures are a page pushed on top of them, addressed like a URL: `departures?stopId=2072` (`AppRoutes`). `DeparturesViewModel` reads the parameter through `IQueryAttributable`.

### Shared state and optimistic favourites

`AppStore` is a singleton holding one immutable `AppState`: the signed-in account and its favourite poles. Screens read `State` and follow the `Changed` event.

`ToggleFavoriteAsync` changes the state first, so the star reacts at once, and writes to SQLite after that. If the write fails, only that stop goes back to what the database holds, and the user is told. Writes are queued, so quick taps end in the last chosen state.

### Accounts

Accounts live only on the device, in `stopscout.db3` (`sqlite-net-pcl`). `BcryptPasswordHasher` (BCrypt.Net-Next, cost 12) stores a salted hash, never the password, and runs off the UI thread. BCrypt ignores everything past 72 bytes, so longer passwords are refused. The id of the signed-in user is kept in `SecureStorage`.

### Loading, polling and lifecycle

`DeparturesPage` starts polling in `OnAppearing` and cancels it in `OnDisappearing`, and also when the app goes to the background. A poll runs every 30 s, because the API caches answers for 20 s. Rows are patched in place, so the scroll position survives.

Times arrive as ISO-8601 in UTC and are converted only for display. Departures more than 2 minutes in the past are hidden (`DepartureVisibilityRule`).

### Network errors

`ZtmApiClient` turns every failure into a `DataSourceException` with a reason: offline, timeout, unauthorized, server error or invalid response. Transient failures are retried twice with a growing delay; each attempt may take 10 s. If content is already on screen it stays there, with a notice that it is old.

### Request authorization

ZTM data is public and needs no key. `CkanAuthorizationHandler` adds the `Authorization` header when `ZtmOptions.CkanApiToken` is set, and only for the CKAN host. No token is stored in the repository.

---

## Data

[ZTM Gdańsk open data](https://ckan.multimediagdansk.pl/dataset/tristar), dataset `tristar`:

| What | Endpoint | Notes |
| --- | --- | --- |
| Stops | `stopsingdansk.json` | 0.7 MB, published nightly, kept on disk for 24 h |
| Vehicles | `baza-pojazdow.json` | 0.3 MB register of the fleet: model, year, patron, equipment; kept on disk for 24 h. Optional, departures work without it |
| Departures | `ckan2.multimediagdansk.pl/departures?stopId=…` | an unknown or idle stop returns `200` with an empty body |

---

## Tests

```bash
dotnet test tests/StopScout.Tests
dotnet test tests/StopScout.E2E
```

- **StopScout.Tests** covers the domain, use cases with a frozen clock, `AppStore` with its rollback, ZTM repositories through the real HTTP pipeline with only the network replaced, and SQLite repositories on a real database file.
- **StopScout.E2E** drives the installed app on an emulator over `adb`: navigation, search, refresh, polling, airplane mode, disabled animations, registration, login, favourites and their rollback. It uses the live API and is skipped when no emulator is running. **It erases the app's data**, so a phone is used only when named in `ANDROID_SERIAL`. Install the app first with `-t:Run`.

---

## Not wired yet

| Area | Where it will live |
| --- | --- |
| Map (WebView + OpenStreetMap) | `MapPlaceholderPage` |

---

## Screenshots

In [`docs/screenshots/emulator`](docs/screenshots/emulator): files `m2-*` show the current build, `m1-*` the previous one.
