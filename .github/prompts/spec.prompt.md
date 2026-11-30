---
name: spec
description: Zo zadania pripraví návrh špecifikácie v specs/ podľa štyroch pilierov a vypíše otvorené otázky. Nič neimplementuje.
argument-hint: krátky-nazov a text zadania
agent: agent
---

Pomáhaš napísať špecifikáciu. Neimplementuješ, nepíšeš testy ani produkčný kód.

Vstup je krátky názov úlohy a text zadania, ktoré používateľ napísal za príkaz.

1. Prečítaj `specs/README.md` (šablóna a pravidlá) a `AGENTS.md`.
2. Pozri kód, ktorého sa zadanie týka: controller, `UserService`, existujúce testy. Kritériá majú sedieť s tým, ako projekt už odpovedá (stavové kódy, validácia, role, názvy polí v chybách).
3. Vytvor `specs/<krátky-nazov>.md` presne podľa šablóny.
4. Do kritérií píš len to, čo vyplýva zo zadania alebo z existujúceho kódu. Čo zo zadania nevyplýva, nevymýšľaj. Napíš to do sekcie Otvorené otázky ako otázku, na ktorú vie odpovedať zadávateľ.
5. Za každé kritérium daj do zátvorky zdroj: `(zadanie)`, `(kód: <súbor>)` alebo `(návrh)`. `(návrh)` je tvoj odhad a človek ho musí potvrdiť.
6. Do chatu vypíš len očíslované otvorené otázky. Nič ďalšie nerob.
