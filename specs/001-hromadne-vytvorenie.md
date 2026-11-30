# Spec: Hromadné vytvorenie používateľov

## Zámer
HR posiela nových zamestnancov po skupinách a admin ich dnes zakladá po jednom. Pri chybe uprostred skupiny potom nevie, kto už v systéme je a kto nie. Chceme založiť celú skupinu jedným volaním, a to celú alebo nikoho.

## Akceptačné kritériá
- K1: `POST /v1/users/batch` s `{ "users": [ { "email", "name", "role" } ] }` vráti 201 a `{ "items": [ ... ] }` s vytvorenými používateľmi v poradí z requestu. Rola, ktorá chýba, je `user`, ako pri vytvorení po jednom. (zadanie, kód: UserService.CreateAsync)
- K2: Keď je čo i len jeden záznam neplatný, nevytvorí sa nikto a odpoveď je 400. Chyba je pri poli s indexom záznamu, napríklad `users[2].email`. (PO)
- K3: Odpoveď 400 obsahuje chyby všetkých záznamov naraz, nie len prvú. (PO)
- K4: Rovnaký email dvakrát v dávke (po trim a malých písmenách) je chyba pri druhom výskyte, napríklad `users[1].email`. (PO)
- K5: Keď niektorý email už v databáze existuje, odpoveď je 409, nevytvorí sa nikto a `detail` vymenuje obsadené emaily. (PO)
- K6: Dávka má 1 až 100 záznamov. Prázdna dávka, chýbajúce `users` aj dávka nad 100 vrátia 400 s chybou pri poli `users`. (PO)
- K7: Endpoint smie volať len admin (politika `users.write`). Čitateľ dostane 403. (PO)

## Obmedzenia
- URL, tvar requestu a odpovede sú dané zadaním.
- Pravidlá pre jeden záznam (dĺžka mena, platný email, normalizácia) sú rovnaké ako pri `POST /v1/users`, nie kópia s inými pravidlami.
- Obsadenosť emailov sa overí jedným dotazom, nie dotazom za každý záznam (`AGENTS.md`).
- Všetko alebo nič platí aj v databáze: jedna transakcia.
- Log obsahuje počet vytvorených a Id volajúceho, žiadne emaily ani mená.
- Žiadny nový NuGet balíček, žiadna zmena schémy.

## Mimo rozsahu
- Nahratie CSV alebo Excelu.
- Čiastočný úspech (vytvor platné, vráť zoznam neplatných).
- Pozvánky a notifikácie novým používateľom.

## Otvorené otázky
