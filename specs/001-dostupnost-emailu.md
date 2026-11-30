# Spec: Dostupnosť emailu

## Zámer
Admin vo formulári na vytvorenie alebo úpravu používateľa zistí až po odoslaní, že email je obsadený. Formulár má dostupnosť ukázať hneď pri písaní, preto potrebuje endpoint, ktorý ju overí bez vytvorenia používateľa.

## Akceptačné kritériá
- K1: `GET /v1/users/email-availability?email=<email>` vráti 200 a `{ "email": "<normalizovaný email>", "available": true }`, keď email nikto nemá. (zadanie)
- K2: Email sa normalizuje rovnako ako pri vytvorení: trim a malé písmená. ` ANNA@Example.test ` je obsadený, keď existuje `anna@example.test`, a v odpovedi je `anna@example.test`. (PO)
- K3: Neplatný alebo chýbajúci email vráti 400 s chybou pri poli `email`, podľa rovnakých pravidiel ako pri vytvorení. (PO, kód: UserService.Normalize)
- K4: S parametrom `excludeId` sa email tohto používateľa počíta ako voľný. Email iného používateľa ostáva obsadený. (PO)
- K5: Neexistujúci `excludeId` vráti 404. (PO)
- K6: Endpoint smie volať len admin (politika `users.write`). Čitateľ dostane 403. (PO)

## Obmedzenia
- URL a tvar odpovede sú dané zadaním, formulár ich už používa.
- Existujúce endpointy a ich správanie sa nemenia.
- Žiadny nový NuGet balíček, žiadna zmena schémy.
- Email sa neloguje (`AGENTS.md`).

## Mimo rozsahu
- Rate limiting endpointu.
- Návrhy alternatívnych emailov.
- Kontrola, či emailová schránka naozaj existuje.

## Otvorené otázky
