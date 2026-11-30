# Spec: Export používateľov do CSV

## Zámer
Podpora potrebuje stiahnuť zoznam používateľov do CSV na offline analýzu.
Dnes to robia ručne cez databázu, čo je pomalé a chybové.

## Akceptačné kritériá
- K1: GET /v1/users/export vráti CSV so stĺpcami: id, email, created_at.
- K2: CSV má hlavičkový riadok.
- K3: created_at je v ISO 8601 v UTC (napríklad 2026-11-19T12:00:00Z).
- K4: Pri prázdnom zozname vráti CSV len s hlavičkou, nie chybu.
- K5: Prístup len pre rolu admin (politika users.write), inak 403.

## Obmedzenia
- Existujúce endpointy /v1/users sa nemenia, OpenAPI dokument (/openapi/v1.json) bez breaking change.
- Max 50 000 riadkov na jeden export (nad to 400 s vysvetlením).
- Žiadny nový NuGet balíček (napríklad CsvHelper), CSV zapíš vstavanými prostriedkami.

## Mimo rozsahu
- Export do Excelu a filtrovanie podľa dátumu (samostatná úloha).
- Stránkovanie exportu.

## Otvorené otázky
