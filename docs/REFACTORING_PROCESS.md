# Dokumentácia refaktoringu

Tento dokument opisuje, ako bol legacy kód hry Snake rozdelený, vyčistený a pripravený na jednoduchšie testovanie a ďalší rozvoj. Slúži ako doplnok k `README.md`, aby bolo jasné, čo jednotlivé časti projektu robia a aký bol postup refaktoringu.

## 1. Východiskový stav

Pôvodný legacy kód bol konzolový Snake napísaný prevažne v jednej veľkej časti programu. Herné pravidlá, vstup z klávesnice, vykresľovanie do konzoly, časovanie, náhodné generovanie jedla a stav hry boli navzájom premiešané.

Najväčšie problémy pôvodného riešenia:

- jedna časť kódu mala príliš veľa zodpovedností,
- logika hry bola pevne naviazaná na `Console`, preto sa ťažko testovala,
- v kóde boli menej výstižné názvy a viacero implicitných pravidiel,
- smer pohybu a stav hry neboli vyjadrené typovo bezpečne,
- náhodné generovanie jedla nebolo možné jednoducho nahradiť v testoch,
- zmena jednej veci mohla ľahko ovplyvniť inú, nesúvisiacu časť programu.

Cieľom refaktoringu nebolo hru zbytočne prekomplikovať, ale rozumne oddeliť zodpovednosti a spraviť kód čitateľnejší, udržiavateľnejší a testovateľný.

## 2. Hlavný cieľ návrhu

Najdôležitejším cieľom bolo oddeliť doménovú logiku hry od GUI, respektíve od konzoly.

To znamená, že triedy v `SnakeGame.Core` nevedia nič o:

- `System.Console`,
- klávesnici,
- farbách v termináli,
- časovaní hernej slučky,
- čistení obrazovky.

Jadro hry rieši iba otázky typu:

- kde je had,
- kam sa má pohnúť,
- či narazil do steny alebo do seba,
- či zjedol jedlo,
- aké je skóre,
- či hra beží, skončila prehrou alebo výhrou.

Vďaka tomu sa dá jadro hry testovať samostatne bez spúšťania konzolového rozhrania.

## 3. Štruktúra projektu

```text
src/
  SnakeGame.Core/
    BoardSize.cs
    Direction.cs
    DirectionExtensions.cs
    GameSettings.cs
    GameSnapshot.cs
    GameStatus.cs
    IFoodPositionGenerator.cs
    Position.cs
    RandomFoodPositionGenerator.cs
    SnakeGame.cs

  SnakeGame.Console/
    ConsoleGameRunner.cs
    ConsoleInputReader.cs
    ConsoleRenderer.cs
    IConsoleRenderer.cs
    IInputReader.cs
    Program.cs

tests/
  SnakeGame.Core.Tests/
    SnakeGameTests.cs
```

## 4. Čo robia jednotlivé časti

### `SnakeGame.Core`

Toto je najdôležitejšia časť projektu. Obsahuje čistú hernú logiku bez závislosti od používateľského rozhrania.

#### `SnakeGame`

Hlavná doménová trieda. Drží aktuálny stav hry a poskytuje dve hlavné operácie:

- `TryChangeDirection(Direction requestedDirection)` — pokúsi sa zmeniť smer hada,
- `Tick()` — posunie hru o jeden krok dopredu.

Táto trieda rieši pohyb, rast hada, kolízie, skóre a ukončenie hry. Nevykresľuje nič do konzoly a nečíta vstup z klávesnice.

#### `Position`

Hodnotový typ reprezentujúci jednu bunku na hracej ploche. Namiesto samostatných premenných `x` a `y` sa v kóde používa jeden jasný pojem `Position`.

#### `Direction`

Enum reprezentujúci smer pohybu hada: `Up`, `Down`, `Left`, `Right`. Je čitateľnejší a bezpečnejší než používanie stringov alebo čísel.

#### `DirectionExtensions`

Obsahuje pomocné metódy pre smer, napríklad kontrolu, či je nový smer opačný voči aktuálnemu. Vďaka tomu nie je táto podmienka rozhádzaná po viacerých miestach.

#### `BoardSize`

Popisuje rozmery hracej plochy a vie overiť, či je pozícia vo vnútri hrateľnej oblasti. Tým sa pravidlá hraníc plochy držia na jednom mieste.

#### `GameSettings`

Obsahuje konfiguračné hodnoty hry, napríklad veľkosť plochy, počiatočnú dĺžku hada a dĺžku jedného herného kroku.

#### `GameSnapshot`

Nemenný pohľad na aktuálny stav hry. Konzolové UI dostane snapshot a podľa neho vykreslí obrazovku. UI teda nemusí poznať vnútorné detaily triedy `SnakeGame`.

#### `IFoodPositionGenerator`

