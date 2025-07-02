# Ukážky Použitia

Táto stránka obsahuje niekoľko konkrétnych príkladov a scenárov, ktoré môžete vyskúšať v aplikácii Population Simulation, aby ste videli jej kľúčové funkcie v akcii.

## Príklad 1: Rýchly Rast v Sandboxe

Tento príklad demonštruje, ako jednoduché parametre v "Sandbox" režime ovplyvňujú vývoj populácie.

1.  Spustite aplikáciu (štandardne je v "Sandbox" režime).
2.  V ľavom paneli nájdite textové pole **"Net Migration per Year"**.
3.  Zadajte vysokú kladnú hodnotu, napríklad `10000`.
4.  Kliknite na tlačidlo **"Reset Simulation"**, aby sa vytvorila nová populácia s Vašimi nastaveniami.
5.  Opakovane klikajte na tlačidlo **"Run Next Year"**.
6.  Sledujte v grafe "Population Over Time", ako čiara populácie prudko stúpa vďaka silnej imigrácii.

## Príklad 2: Analýza Vekovej Štruktúry Slovenska

Tento príklad ukazuje, ako načítať reálne dáta a zobraziť vekovú pyramídu.

1.  Spustite aplikáciu.
2.  Kliknite na tlačidlo **"Load Data File..."**.
3.  V dialógovom okne nájdite a otvorte súbor `demografia_slovensko_full_2023.json` (jeho obsah nájdete nižšie).
4.  Počkajte chvíľu, kým sa dáta spracujú. Aplikácia nezamrzne a zobrazí sa indikátor načítavania.
5.  Po načítaní sa ľavý panel prepne na "What-If Analysis".
6.  V pravom paneli, nad grafom, kliknite na tlačidlo **"Age Distribution"**.
7.  Zobrazí sa Vám stĺpcový graf reprezentujúci vekovú pyramídu Slovenska pre rok 2023.
8.  Klikajte na **"Run Next Year"** a sledujte, ako sa celá pyramída v čase mení a "posúva" doprava.

## Príklad 3:

Tento príklad ukazuje, ako použiť "čo-ak" analýzu na modelovanie dopadu politického rozhodnutia.

1.  Načítajte reálne dáta zo súboru `demografia_slovensko_full_2023.json` podľa krokov z Príkladu 2.
2.  V ľavom paneli "What-If Analysis" nájdite posuvník **"Fertility Modifier"**.
3.  Nastavte jeho hodnotu na **150%** (čo reprezentuje 50% nárast pôrodnosti).
4.  Spustite simuláciu na 30 rokov dopredu (30-krát kliknite na "Run Next Year").
5.  Uistite sa, že máte zobrazený graf **"Age Distribution"**.
6.  Sledujte, ako sa v priebehu rokov vytvorí výrazná "vlna" v spodných vekových kategóriách (0-9, 10-19), ktorá sa postupne posúva vyššie.

---

## Vzorový Dátový Súbor (`demografia_slovensko_full_2023.json`)

Pre testovanie si uložte tento text ako `demografia_slovensko_full_2023.json` do koreňového priečinku projektu.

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