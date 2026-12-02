---
name: plan-zo-spec
description: Zo schválenej špecifikácie pripraví plán po vertikálnych rezoch do specs/<NNN>-<nazov>-plan.md. Kód nemení.
argument-hint: cesta k spec, napríklad specs/001-dostupnost-emailu.md
disable-model-invocation: true
---

Pripravuješ plán implementácie. Kód nemeníš.

1. Prečítaj spec, ktorú používateľ uviedol, `specs/README.md` a `AGENTS.md`.
2. Ak má spec neprázdne Otvorené otázky alebo kritérium označené `(návrh)`, zastav sa a vypíš ich. Plán nerob.
3. Preskúmaj kód, ktorého sa zmena týka: controller, `UserService`, `IUserRepository` a jeho implementácie vrátane `FakeUserRepository`, existujúce testy.
4. Vytvor plán vedľa spec s rovnakým názvom a príponou `-plan`: zo `specs/001-dostupnost-emailu.md` vznikne `specs/001-dostupnost-emailu-plan.md`. Číslo nemeň. Plán má 3 až 6 krokov.
5. Každý krok je vertikálny rez: jedno alebo dve kritériá cez všetky vrstvy, ktoré treba, s vlastným testom. Nie "najprv všetky testy" a nie "najprv celá repository vrstva".
6. Prvý krok je najmenší rez, ktorý sa dá spustiť a otestovať.
7. Formát kroku:

```markdown
- [ ] 1. <Čo bude po kroku platiť, jednou vetou.>
  - Kritériá: K1
  - Test: <projekt, trieda a názov testu>. Pred implementáciou padá.
  - Súbory: <ktoré súbory sa zmenia>
  - Hotovo: <ako to overím>
```

8. Pod kroky pridaj prázdne sekcie `## Rozhodnutia` a `## Odchýlky od plánu`.
9. Do chatu vypíš kroky, každý jednou vetou. Nič neimplementuj.
