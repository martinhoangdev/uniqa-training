# Spec: Filter používateľov podľa emailovej domény

## Zámer
Admin potrebuje zistiť, ktorí používatelia majú email v konkrétnej doméne, napríklad pred zmenou domény partnerskej firmy. Dnes `GET /v1/users` vie len stránkovať, takže musí prejsť všetky stránky a filtrovať ručne.

## Akceptačné kritériá
- K1: `GET /v1/users?domain=example.test` vráti len používateľov, ktorých email končí na `@example.test`, zoradených podľa id a stránkovaných ako doteraz (`page`, `pageSize`). (zadanie, kód: `UserRepository.ListAsync`)
- K2: `totalCount` pri filtri počíta len používateľov v doméne, nie všetkých. (zadanie)
- K3: Doména sa porovnáva bez ohľadu na veľkosť písmen a okolité medzery: `domain=%20Example.TEST%20` vráti to isté ako `domain=example.test`. (kód: `UserService.Normalize` ukladá email orezaný a malými písmenami)
- K4: Len presná zhoda domény: `domain=example.test` nevráti `a@sub.example.test` ani `a@myexample.test`. (zadanie)
- K5: Doména, ktorú nemá žiadny používateľ, vráti 200 s prázdnym `items` a `totalCount` 0. (kód: `ListUsersTests.Page_beyond_the_last_returns_empty_items_with_total_count`)
- K6: Hodnota s iným znakom ako písmená a-z, číslice, bodka a pomlčka (napríklad `@`, `%`, `_`, medzera vo vnútri) vráti 400 s chybou v poli `domain`. Kontroluje sa až po orezaní a prevode na malé písmená z K3. (zadanie)
- K7: Prázdna hodnota (`domain=` alebo len medzery) sa správa ako bez parametra, nie ako chyba. (kód: ASP.NET Core väzba prevedie prázdny reťazec na `null`, služba to robí rovnako)
- K8: Neplatná doména a neplatné stránkovanie naraz vrátia 400 s chybami v oboch poliach. (kód: `UserService.ListAsync` zbiera chyby do jedného slovníka)
- K9: Bez parametra `domain` sa endpoint správa ako doteraz. Existujúce testy v `ListUsersTests` prejdú bez zmeny. (kód: `ListUsersTests.cs`)
- K10: Filter smie použiť každý, kto smie čítať zoznam, teda rovnaká politika `UsersRead` ako dnes. (kód: `UsersController.cs`)

## Obmedzenia
- Rozhranie: query parameter `domain` na existujúcom `GET /v1/users`. Nový endpoint nevzniká.
- Tvar odpovede `UserPageResponse` sa nemení.
- Validácia patrí do `UserService`, controller len odovzdá hodnotu (`AGENTS.md`, Konvencie).
- Filter aj počet sa robia v databáze cez repository, nie v pamäti (`AGENTS.md`). `FakeUserRepository` v unit testoch sa správa rovnako ako `UserRepository`.
- Bez zmeny DB schémy, bez migrácie, bez nového NuGet balíčka.
- Existujúce testy sa nemenia.

## Mimo rozsahu
- Subdomény a zástupné znaky (`*.example.test`).
- Viac domén naraz.
- Kombinácia s inými filtrami, napríklad podľa roly.
- Vyhľadávanie podľa časti emailu alebo mena.
- Medzinárodné domény (IDN, punycode).

## Otvorené otázky
