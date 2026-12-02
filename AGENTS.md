# Pravidlá projektu pre AI asistenta

## Stack
- .NET 9, C#, nullable zapnuté, varovania sú chyby. EF Core 9 nad SQLite, bez Dockera a bez databázového servera.
- Verzie balíčkov sú v Directory.Packages.props. Nový balíček nepridávaj bez opýtania.

## Konvencie
- Controller volá UserService, nikdy priamo repository. Biznis pravidlá patria do UserService.
- Chyby vracaj cez Result, nie výnimkami.
- Aktuálny čas len cez TimeProvider, nikdy DateTime.Now ani DateTimeOffset.UtcNow.
- Logy cez [LoggerMessage]. Nikdy neloguj osobné údaje (email, meno) ani tokeny, loguj Id.
- Počty a filtre rieš v databáze cez repository, nenačítavaj celé tabuľky do pamäte.

## Testy
- xUnit v3 a Shouldly. Názov testu je veta: Duplicate_email_returns_409.
- Existujúce testy nemeň. Ak zadanie odporuje existujúcemu testu, zastav sa a opýtaj sa.
- Najprv padajúci test, potom kód. Unit aj integračné testy bežia lokálne bez Dockera.

## Spec a plán
- Spec a plán úlohy sú v specs/ (pravidlá v specs/README.md). Spec je zdroj pravdy.
- Keď kód alebo zadanie odporuje spec, zastav sa a opýtaj sa. Spec nemeň bez súhlasu.

## Čo nerobiť
- Pri nejednoznačnom zadaní nehádaj: napíš svoj výklad a opýtaj sa pred implementáciou.
- Neumlčuj varovania cez #pragma ani [SuppressMessage].

## Príkazy
- Build: dotnet build
- Testy: dotnet test (bez Dockera, integračné nad SQLite)
- Jeden test: dotnet test --filter Duplicate_email_returns_409
- Formát: dotnet format --verify-no-changes
- Migrácia: dotnet ef migrations add <Nazov> --project src/UsersApi.Infrastructure --startup-project src/UsersApi.Api

## Nikdy
- Nečítaj ani nevypisuj appsettings.Development.json, .env ani user-secrets.
- Nepridávaj NuGet balíčky bez súhlasu.
- Neupravuj migrácie, čo už sú na main. Zmena modelu = nová migrácia.
- Nemaž ani neoslabuj existujúce testy, aby prešli.
- Nepushuj. Push a PR robí človek.
