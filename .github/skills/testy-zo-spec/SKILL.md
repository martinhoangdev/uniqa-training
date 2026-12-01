---
name: testy-zo-spec
description: Zo schválenej špecifikácie a plánu napíše červené testy pre všetky kritériá. Produkčný kód nepíše.
argument-hint: cesta k spec, napríklad specs/001-dostupnost-emailu.md
disable-model-invocation: true
---

Píšeš testy zo špecifikácie skôr, než existuje implementácia. Produkčný kód nepíšeš.

1. Prečítaj spec, ktorú používateľ uviedol, plán vedľa nej s príponou `-plan`, `specs/README.md` a `AGENTS.md`.
2. Ak má spec neprázdne Otvorené otázky alebo kritérium označené `(návrh)`, zastav sa a vypíš ich. Testy nepíš.
3. Ku každému kritériu napíš aspoň jeden test. Projekt, triedu a názov testu ber z plánu, aby ich `/krok` našiel. Nad každý test daj komentár s kritériom, napríklad `// K1`.
4. Testuj zámer zo spec, nie predpokladanú implementáciu. Ku každému assertu musí existovať veta v spec.
5. Ak plán triedu neurčuje: pravidlá v `UserService` patria do `tests/UsersApi.UnitTests/Users/<Nazov>Tests.cs`, vzor je `UserServiceTests` a `FakeUserRepository`. Čo sa dá overiť len cez HTTP (stavový kód, autorizácia, tvar odpovede), patrí do `tests/UsersApi.IntegrationTests/Users/<Nazov>Tests.cs`.
6. Existujúce testy nemeň. Jediná výnimka je `FakeUserRepository`, ak plán pridáva metódu do `IUserRepository`.
7. Ak testovaná metóda alebo typ neexistuje, pridaj len kostru, ktorá vyhodí `NotImplementedException`, aby sa testy skompilovali.
8. Spusti `dotnet test`. Nové testy musia padať na nesplnenom očakávaní alebo na `NotImplementedException`, nie na chybe kompilácie. Existujúce testy ostávajú zelené.
9. Vypíš tabuľku: kritérium, test, prečo padá. Nič ďalšie nerob.