Rozhranie pre generovanie pozície jedla. Je tu preto, aby herná logika nebola priamo závislá od náhodnosti.

V produkčnom kóde sa používa `RandomFoodPositionGenerator`, ale v testoch sa dá použiť deterministický generátor s vopred pripravenými pozíciami. To výrazne zjednodušuje testovanie.

#### `RandomFoodPositionGenerator`

Produkčná implementácia generovania jedla. Vyberá náhodnú voľnú pozíciu, ktorá neleží na hadovi.

### `SnakeGame.Console`

Táto vrstva je adaptér medzi používateľom a čistou hernou logikou.

#### `Program`

Vytvorí nastavenia hry, generátor jedla, jadro hry, renderer, input reader a spustí `ConsoleGameRunner`.

#### `ConsoleGameRunner`

Riadi samotnú konzolovú hernú slučku:

1. pripraví konzolu,
2. vykreslí úvodný stav,
3. číta vstup do ďalšieho ticku,
4. zavolá `Tick()` na jadre hry,
5. vykreslí nový `GameSnapshot`,
6. po skončení hry zobrazí výsledok.

Dôležité je, že runner nerozhoduje o herných pravidlách. Iba koordinuje vstup, čas a výstup.

#### `ConsoleInputReader`

Číta klávesy a prekladá ich na `Direction`. Napríklad šípka hore alebo `W` znamená `Direction.Up`.

#### `ConsoleRenderer`

Zodpovedá iba za vykresľovanie. Dostane `GameSnapshot` a podľa neho nakreslí steny, hada, jedlo a skóre.

#### `IInputReader` a `IConsoleRenderer`

Rozhrania oddeľujú runner od konkrétnej implementácie vstupu a výstupu. Vďaka tomu by sa v budúcnosti dalo konzolové UI vymeniť za iné bez zásahu do jadra hry.

### `SnakeGame.Core.Tests`

Obsahuje unit testy pre hernú logiku. Testuje sa hlavne to, čo má patriť do domény hry:

- had sa pohne aktuálnym smerom,
- nedá sa otočiť priamo do opačného smeru,
- pred jedným tickom sa akceptuje iba jedna zmena smeru,
- po zjedení jedla had narastie a zvýši sa skóre,
- náraz do steny ukončí hru,
- jedlo sa negeneruje na pozícii hada.

Testy nepracujú s konzolou. To je jeden z dôkazov, že logika hry je od GUI oddelená.

## 5. Postup refaktoringu

### Krok 1: Pochopenie správania legacy kódu

Najprv bolo potrebné identifikovať základné pravidlá hry:

- had sa pohybuje po mriežke,
- hráč mení smer,
- had nesmie naraziť do steny,
- had nesmie naraziť do vlastného tela,
- po zjedení jedla narastie,
- skóre sa zvyšuje po zjedení jedla,
- nové jedlo sa má objaviť na voľnom políčku.

Až po pomenovaní týchto pravidiel dávalo zmysel meniť štruktúru kódu.

### Krok 2: Rozdelenie zodpovedností

Pôvodné riešenie miešalo viacero úrovní abstrakcie. Preto som kód rozdelil podľa zodpovedností:

- pravidlá hry patria do `SnakeGame.Core`,
- vstup z klávesnice patrí do `ConsoleInputReader`,
- vykresľovanie patrí do `ConsoleRenderer`,
- herná slučka a časovanie patria do `ConsoleGameRunner`,
- spustenie a poskladanie objektov patrí do `Program`.

Takéto rozdelenie znižuje coupling. Každá trieda má jasnejší dôvod na zmenu.

### Krok 3: Zavedenie doménových typov

Namiesto práce s voľnými číslami a reťazcami boli zavedené pomenované typy:

- `Position` pre súradnice,
- `Direction` pre smer,
- `BoardSize` pre rozmery plochy,
- `GameStatus` pre stav hry,
- `GameSnapshot` pre odovzdanie stavu smerom do UI.

Tým sa kód číta bližšie k jazyku problému. Namiesto premýšľania nad tým, čo znamená dvojica čísel, je v kóde priamo vidieť, že ide o pozíciu.

### Krok 4: Oddelenie náhodnosti

Náhodnosť je problém pri testovaní. Preto bola extrahovaná za rozhranie `IFoodPositionGenerator`.

Výhoda:

- v reálnej hre sa používa náhodný generátor,
- v testoch sa použije predvídateľný generátor,
- testy sú stabilné a neopierajú sa o náhodu.

### Krok 5: Vytvorenie snapshotu pre UI

Konzolová vrstva nepotrebuje meniť vnútorný stav hry. Stačí jej vedieť, čo má vykresliť. Preto vznikol `GameSnapshot`.

