# Špecifikácie a plány

Každá úloha má v tomto priečinku dva súbory:

| Súbor | Obsah | Kto ho píše |
|---|---|---|
| `specs/<nazov>.md` | Špecifikácia: zámer, akceptačné kritériá, obmedzenia, mimo rozsahu | Človek. Agent smie pripraviť návrh cez `/spec`. |
| `specs/<nazov>-plan.md` | Plán po vertikálnych rezoch, vzniká až zo schválenej spec | Agent cez `/plan-zo-spec`, človek ho skontroluje a opraví |

Spec je zdroj pravdy pre plán, testy aj popis PR. Keď sa počas práce zmení zadanie, najprv uprav spec, potom kód.

## Postup v Copilote

1. `/spec <nazov> <text zadania>`: agent pripraví návrh spec a vypíše otvorené otázky.
2. Otvorené otázky polož zadávateľovi. Odpovede a úpravy spec dopíš sám. Kritérium označené `(návrh)` po potvrdení zadávateľom označ `(PO)`, inak ho zmaž.
3. `/plan-zo-spec specs/<nazov>.md`: agent pripraví plán. Prečítaj ho a oprav.
4. `/krok specs/<nazov>-plan.md`: agent napíše padajúci test a zastaví sa. Commitni test.
5. Povedz "pokračuj": agent doplní kód, spustí testy, odškrtne krok a zastaví sa. Commitni.
6. Kroky 4 a 5 opakuj, kým nie je plán odškrtnutý. Pri dlhej konverzácii začni nový chat, stav je v pláne.

## Šablóna spec

```markdown
# Spec: <názov>

## Zámer
<Aký problém riešime a prečo. Problém, nie riešenie.>

## Akceptačné kritériá
- K1: <Overiteľné tvrdenie. Happy path.>
- K2: <Hlavný chybový stav.>
- K3: <Kto smie a kto nie.>

## Obmedzenia
- <Rozhranie, ktoré je dané: URL, tvar odpovede, konfigurácia.>
- <Čo sa nesmie zmeniť: existujúce API, schéma, správanie.>

## Mimo rozsahu
- <Čo výslovne teraz nerobíme.>

## Otvorené otázky
- <Čo zo zadania nevyplýva. Pred plánom musí byť prázdne.>
```

Kritériá číslujeme K1, K2... Plán a testy sa na ne odvolávajú.

Za kritériom je v zátvorke jeho zdroj: `(zadanie)`, `(kód: <súbor>)`, `(PO)` pre odpoveď zadávateľa, `(návrh)` pre odhad, ktorý ešte nikto nepotvrdil. V schválenej spec žiadny `(návrh)` neostáva.
