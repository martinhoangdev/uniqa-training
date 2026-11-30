# Plán: Blokované emailové domény

Spec: `specs/001-blokovane-domeny.md`

- [x] 1. Vytvorenie s emailom z blokovanej domény vráti chybu pri poli `email`.
  - Kritériá: K1, K3
  - Test: `UsersApi.UnitTests`, `BlockedEmailDomainTests.Create_with_blocked_domain_is_invalid` (aj veľké písmená v emaili a v zozname). Pred implementáciou padá.
  - Súbory: `EmailDomainPolicy.cs` (nový), `UserService.cs`
  - Hotovo: unit test zelený, existujúce testy `UserServiceTests` zelené bez zmeny.
- [x] 2. Subdoména je blokovaná, podobná doména nie.
  - Kritériá: K2
  - Test: `BlockedEmailDomainTests.Subdomain_is_blocked`, `Domain_that_only_resembles_a_blocked_one_is_allowed`. Pred implementáciou padajú.
  - Súbory: `EmailDomainPolicy.cs`
  - Hotovo: unit testy zelené.
- [x] 3. Úprava: nový email z blokovanej domény je zakázaný, nezmenený email je povolený.
  - Kritériá: K4, K5, K6
  - Test: `BlockedEmailDomainTests.Update_to_blocked_domain_is_invalid`, `Existing_blocked_email_can_be_kept_in_other_case`, `Move_to_another_blocked_domain_is_invalid`. Pred implementáciou padajú.
  - Súbory: `UserService.cs`
  - Hotovo: unit testy zelené.
- [x] 4. Zoznam z konfigurácie, bez zoznamu sa nič neblokuje.
  - Kritériá: K7, obmedzenie s kľúčom `Users:BlockedEmailDomains`
  - Test: `BlockedEmailDomainTests.Without_a_list_nothing_is_blocked` (unit). `UsersApi.IntegrationTests`, `BlockedEmailDomainEndpointTests.Domain_from_appsettings_is_blocked` overí napojenie konfigurácie.
  - Súbory: `Program.cs`, `appsettings.json`
  - Hotovo: unit aj integračný test zelený.

## Rozhodnutia
- `EmailDomainPolicy` je v Core ako obyčajná trieda so zoznamom v konštruktore, nie `IOptions`. Dôvod: Core nemá balíček `Microsoft.Extensions.Options` a nový balíček spec nepovoľuje.
- `UserService` dostal politiku ako voliteľný štvrtý parameter s predvolenou hodnotou "nič neblokuje". Dôvod: povinný parameter by rozbil `UserServiceTests` a skryté testy Dňa 1, ktoré `UserService` vytvárajú s tromi parametrami.
- Pri úprave sa porovnáva normalizovaný email s uloženým. Dôvod: K5, inak by ` OLD@Burner.test ` vyzeral ako zmena.

## Odchýlky od plánu
- Žiadne.
