# ServiceHealthMcp: starter MCP servera (Deň 3)

MCP server s jedným read-only toolom `get_service_health` nad `GET /health` lokálne spusteného `UsersApi`. Referenčné riešenie záložného variantu workshopu 3 (`workshopy.md`). Šablóna, z ktorej vzniklo, je na vetve `den3-start`.

Pred použitím spusti API: `dotnet run --project src/UsersApi.Api`.

Projekt nie je v `UsersApi.sln`, `dotnet build` a `dotnet test` v koreni ho nebuildia.

## Build

```
dotnet build tools/ServiceHealthMcp -c Release
```

Klient spúšťa hotovú DLL `tools/ServiceHealthMcp/bin/Release/net9.0/ServiceHealthMcp.dll`. Po zmene kódu treba znova zbuildiť a server v klientovi reštartovať.

## Konfigurácia

- `HEALTH_BASE_URL`: adresa služby, predvolene `http://localhost:8080`.
- Tokeny a adresy patria do premenných prostredia, nie do kódu.

## Pasce

- Server komunikuje cez stdin a stdout. Nič nepíš na štandardný výstup (`Console.WriteLine`), logy idú na stderr.
- Chybu vráť ako čitateľný text, nie výnimkou.
- Výstup toolu drž krátky, celý JSON zbytočne plní kontext.
