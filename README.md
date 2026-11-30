# dev-ai-training

Cvičné repo pre workshop AI-assisted vývoja: REST API pre správu používateľov (.NET 9, EF Core, SQLite).
Nepotrebuje Docker ani databázový server, stačí .NET 9 SDK.

## Testy

```
dotnet test
```

Integračné testy si vytvoria vlastné SQLite databázy v dočasnom priečinku a po behu ich zmažú.

## Spustenie API

```
dotnet run --project src/UsersApi.Api
```

- API beží na http://localhost:8080, interaktívna dokumentácia je na http://localhost:8080/scalar.
- Pri prvom štarte vznikne databáza `src/UsersApi.Api/usersapi.db` s 25 fiktívnymi používateľmi. Na reset ju zmaž.
- Health check: http://localhost:8080/health (bez tokenu).

## Token na volanie API

Lokálny token vydá `dotnet user-jwts` zo .NET SDK, Keycloak ani iný identity provider netreba.

```
cd src/UsersApi.Api
dotnet user-jwts create --audience users-api --claim roles=admin --output token
dotnet user-jwts create --audience users-api --claim roles=user --output token
```

- `admin` smie čítať aj zapisovať, `user` len čítať.
- Token vlož v Scalare do Authentication ako Bearer token, alebo ho pošli v hlavičke `Authorization: Bearer <token>`.
- Podpisový kľúč sa pri prvom `create` uloží do user secrets vo vašom profile, nie do repa.

## Databáza

- SQLite súbor, migrácie v `src/UsersApi.Infrastructure/Migrations`.
- Nová migrácia: `dotnet tool restore` a potom `dotnet ef migrations add <Nazov> --project src/UsersApi.Infrastructure --startup-project src/UsersApi.Api`.
- SQLite nepozná dátumový typ. `DateTimeOffset` sa ukladá ako UTC ticky, dá sa podľa neho filtrovať aj triediť a vracia sa v UTC.

## Štruktúra

| Projekt | Obsah |
|---|---|
| `src/UsersApi.Api` | Controllery, autentifikácia, OpenAPI |
| `src/UsersApi.Core` | Doména a biznis pravidlá (`UserService`), bez EF Core a ASP.NET Core |
| `src/UsersApi.Infrastructure` | EF Core, `AppDbContext`, repository, migrácie |
| `tests/UsersApi.UnitTests` | Unit testy `UserService` |
| `tests/UsersApi.IntegrationTests` | HTTP testy celého API nad SQLite |
