# Spec: Blokované emailové domény

## Zámer
Ľudia si zakladajú účty s jednorazovými emailami, na ktoré sa nedá dovolať ani poslať pozvánku. Nový email z domény na zozname nechceme prijať. Zoznam sa mení častejšie ako kód, preto je v konfigurácii.

## Akceptačné kritériá
- K1: `POST /v1/users` s emailom z blokovanej domény vráti 400 s chybou pri poli `email` a nikoho nevytvorí. (zadanie)
- K2: Blokovaná doména blokuje aj svoje subdomény: pri `burner.test` je zakázaný aj `mail.burner.test`. Doména, ktorá sa len podobá, nie je blokovaná: `notburner.test` aj `burner.test.example.test` sú povolené. (PO)
- K3: Na veľkosti písmen nezáleží, ani v emaili, ani v konfigurácii. (PO)
- K4: `PUT /v1/users/{id}` so zmenou emailu na blokovanú doménu vráti 400 a nič sa nezmení. (PO)
- K5: Používateľ, ktorý už má email z blokovanej domény, si smie upraviť meno, keď email nemení. Rovnaký email v inom tvare (veľké písmená, medzery) nie je zmena. (PO)
- K6: Takýto používateľ nesmie email zmeniť na inú blokovanú doménu. (PO)
- K7: Keď konfigurácia zoznam nemá alebo je prázdny, nič sa neblokuje a aplikácia normálne štartuje. (PO)

## Obmedzenia
- Zoznam je v konfigurácii pod kľúčom `Users:BlockedEmailDomains`. V `appsettings.json` sú na začiatok `burner.test` a `trash-mail.test`. (zadanie)
- Pravidlo patrí do `UserService`, nie do controllera ani do atribútu na requeste.
- Existujúce testy sa nemenia. Kód, ktorý dnes vytvára `UserService` s tromi parametrami, musí fungovať ďalej.
- Žiadny nový NuGet balíček. Core nesmie závisieť od ASP.NET Core ani od konfigurácie.

## Mimo rozsahu
- Správa zoznamu cez API alebo UI.
- Označenie, zablokovanie alebo zmazanie existujúcich používateľov s blokovanou doménou.
- Overenie, či doména naozaj existuje (DNS, MX záznamy).

## Otvorené otázky
