# Špecifikácie a plány

Každá úloha má v tomto priečinku dva súbory:

| Súbor | Obsah | Kto ho píše |
|---|---|---|
| `specs/<NNN>-<nazov>.md` | Špecifikácia: zámer, akceptačné kritériá, obmedzenia, mimo rozsahu | Človek. Agent smie pripraviť návrh cez `/spec`. |
| `specs/<NNN>-<nazov>-plan.md` | Plán po vertikálnych rezoch, vzniká až zo schválenej spec | Agent cez `/plan-zo-spec`, človek ho skontroluje a opraví |

Spec je zdroj pravdy pre plán, testy aj popis PR. Keď sa počas práce zmení zadanie, najprv uprav spec, potom kód.

## Číslovanie

`NNN` je trojciferné poradové číslo: `001`, `002`... Nová spec dostane najvyššie číslo v `specs/` plus jedna. Plán má rovnaké číslo ako jeho spec. Výpis priečinka tak ukazuje, v akom poradí úlohy pribúdali.

Pridelené číslo sa nemení, ani keď sa spec neskôr upraví. Ak dve vetvy pridelia rovnaké číslo, pred merge prečísluj tú, ktorá sa merguje neskôr.

## Postup v Copilote

Príkazy `/spec`, `/plan-zo-spec`, `/testy-zo-spec` a `/krok` sú skills v `.github/skills/<názov>/SKILL.md`. Majú `disable-model-invocation: true`, takže ich spúšťa len človek cez `/` v chate, agent si ich sám nenačíta. Text za príkazom dostane skill ako vstup.

1. `/spec <nazov> <text zadania>`: agent pridelí číslo, pripraví návrh spec a vypíše otvorené otázky.
2. Otvorené otázky polož zadávateľovi. Odpovede a úpravy spec dopíš sám. Kritérium označené `(návrh)` po potvrdení zadávateľom označ `(PO)`, inak ho zmaž.
3. `/plan-zo-spec specs/<NNN>-<nazov>.md`: agent pripraví plán. Prečítaj ho a oprav.
4. `/testy-zo-spec specs/<NNN>-<nazov>.md`: agent napíše červené testy pre všetky kritériá, produkčný kód nepíše. Over, že padajú zo správneho dôvodu, a commitni ich.
5. `/krok specs/<NNN>-<nazov>-plan.md`: agent spustí test kroku, a ak ešte neexistuje, napíše ho. Zastaví sa. Commitni test.
6. Povedz "pokračuj": agent doplní kód, spustí testy, odškrtne krok a zastaví sa. Commitni.
7. Kroky 5 a 6 opakuj, kým nie je plán odškrtnutý. Pri dlhej konverzácii začni nový chat, stav je v pláne.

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
