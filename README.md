# Zápočtový program: Diskrétna Simulácia Populácie

## Špecifikácia

Tento projekt je desktopová aplikácia vytvorená v .NET WPF, ktorá slúži na diskrétnu simuláciu demografického vývoja populácie.

Aplikácia podporuje dva hlavné režimy. Prvým je interaktívny **"Sandbox" režim**, kde si používateľ môže manuálne nastavovať základné demografické ukazovatele ako pôrodnosť, úmrtnosť a migráciu a sledovať ich okamžitý vplyv. Tento režim využíva matematické modely (Gompertzov-Makehamov zákon pre úmrtnosť a Gaussovu krivku pre plodnosť) pre dosiahnutie realistickejšieho správania. Druhým je **režim reálnych dát**, ktorý umožňuje načítať komplexné demografické dáta (vekové pyramídy, úmrtnostné a pôrodnostné tabuľky) z externého JSON súboru. V tomto režime je možné vykonávať **"What-If" analýzu** aplikovaním modifikátorov na reálne dáta a sledovať tak dopady hypotetických scenárov. Výsledky sú dynamicky vizualizované pomocou prepínateľných grafov.
 
## Štruktúra projektu

Projekt je navrhnutý s využitím viacvrstvovej architektúry pre `Separation of Concerns`:

-   **`PopulationSim.Core/`**: Knižnica tried (.dll) obsahujúca všetku doménovú logiku, dátové modely, simulačný engine a služby pre načítanie dát. Je plne nezávislá od používateľského rozhrania.
-   **`PopulationSim.WPF/`**: Spustiteľná WPF aplikácia (.exe), ktorá reprezentuje prezentačnú vrstvu. Využíva dizajnový vzor MVVM na prepojenie s `Core` vrstvou.
-   **`PopulationSim.Tests/`**: Projekt pre unit testy na overenie funkčnosti `Core` vrstvy.

## Inštalácia a spúšťanie

Pre spustenie programu je potrebné mať nainštalovaný **.NET 9 SDK** alebo novší.

1.  Naklonujte si repozitár do lokálneho priečinku.
2.  Otvorte terminál (príkazový riadok) v root priečinku projektu (tam, kde sa nachádza súbor `PopulationSim.sln`).
3.  Zostavte (build) celé riešenie pomocou príkazu:
    ```sh
    dotnet build
    ```
4.  Po úspešnom zostavení spustite WPF aplikáciu:
    ```sh
    dotnet run --project PopulationSim.WPF
    ```
Aplikácia podporuje načítanie dát z `.json` súboru. Vzorový súbor s reálnymi dátami (`demografia_slovensko_full_2023.json`) a detailný popis ovládania nájdete v používateľskej dokumentácii.

## Spúšťanie testov

Súčasťou je aj projekt `PopulationSim.Tests`, ktorý obsahuje unit testy pre overenie správnej funkčnosti `Core` knižnice. Testy je možné spustiť z príkazového riadku.

1.  Otvorte terminál v root priečinku projektu (kde sa nachádza `PopulationSim.sln`).
2.  Spustite testy pomocou príkazu:
    ```sh
    dotnet test
    ```
Výstup by mal potvrdiť, že všetky testy prebehli úspešne.

## Dokumentácia

Detailná dokumentácia k projektu je rozdelená do nasledujúcich častí:

* [Používateľská dokumentácia](docs/user.md)
* [Programátorská dokumentácia](docs/programmer.md)
