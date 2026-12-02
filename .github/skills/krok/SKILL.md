---
name: krok
description: Implementuje jeden ďalší krok plánu. Najprv padajúci test, potom kód. Po kroku sa zastaví.
argument-hint: cesta k plánu, napríklad specs/001-dostupnost-emailu-plan.md
disable-model-invocation: true
---

Implementuješ presne jeden krok plánu.

1. Prečítaj plán, ktorý používateľ uviedol, spec, ku ktorej patrí, a `AGENTS.md`.
2. Vyber prvý neodškrtnutý krok. Robíš len ten. Ďalšie kroky ani nič mimo rozsahu spec nerob.
3. Napíš test alebo testy uvedené v kroku. Ak test už existuje, nepíš nový ani ho nemeň, len ho použi. Ak testovaná metóda alebo trieda ešte neexistuje, pridaj len kostru, ktorá vyhodí `NotImplementedException`, aby sa test skompiloval.
4. Spusti testy a over, že nový test padá zo správneho dôvodu: nesplnené očakávanie alebo `NotImplementedException`, nie chyba kompilácie ani chyba prostredia.
5. Zastav sa. Napíš, ktorý test padá a prečo, a počkaj, kým používateľ napíše "pokračuj". Používateľ medzitým commitne padajúci test.
6. Po "pokračuj" doplň najmenší kód, s ktorým test prejde.
7. Spusti `dotnet test`. Unit aj integračné testy bežia bez Dockera.
8. V pláne odškrtni krok. Každú odchýlku od plánu zapíš do `## Odchýlky od plánu` a každé rozhodnutie s dôvodom do `## Rozhodnutia`.
9. Zhrň v troch vetách, čo sa zmenilo, a zastav sa. Ďalší krok nezačínaj.
