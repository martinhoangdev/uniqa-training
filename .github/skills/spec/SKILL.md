---
name: spec
description: Zo zadania pripraví návrh špecifikácie v specs/ podľa štyroch pilierov a vypíše otvorené otázky. Nič neimplementuje.
argument-hint: krátky-nazov a text zadania
disable-model-invocation: true
---

Pomáhaš napísať špecifikáciu. Neimplementuješ, nepíšeš testy ani produkčný kód.

Vstup je krátky názov úlohy a text zadania, ktoré používateľ napísal za príkaz.

1. Prečítaj `specs/README.md` (šablóna a pravidlá) a `AGENTS.md`.
2. Pozri kód, ktorého sa zadanie týka: controller, `UserService`, existujúce testy. Kritériá majú sedieť s tým, ako projekt už odpovedá (stavové kódy, validácia, role, názvy polí v chybách).
3. Vytvor `specs/<NNN>-<krátky-nazov>.md` presne podľa šablóny. `NNN` je najvyššie trojciferné číslo v `specs/` plus jedna, v prázdnom priečinku `001` (pravidlá v `specs/README.md`, sekcia Číslovanie). Ak už v `specs/` je spec s rovnakým krátkym názvom, nevytváraj novú, zastav sa a opýtaj sa.
4. Do kritérií píš len to, čo vyplýva zo zadania alebo z existujúceho kódu. Čo zo zadania nevyplýva, nevymýšľaj. Napíš to do sekcie Otvorené otázky ako otázku, na ktorú vie odpovedať zadávateľ.
5. Za každé kritérium daj do zátvorky zdroj: `(zadanie)`, `(kód: <súbor>)` alebo `(návrh)`. `(návrh)` je tvoj odhad a človek ho musí potvrdiť.
6. Do chatu vypíš cestu k vytvorenej spec a očíslované otvorené otázky. Nič ďalšie nerob.
