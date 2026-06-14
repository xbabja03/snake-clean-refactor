# Snake Clean Refactor

Refaktoring legacy konzolovej hry Snake z Code Review Stack Exchange do čistejšej C# štruktúry.

## Cieľ refaktoringu

Pôvodný kód mal väčšinu zodpovedností v jednej metóde `Main`: herné pravidlá, čítanie vstupu, kreslenie do konzoly, časovanie, stav hry aj náhodné generovanie jedla. V tejto verzii sú tieto časti oddelené tak, aby sa herná logika dala testovať bez GUI.

Najdôležitejšie zmeny:

- herná logika je v `SnakeGame.Core` a neobsahuje žiadne volanie `System.Console`,
- konzolové UI je iba adaptér v `SnakeGame.Console`,
- pohyb používa `Direction` enum namiesto stringov typu `"UP"`,
- pozície sú reprezentované hodnotovým typom `Position`,
- rozmery hracej plochy sú v `BoardSize`,
- generovanie jedla je za rozhraním `IFoodPositionGenerator`, aby bolo možné použiť deterministický generátor v testoch,
- kód je rozdelený do malých tried a metód so zrozumiteľnými názvami,
- základné pravidlá hry sú pokryté unit testami.

## Dokumentácia postupu

Podrobnejší opis toho, čo je ktorá časť projektu zač, prečo bola vytvorená a ako prebiehal refaktoring, je v samostatnom dokumente:

- [`docs/REFACTORING_PROCESS.md`](docs/REFACTORING_PROCESS.md)

Dokument opisuje pôvodné problémy legacy kódu, rozdelenie zodpovedností, oddelenie GUI od logiky, význam jednotlivých tried a konkrétny postup refaktoringu krok za krokom.

## Štruktúra projektu

```text
src/
  SnakeGame.Core/       # čistá doménová logika hry
  SnakeGame.Console/    # konzolové vykresľovanie, vstup a game loop
tests/
  SnakeGame.Core.Tests/ # unit testy doménovej logiky
docs/
  REFACTORING_PROCESS.md # vysvetlenie návrhu a postupu refaktoringu
```

## Spustenie

Vyžaduje .NET 8 SDK.

```bash
dotnet run --project src/SnakeGame.Console/SnakeGame.Console.csproj
```

Ovládanie: šípky alebo WASD.

## Testy

```bash
dotnet test tests/SnakeGame.Core.Tests/SnakeGame.Core.Tests.csproj
```

## Poznámky k návrhu

### Oddelenie logiky od GUI

Trieda `SnakeGame.Core.SnakeGame` rieši iba pravidlá hry: smer, pohyb, kolízie, rast hada, skóre a koniec hry. Konzola o týchto pravidlách nerozhoduje; iba číta vstup, volá `TryChangeDirection`, vykonáva `Tick` a vykresľuje `GameSnapshot`.

### Mená a typová bezpečnosť

Namiesto všeobecných alebo jazykovo zmiešaných názvov sú použité názvy z domény hry: `Snake`, `Food`, `Direction`, `BoardSize`, `Position`, `GameSnapshot`. Stringové smery a číselné príznaky typu `gameover = 1` sú nahradené enumami a boolovskou logikou.

### Testovateľnosť

Náhodné generovanie jedla je oddelené rozhraním `IFoodPositionGenerator`. V produkcii sa používa `RandomFoodPositionGenerator`, v testoch deterministický `SequenceFoodPositionGenerator`. Vďaka tomu testy nepotrebujú konzolu ani náhodu.

## Legacy zdroj

Zadanie vychádza z legacy kódu z otázky "First C# program (Snake game)" na Code Review Stack Exchange:

https://codereview.stackexchange.com/questions/127515/first-c-program-snake-game
