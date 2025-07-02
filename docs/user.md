# Používateľská Dokumentácia - Population Simulation

Táto dokumentácia popisuje, ako spustiť a plnohodnotne používať aplikáciu Population Simulation.

## Spustenie Aplikácie

Pre spustenie programu je potrebné mať nainštalovaný **.NET 9 SDK** alebo novší.

1.  Naklonujte si repozitár do lokálneho priečinku.
2.  Otvorte terminál (príkazový riadok) v koreňovom priečinku projektu (tam, kde sa nachádza súbor `PopulationSim.sln`).
3.  Zostavte (build) celé riešenie pomocou príkazu:
    ```sh
    dotnet build
    ```
4.  Po úspešnom zostavení spustite WPF aplikáciu:
    ```sh
    dotnet run --project PopulationSim.WPF
    ```
Po spustení sa zobrazí hlavné okno aplikácie.

## Rozloženie Okna

Používateľské rozhranie je rozdelené na dve hlavné časti:
* **Ľavý panel:** Slúži na nastavovanie parametrov a ovládanie simulácie. Jeho obsah sa dynamicky mení podľa aktuálneho režimu.
* **Pravý panel:** Zobrazuje aktuálny stav simulácie (rok, počet obyvateľov, atď.) a vizualizáciu vo forme grafu.

## Režimy Simulácie

Aplikácia má dva hlavné režimy, medzi ktorými je možné prepínať.

### 1. Sandbox Režim

Toto je predvolený režim po spustení aplikácie. Umožňuje vám voľne experimentovať s vlastnými parametrami.

* **Ovládanie:** Pomocou posuvníkov a textových polí v paneli "Sandbox Parameters" nastavte požadované hodnoty pre:
    * **Initial Population:** Počiatočný počet obyvateľov pre náhodne generovanú populáciu.
    * **Birth Rate:** Maximálna miera plodnosti. Ovláda vrchol Gaussovej krivky, ktorá modeluje pôrodnosť.
    * **Base Death Rate:** Základná miera úmrtnosti. Ovplyvňuje základnú úroveň rizika v Gompertzovom-Makehamovom modeli.
    * **Net Migration per Year:** Počet ľudí, ktorí sa každý rok prisťahujú (kladné číslo) alebo odsťahujú (záporné číslo).
    * **Mean Life Expectancy:** Stredná dĺžka života používaná vo výpočtoch úmrtnosti.
* **Spustenie:** Kliknutím na tlačidlo **"Reset Simulation"** vytvoríte novú populáciu s nastavenými parametrami. Každé kliknutie na **"Run Next Year"** posunie simuláciu o jeden rok.

### 2. Režim Reálnych Dát a "Čo-ak" Analýza

Tento režim sa aktivuje po načítaní dátového súboru a umožňuje analyzovať reálne dáta a modelovať dopady hypotetických zmien.

* **Načítanie dát:** Kliknite na tlačidlo **"Load Data File..."**. Otvorí sa dialóg, kde si vyberiete pripravený `.json` súbor s demografickými dátami. Počas načítavania sa zobrazí indikátor "Spracúvam..." a aplikácia nezamrzne.
* **Zmena UI:** Po úspešnom načítaní sa ľavý panel automaticky prepne na **"What-If Analysis"**. Pôvodné posuvníky zmiznú a zobrazia sa nové.
* **Ovládanie "Čo-ak":** Nové posuvníky umožňujú modifikovať načítané dáta:
    * **Annual Migration Change:** Umožňuje pridať alebo odobrať fixný počet migrantov každý rok k hodnote z reálnych dát.
    * **Fertility Modifier:** Umožňuje percentuálne zvýšiť alebo znížiť plodnosť oproti reálnym dátam (napr. 110% = o 10% vyššia plodnosť).
    * **Mortality Modifier:** Umožňuje percentuálne zmeniť úmrtnosť (napr. 90% = o 10% nižšia úmrtnosť).
* **Návrat do Sandboxu:** Kliknutím na tlačidlo **"Switch to Sandbox Mode"** sa simulácia resetuje a aplikácia sa vráti do pôvodného režimu s jednoduchými posuvníkmi.

## Prepínanie Grafov

Nad grafom sa nachádzajú dve tlačidlá, ktorými môžete prepínať medzi dvoma typmi vizualizácie:
* **Population Over Time:** Čiarový graf ukazujúci celkový vývoj populácie v čase.
* **Age Distribution:** Stĺpcový graf (histogram) ukazujúci rozloženie populácie do vekových kategórií v aktuálnom roku.

## Ukladanie Parametrov

Kliknutím na tlačidlo **"Save Parameters..."** môžete kedykoľvek uložiť aktuálnu sadu parametrov (či už zo sandboxu alebo načítanú z dát, vrátane modifikátorov) do nového JSON súboru pre neskoršie použitie alebo archiváciu.

---

## Formát Vstupného Súboru a Ukážky Použitia

Aplikácia očakáva vstupný súbor vo formáte **JSON**. Nižšie je ukážka plne funkčného súboru `demografia_slovensko_full_2023.json`, ktorý môžete použiť na testovanie "Režimu Reálnych Dát".

### Príklad 1: Analýza Vekovej Štruktúry Slovenska

