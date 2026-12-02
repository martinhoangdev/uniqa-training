# ServiceHealthMcp: starter MCP servera (Deň 3)

MCP server s jedným read-only toolom `get_service_health`. Je to šablóna, nie hotové riešenie: volá `/health/{service}`, ktorý `UsersApi` nemá. Úlohou je upraviť ho na vlastný endpoint (zadanie v `workshopy.md`, workshop 3).

Projekt nie je v `UsersApi.sln`, `dotnet build` a `dotnet test` v koreni ho nebuildia.

## Build

```
dotnet build tools/ServiceHealthMcp -c Release
```

Klient spúšťa hotovú DLL `tools/ServiceHealthMcp/bin/Release/net9.0/ServiceHealthMcp.dll`. Po zmene kódu server v klientovi zastav, zbuildi a znova spusti. Na Windows bežiaci server drží DLL zamknutú a build bez zastavenia zlyhá.

## Konfigurácia

- `HEALTH_BASE_URL`: adresa služby, predvolene `http://localhost:8080`.
- Tokeny a adresy patria do premenných prostredia, nie do kódu.

## Pasce

- Server komunikuje cez stdin a stdout. Nič nepíš na štandardný výstup (`Console.WriteLine`), logy idú na stderr.
- Chybu vráť ako čitateľný text, nie výnimkou.
- Výstup toolu drž krátky, celý JSON zbytočne plní kontext.
