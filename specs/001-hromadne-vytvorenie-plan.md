# Plán: Hromadné vytvorenie používateľov

Spec: `specs/001-hromadne-vytvorenie.md`

- [x] 1. Platná dávka sa uloží naraz a vráti používateľov v poradí z requestu.
  - Kritériá: K1
  - Test: `UsersApi.UnitTests`, `CreateBatchTests.Valid_batch_creates_all_users_in_input_order`. Pred implementáciou padá na `NotImplementedException`.
  - Súbory: `UserService.cs`, `IUserRepository.cs` (`AddRangeAsync`), `UserRepository.cs`, `FakeUserRepository.cs`, `UsersController.cs`, `UserRequests.cs`, `UserResponse.cs`
  - Hotovo: unit test zelený, `POST /v1/users/batch` vráti 201.
- [x] 2. Neplatné záznamy: nič sa neuloží, všetky chyby s indexom naraz.
  - Kritériá: K2, K3
  - Test: `CreateBatchTests.Invalid_items_are_all_reported_by_index_and_nothing_is_created`. Pred implementáciou padá.
  - Súbory: `UserService.cs` (pravidlá jedného záznamu cez existujúci `Normalize`)
  - Hotovo: unit test zelený.
- [x] 3. Duplicita v dávke a email obsadený v databáze.
  - Kritériá: K4, K5
  - Test: `CreateBatchTests.Duplicate_in_batch_names_the_second_occurrence`, `Email_existing_in_database_is_a_conflict_and_nothing_is_created`. Pred implementáciou padajú.
  - Súbory: `UserService.cs`, `IUserRepository.cs` (`FindExistingEmailsAsync`), `UserRepository.cs`, `FakeUserRepository.cs`
  - Hotovo: unit testy zelené.
- [x] 4. Veľkosť dávky a prístup.
  - Kritériá: K6, K7
  - Test: `CreateBatchTests.Batch_must_have_1_to_100_users` (unit). `UsersApi.IntegrationTests`, `CreateBatchEndpointTests.Reader_is_forbidden`, `Missing_users_names_the_field`.
  - Súbory: `UserService.cs`, `UsersController.cs`, `UserRequests.cs`
  - Hotovo: unit aj integračné testy zelené, celá suita zelená.

## Rozhodnutia
- Formát jedného záznamu kontroluje ASP.NET (`[Required]`, `[EmailAddress]` z `CreateUserRequest`), normalizáciu, duplicity a limit 1 až 100 `UserService`. Dôvod: `CreateUserRequest` sa nekopíruje. Dôsledok: chyba formátu a duplicita sa nenahlásia v tej istej odpovedi, najprv príde chyba formátu. K3 platí v rámci jednej vrstvy.
- `FakeUserRepository` dostal dve nové metódy. Je to testovacia infraštruktúra, nie test, a bez nich by sa testy neskompilovali.
- Obsadené emaily sa vracajú v `detail` odpovede 409. Volajúci je admin a emaily sám poslal, nejde o únik údajov. Do logu sa nedávajú.
- Súbežný request, ktorý medzičasom obsadí email, chytí unikátny index v databáze. Odpoveď je 409 bez zoznamu emailov.

## Odchýlky od plánu
- Žiadne.
