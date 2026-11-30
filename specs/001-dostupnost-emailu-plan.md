# Plán: Dostupnosť emailu

Spec: `specs/001-dostupnost-emailu.md`

- [x] 1. Endpoint vráti dostupnosť pre voľný a obsadený email vrátane normalizácie.
  - Kritériá: K1, K2
  - Test: `UsersApi.UnitTests`, `EmailAvailabilityTests.Unused_email_is_available_and_normalized`, `Taken_email_in_other_case_is_not_available`. Pred implementáciou padajú na `NotImplementedException`.
  - Súbory: `UserService.cs`, `EmailAvailability.cs`, `UsersController.cs`, `UserResponse.cs`
  - Hotovo: unit testy zelené, `GET /v1/users/email-availability?email=anna@example.test` vráti 200.
- [x] 2. Neplatný a chýbajúci email vráti chybu pri poli `email`.
  - Kritériá: K3
  - Test: `EmailAvailabilityTests.Invalid_or_missing_email_is_invalid`. Pred implementáciou padá.
  - Súbory: `UserService.cs` (validácia emailu vytiahnutá z `Normalize`, aby platili rovnaké pravidlá)
  - Hotovo: unit test zelený, existujúce testy vytvorenia a úpravy zelené.
- [x] 3. `excludeId` vynechá vlastný email, neznáme Id vráti NotFound.
  - Kritériá: K4, K5
  - Test: `EmailAvailabilityTests.Own_email_is_available_when_excluded`, `Email_of_another_user_stays_taken_with_exclusion`, `Unknown_excluded_user_is_not_found`. Pred implementáciou padajú.
  - Súbory: `UserService.cs`, `UsersController.cs`
  - Hotovo: unit testy zelené.
- [x] 4. Len admin smie volať endpoint.
  - Kritériá: K6
  - Test: `UsersApi.IntegrationTests`, `EmailAvailabilityEndpointTests.Reader_is_forbidden`. Pred implementáciou padá.
  - Súbory: `UsersController.cs` (atribút `Authorize` s politikou `users.write`)
  - Hotovo: integračný test zelený.

## Rozhodnutia
- Validácia emailu je vytiahnutá z `Normalize` do `NormalizeEmail`. Dôvod: K3 chce rovnaké pravidlá ako vytvorenie, kópia by sa časom rozišla.
- Pri neznámom `excludeId` sa dostupnosť nepočíta, vráti sa hneď NotFound. Dôvod: K5.

## Odchýlky od plánu
- Žiadne.