`SnakeGame` si drží vnútorný stav vo vlastných kolekciách, ale navonok poskytuje iba bezpečný pohľad. Tým sa zmenšuje riziko, že UI omylom poškodí stav hry.

### Krok 6: Dopísanie testov

Po oddelení logiky od konzoly bolo možné dopísať unit testy. Testy sa sústreďujú na pravidlá hry, nie na kreslenie do terminálu.

Testy zároveň slúžia ako dokumentácia správania. Pri ďalšej zmene kódu rýchlo ukážu, či sa nerozbilo niečo dôležité.

### Krok 7: Konzolové UI ako tenká vrstva

Až po vyčistení jadra hry bola doplnená konzolová vrstva. Táto vrstva má byť čo najtenšia:

- číta vstup,
- volá metódy jadra hry,
- vykresľuje snapshot,
- rieši časovanie.

Nerieši však pravidlá hry. To je zámerné, pretože vďaka tomu by sa dalo GUI v budúcnosti nahradiť napríklad webovým alebo grafickým rozhraním.

### Krok 8: Upratanie projektu

Na konci boli doplnené súbory:

- `.gitignore` — aby sa do repozitára neposielali build výstupy,
- `.editorconfig` — základné pravidlá formátovania,
- `README.md` — stručný popis projektu,
- `NOTICE.md` — uvedenie pôvodného zdroja legacy kódu,
- `docs/REFACTORING_PROCESS.md` — podrobnejší opis postupu.

## 6. Použité princípy čistého kódu

### Zmysluplné názvy

Triedy a metódy sú pomenované podľa toho, čo v hre znamenajú alebo robia. Napríklad `TryChangeDirection`, `HitsWall`, `HitsSnake`, `MoveSnake`, `PlaceFoodOrFinishGame`.

### Malé metódy

Väčšie algoritmy boli rozdelené na menšie pomenované kroky. Napríklad `Tick()` neobsahuje všetky detaily pohybu naraz, ale používa pomocné metódy ako `HitsWall`, `HitsSnake` a `MoveSnake`.

### Jedna zodpovednosť

Každá hlavná trieda má jasnú úlohu:

- `SnakeGame` — pravidlá hry,
- `ConsoleRenderer` — vykresľovanie,
- `ConsoleInputReader` — vstup,
- `ConsoleGameRunner` — priebeh konzolovej hry,
- `RandomFoodPositionGenerator` — generovanie jedla.

### Oddelenie úrovní abstrakcie

Doména hry neobsahuje detaily terminálu. Konzola neobsahuje pravidlá kolízií. Každá vrstva pracuje na svojej úrovni abstrakcie.

### Testovateľnosť

Logika hry je oddelená od GUI a od náhodnosti, takže ju možno testovať cez verejné metódy `TryChangeDirection`, `Tick` a `Snapshot`.

### Primeranosť riešenia

Refaktoring nejde do zbytočnej abstrakcie. Projekt je stále malý a čitateľný. Rozhrania boli použité najmä tam, kde majú praktický význam: vstup, výstup a generovanie jedla.

## 7. Príklad oddelenia GUI od logiky

Pred refaktoringom bola logika hry viazaná na konzolu. Po refaktoringu je vzťah opačný: konzola iba používa hernú logiku.

Zjednodušene:

```text
ConsoleInputReader  -> preloží kláves na Direction
ConsoleGameRunner   -> zavolá TryChangeDirection alebo Tick
SnakeGame.Core      -> rozhodne, čo sa v hre stalo
GameSnapshot        -> bezpečne odovzdá stav
ConsoleRenderer     -> vykreslí stav do konzoly
```

Toto je hlavný prínos riešenia. Herná logika je samostatná a dá sa použiť aj bez konzoly.

## 8. Ako projekt spustiť

Vyžaduje sa .NET 8 SDK.

```bash
dotnet run --project src/SnakeGame.Console/SnakeGame.Console.csproj
```

Ovládanie:

- šípky,
- alebo klávesy `W`, `A`, `S`, `D`.

## 9. Ako spustiť testy

```bash
dotnet test tests/SnakeGame.Core.Tests/SnakeGame.Core.Tests.csproj
```

## 10. Čo by sa dalo ďalej zlepšiť

Projekt je zámerne jednoduchý, aby nebol zbytočne prekombinovaný. Pri väčšom rozsahu by sa dali doplniť napríklad:

- viac testov pre kolíziu hada so sebou,
- test výhry po zaplnení celej hracej plochy,
- oddelená konfigurácia cez súbor,
- alternatívne GUI,
- menu a reštart hry,
- vyššie úrovne obtiažnosti.

Tieto veci som do refaktoringu nepridával ako hlavný cieľ, pretože zadanie bolo najmä o vyčistení legacy kódu a oddelení logiky od GUI, nie o rozširovaní samotnej hry.
