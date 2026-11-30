# Plán: Export používateľov do CSV

Spec: `specs/001-export-csv.md`

- [x] 1. GET /v1/users/export vráti CSV s hlavičkou a stĺpcom id.
  - Kritériá: K1, K2
  - Test: `UsersApi.UnitTests`, `UsersCsvTests.Csv_starts_with_header_and_has_a_row_per_user`. Pred implementáciou padá na `NotImplementedException`.
  - Súbory: `UsersController.cs`, `UserService.cs`, `IUserRepository.cs`, `UserRepository.cs`, `FakeUserRepository.cs`, `UsersCsv.cs`
  - Hotovo: test zelený, endpoint sa dá zavolať.
- [x] 2. Stĺpce email a created_at, created_at v ISO 8601 UTC.
  - Kritériá: K1, K3
  - Test: `UsersCsvTests.Created_at_is_utc_iso_8601_in_any_culture` (aj so slovenskou kultúrou a s časom uloženým s posunom +01:00).
  - Súbory: `UsersCsv.cs`
  - Hotovo: test na formát dátumu zelený aj pri slovenskej kultúre.
- [x] 3. Prázdny zoznam vráti len hlavičku.
  - Kritériá: K4
  - Test: `UsersCsvTests.Empty_list_gives_only_the_header`
  - Súbory: žiadne, test prešiel hneď. Zapísané v Odchýlkach.
  - Hotovo: test zelený.
- [x] 4. Prístup len s politikou users.write, inak 403.
  - Kritériá: K5
  - Test: `UsersApi.IntegrationTests`, `ExportEndpointTests.Reader_is_forbidden`.
  - Súbory: `UsersController.cs`
  - Hotovo: integračný test zelený.
- [x] 5. Limit 50 000 riadkov, nad to 400 s vysvetlením.
  - Kritériá: obmedzenie o limite
  - Test: `ExportTests.More_than_50000_users_is_invalid`, `Exactly_50000_users_are_exported` (unit, fake repository).
  - Súbory: `UserService.cs`
  - Hotovo: testy zelené.
- [x] 6. OpenAPI dokument obsahuje novú cestu, existujúce cesty ostali, krátke zhrnutie do PR popisu.
  - Kritériá: obmedzenie o OpenAPI
  - Test: existujúci `OpenApiTests` zelený bez zmeny.
  - Hotovo: celá suita zelená, PR popis má zhrnutie čo a prečo.

## Rozhodnutia
- Riadky sú zoradené podľa id. Spec poradie neurčuje, zoradenie dáva rovnaký výstup pri dvoch exportoch za sebou. Otázka na PO pri review.
- Limit sa zisťuje načítaním 50 001 riadkov, nie `COUNT` celej tabuľky a potom druhým dotazom. Dôvod: jeden dotaz a žiadna medzera medzi počítaním a čítaním.
- `UsersCsv` je v Core, lebo unit testy vidia len Core. Nemá žiadnu závislosť na ASP.NET.
- Emaily sa neescapujú: sú to validované adresy bez čiarok a úvodzoviek. Keby pribudol stĺpec name, escapovanie treba doplniť.

## Odchýlky od plánu
- Krok 3: test prázdneho zoznamu prešiel bez zmeny kódu, prázdny zoznam vyriešil už krok 1. Test ostáva ako poistka.