1.  Spustite aplikáciu.
2.  Kliknite na **Load Data File...** a načítajte súbor `demografia_slovensko_full_2023.json` (kód je nižšie).
3.  Po načítaní sa ľavý panel prepne na "What-If Analysis".
4.  V sekcii vizualizácie kliknite na tlačidlo **Age Distribution**.
5.  Zobrazí sa Vám veková pyramída Slovenska pre rok 2023.
6.  Klikajte na **Run Next Year** a sledujte, ako sa veková pyramída v čase mení.

### Príklad 2: Scenár Zvýšenej Migrácie

1.  Načítajte reálne dáta zo súboru `demografia_slovensko_full_2023.json`.
2.  V paneli "What-If Analysis" nastavte posuvník **Annual Migration Change** na hodnotu `+20,000`.
3.  Spustite simuláciu na 20 rokov dopredu.
4.  Sledujte v grafe "Population Over Time", ako sa zmenil trend vývoja populácie oproti pôvodnému stavu.

### Vzorový Dátový Súbor (`demografia_slovensko_full_2023.json`)

```json
{
  "dataYear": 2023,
  "country": "Slovakia",
  "source": "Processed from data of the Statistical Office of the SR, UN, and demographic models",
  "initialPopulation": [
    { "age": 0, "men": 139500, "women": 132500 },
    { "age": 5, "men": 149500, "women": 141500 },
    { "age": 10, "men": 152500, "women": 145000 },
    { "age": 15, "men": 142000, "women": 135000 },
    { "age": 20, "men": 130500, "women": 124500 },
    { "age": 25, "men": 162500, "women": 150500 },
    { "age": 30, "men": 199500, "women": 188000 },
    { "age": 35, "men": 215500, "women": 207500 },
    { "age": 40, "men": 224000, "women": 214000 },
    { "age": 45, "men": 210500, "women": 207500 },
    { "age": 50, "men": 178000, "women": 175000 },
    { "age": 55, "men": 167000, "women": 169500 },
    { "age": 60, "men": 144500, "women": 149500 },
    { "age": 65, "men": 122500, "women": 134000 },
    { "age": 70, "men": 105000, "women": 122500 },
    { "age": 75, "men": 76000, "women": 100500 },
    { "age": 80, "men": 40000, "women": 60000 },
    { "age": 85, "men": 15500, "women": 29000 },
    { "age": 90, "men": 4250, "women": 9450 },
    { "age": 95, "men": 750, "women": 2250 }
  ],
  "maleMortalityRates": [
    { "age": 0, "qx": 0.0039 }, { "age": 5, "qx": 0.0002 }, { "age": 10, "qx": 0.0001 },
    { "age": 15, "qx": 0.0005 }, { "age": 20, "qx": 0.0007 }, { "age": 25, "qx": 0.0009 },
    { "age": 30, "qx": 0.0011 }, { "age": 35, "qx": 0.0015 }, { "age": 40, "qx": 0.0020 },
    { "age": 45, "qx": 0.0032 }, { "age": 50, "qx": 0.0055 }, { "age": 55, "qx": 0.0085 },
    { "age": 60, "qx": 0.0121 }, { "age": 65, "qx": 0.0185 }, { "age": 70, "qx": 0.0298 },
    { "age": 75, "qx": 0.0520 }, { "age": 80, "qx": 0.0881 }, { "age": 85, "qx": 0.1550 },
    { "age": 90, "qx": 0.2540 }, { "age": 95, "qx": 0.3800 }
  ],
  "femaleMortalityRates": [
    { "age": 0, "qx": 0.0031 }, { "age": 5, "qx": 0.0001 }, { "age": 10, "qx": 0.0001 },
    { "age": 15, "qx": 0.0002 }, { "age": 20, "qx": 0.0003 }, { "age": 25, "qx": 0.0004 },
    { "age": 30, "qx": 0.0005 }, { "age": 35, "qx": 0.0008 }, { "age": 40, "qx": 0.0011 },
    { "age": 45, "qx": 0.0018 }, { "age": 50, "qx": 0.0028 }, { "age": 55, "qx": 0.0042 },
    { "age": 60, "qx": 0.0065 }, { "age": 65, "qx": 0.0105 }, { "age": 70, "qx": 0.0175 },
    { "age": 75, "qx": 0.0340 }, { "age": 80, "qx": 0.0592 }, { "age": 85, "qx": 0.1150 },
    { "age": 90, "qx": 0.2105 }, { "age": 95, "qx": 0.3400 }
  ],
  "ageSpecificFertilityRates": [
    { "age": 15, "rate": 0.0009 }, { "age": 18, "rate": 0.0082 }, { "age": 20, "rate": 0.0185 },
    { "age": 22, "rate": 0.0350 }, { "age": 25, "rate": 0.0651 }, { "age": 28, "rate": 0.1050 },
    { "age": 30, "rate": 0.1102 }, { "age": 32, "rate": 0.1080 }, { "age": 35, "rate": 0.0754 },
    { "age": 38, "rate": 0.0350 }, { "age": 40, "rate": 0.0153 }, { "age": 42, "rate": 0.0050 },
    { "age": 45, "rate": 0.0011 }
  ]
}