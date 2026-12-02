---
name: ef-migracia
description: Použi pri každej zmene EF Core modelu alebo DbContextu, keď treba vytvoriť alebo upraviť migráciu databázy. Nepoužívaj na zmeny dát bez zmeny schémy.
---

# EF Core migrácia

## Postup
1. Over, že zmena modelu je v entite aj v konfigurácii (IEntityTypeConfiguration).
2. Vytvor migráciu: dotnet ef migrations add <PopisZmeny> --project src/UsersApi.Infrastructure --startup-project src/UsersApi.Api
3. Prečítaj vygenerovaný súbor migrácie celý, nie len názov.
4. Spusti testy: dotnet test

## Kontrolný zoznam
- [ ] Migrácia nemaže ani nepremenúva stĺpec. Ak áno, zastav sa a navrhni expand-contract.
- [ ] Nový stĺpec na existujúcej tabuľke je nullable alebo má predvolenú hodnotu.
- [ ] Down() vracia zmenu bez straty dát, alebo je v PR napísané, prečo to nejde.
- [ ] Neupravuješ migráciu, ktorá už je na main.
- [ ] Do popisu PR napíš, či je zmena one-way alebo two-way door.

## Nikdy
- Nespúšťaj dotnet ef database update proti inému prostrediu ako lokálnemu.
