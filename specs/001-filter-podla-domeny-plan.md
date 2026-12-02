# Plán: Filter používateľov podľa emailovej domény

Spec: `specs/001-filter-podla-domeny.md`

Nová integračná trieda `tests/UsersApi.IntegrationTests/Users/ListUsersByDomainTests.cs` dedí z `ApiTestBase` a používateľov s konkrétnymi emailmi zakladá cez `SeedUsersAsync`. Unit testy pribudnú do `UserServiceTests`, existujúce testy sa nemenia. `IUserRepository.ListAsync` dostane parameter `string? domain`; žiadny existujúci test ho nevolá priamo, `FakeUserRepository` sa upraví spolu s `UserRepository`.

- [ ] 1. `GET /v1/users?domain=example.test` vráti len používateľov s emailom končiacim na `@example.test`, zoradených podľa id, s počtom len vyfiltrovaných; bez parametra sa nič nemení.
  - Kritériá: K1, K2, K4, K5, K9, K10
  - Test: `UsersApi.IntegrationTests`, `ListUsersByDomainTests`: `Domain_filter_returns_only_users_in_that_domain_with_filtered_total_count`, `Domain_filter_does_not_match_subdomain_or_longer_domain`, `Unknown_domain_returns_empty_page`. Všetky volajú `ReaderClient()`. Pred implementáciou padajú, lebo parameter `domain` sa ignoruje a vráti sa celý zoznam.
  - Súbory: `UsersController.cs` (`[FromQuery] string? domain = null` v `List`), `UserService.cs` (`ListAsync` odovzdá doménu), `IUserRepository.cs`, `UserRepository.cs` (`Where(u => u.Email.EndsWith("@" + domain))` pred `CountAsync` aj pred stránkovaním), `FakeUserRepository.cs`, nový `ListUsersByDomainTests.cs`
  - Hotovo: tri nové testy zelené, `ListUsersTests` zelené bez zmeny, `dotnet test` prejde.

- [ ] 2. Doména sa pred filtrom oreže a prevedie na malé písmená, takže `domain=%20Example.TEST%20` vráti to isté ako `domain=example.test`.
  - Kritériá: K3
  - Test: `UsersApi.UnitTests`, `UserServiceTests.List_trims_and_lowercases_domain` a `UsersApi.IntegrationTests`, `ListUsersByDomainTests.Domain_filter_ignores_case_and_surrounding_spaces`. Pred implementáciou padajú, lebo sa filtruje presne zadaným textom.
  - Súbory: `UserService.cs`, `UserServiceTests.cs`, `ListUsersByDomainTests.cs`
  - Hotovo: nové testy zelené, `dotnet test` prejde.

- [ ] 3. Doména s inými znakmi ako a-z, 0-9, bodka a pomlčka vráti 400 s chybou v poli `domain`, spolu s prípadnými chybami stránkovania. Prázdna doména filter vypne.
  - Kritériá: K6, K7, K8
  - Test: `UsersApi.UnitTests`, `UserServiceTests.List_rejects_invalid_domain` (Theory: `"@example.test"`, `"exa%mple.test"`, `"exa_mple.test"`, `"exa mple.test"`) a `UserServiceTests.List_reports_domain_and_paging_errors_together`; `UsersApi.IntegrationTests`, `ListUsersByDomainTests.Invalid_domain_returns_400_naming_the_field`. Pred implementáciou padajú, lebo sa vráti 200. Navyše `UserServiceTests.List_treats_empty_domain_as_no_filter` (Theory: `""`, `"   "`) a `ListUsersByDomainTests.Empty_domain_behaves_like_no_filter`: strážia, aby validácia prázdnu hodnotu neodmietla, pred implementáciou môžu byť zelené.
  - Súbory: `UserService.cs` (kontrola v tom istom slovníku `errors` ako `page` a `pageSize`), `UserServiceTests.cs`, `ListUsersByDomainTests.cs`
  - Hotovo: nové testy zelené, `Invalid_paging_returns_400_naming_the_field` zelený bez zmeny, `dotnet test` prejde.

## Rozhodnutia

## Odchýlky od plánu
