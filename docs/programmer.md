# Programátorská Dokumentácia

Táto dokumentácia vysvetľuje hlavné koncepty, architektúru a štruktúru programu na simuláciu populácie.

## Štruktúra

Aplikácia je navrhnutá s využitím viacvrstvovej architektúry pre zaistenie Separation of Concerns. Hlavným dizajnovým vzorom prezentačnej vrstvy je Model-View-ViewModel (MVVM). Závislosti medzi komponentmi sú spravované pomocou Dependency Injection (DI) kontajnera.

- **PopulationSim.Core**: Doménová vrstva vo forme .NET Class Library. Obsahuje všetku logiku, dátové modely a výpočtové služby, je úplne nezávislá od UI.
- **PopulationSim.WPF**: Prezentačná vrstva (WPF Aplikácia), ktorá komunikuje s Core vrstvou výlučne cez definované Interfaces.
- **PopulationSim.Tests**: Vrstva pre unit testy.

## Kľúčové Koncepty a Implementácia

### Projekt `PopulationSim.Core`

Jadro aplikácie, kde prebiehajú všetky výpočty.

- **Modely (Models/)**: Obsahuje POCO (Plain Old CLR Object) triedy ako `Person` a `SimulationParameters`. Trieda SimulationParameters je navrhnutá hybridne, aby mohla obsahovať ako jednoduché parametre pre sandbox, tak aj komplexné dátové tabuľky (Dictionary<int, double>?) pre dátovo-riadený model.
  
- **DTOs (DTOs/)**: Data Transfer Objects (`AgePyramidEntry`, atď.) slúžia ako 1:1 mapovanie na štruktúru vstupného JSON súboru, čo umožňuje typovo bezpečnú deserializáciu.

- **Služby (Services/)**:
  
  - **DataLoader**: Implementuje `IDataLoader`. Jeho metóda LoadParametersFromRealDataAsync je asynchrónna, aby neblokovala UI. CPU-intenzívna transformácia dát (vytvorenie 5.4+ milióna Person objektov z agregovaných kohort) je delegovaná na ThreadPool pomocou Task.Run().

  - **PopulationSimulator**: Implementuje `ISimulationService`. Jeho metóda RunYearStepAsync je optimalizovaná pre výkon:
    - **Paralelizácia**: Používa `Parallel.ForEach` z Task Parallel Library (TPL) na rozdelenie výpočtov úmrtí a narodení na všetky jadrá CPU.
    - **Thread Safety**: Používa `ConcurrentBag<T>` na bezpečné zbieranie výsledkov z paralelných úloh a Interlocked.Increment() na bezpečné sčítavanie.
    - **Hybridná logika**: Metóda vnútorne kontroluje, či sú v `Parameters` objekte prítomné detailné dátové tabuľky. Ak áno, použije ich. Ak sú null, prepne sa na "sandbox" logiku, ktorá používa matematické modely (Gompertzov-Makehamov zákon pre úmrtnosť a Gaussovu krivku pre plodnosť).

### Projekt `PopulationSim.WPF`

Prezentačná vrstva zodpovedná za interakciu s používateľom.

- **App.xaml.cs**: Slúži ako Composition Root. Konfiguruje DI kontajner (`IServiceCollection`), kde sú všetky kľúčové služby registrované s Singleton životným cyklom.

- **ViewModels/MainViewModel.cs**: Centrálny koordinátor.
  - Implementuje `INotifyPropertyChanged` pre reaktívne UI.
  - Závislosti (ISimulationService, IDataLoader) sú mu doručené cez konštruktor (Constructor Injection).
  - Používa vlastné implementácie `ICommand` (RelayCommand, AsyncRelayCommand) na oddelenie akcií od UI.
  - Spravuje stav aplikácie cez vlastnosti `IsBusy` (pre blokovanie UI počas operácií) a `CurrentMode` (pre dynamické prepínanie panelov).

- **Views (MainWindow.xaml)**:
  - Používa `Data Binding` ({Binding}) na prepojenie UI elementov s vlastnosťami a príkazmi vo MainViewModel.
  - Používa `DataTrigger-y` v rámci `<Style>` na deklaratívne menenie vzhľadu (napr. Visibility, IsEnabled) na základe zmien v stave ViewModelu.

## Overenie Funkčnosti (Unit Testy)

Projekt obsahuje sadu unit testov v `PopulationSim.Tests`, ktoré slúžia na automatizované overovanie core častí `PopulationSim.Core`.

### Účel Testov

Hlavným cieľom testov je:

1.  **Overenie Správnosti Logiky**: Testy kontrolujú, či sa základné operácie, ako je posun o rok alebo reset simulácie, správajú podľa očakávaní.
2.  **Prevencia Regresie**: Zabezpečujú, že budúce zmeny v kóde (napr. refactoring alebo pridanie novej funkcie) nepokazia existujúcu funkčnosť.

### Ako Spustiť Testy

Testy sú postavené na frameworku MSTest a je možné ich spustiť jednoduchým príkazom z root priečinku projektu:

```sh
dotnet test
```

## Riešenie Výkonnostných Problémov

Pri tvorení projektu sa vyskytli tieto problémy: 

- **Zamŕzanie UI pri načítaní dát**:  
  Vyriešené pomocou `async/await` a presunutím CPU-intenzívnej práce na ThreadPool cez Task.Run() v DataLoader-i.

- **Pomalé výpočty pri veľkej populácii**:  
  Vyriešené paralelizáciou výpočtov v `PopulationSimulator-i` pomocou Parallel.ForEach.
