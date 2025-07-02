# Programátorská Dokumentácia

Táto dokumentácia vysvetľuje hlavné koncepty, architektúru a štruktúru programu na simuláciu populácie.

## Štruktúra

Aplikácia je navrhnutá s využitím viacvrstvovej architektúry pre zaistenie oddelenia zodpovedností (Separation of Concerns). Hlavným dizajnovým vzorom prezentačnej vrstvy je Model-View-ViewModel (MVVM). Závislosti medzi komponentmi sú spravované pomocou Dependency Injection (DI) kontajnera.

- **PopulationSim.Core**: Doménová vrstva vo forme .NET Class Library. Obsahuje všetku biznis logiku, dátové modely a výpočtové služby, je úplne nezávislá od UI.
- **PopulationSim.WPF**: Prezentačná vrstva (WPF Aplikácia), ktorá komunikuje s Core vrstvou výlučne cez definované Interfaces.
- **PopulationSim.Tests**: Vrstva pre unit testy.

## Kľúčové Koncepty a Implementácia

### Projekt `PopulationSim.Core`

Jadro aplikácie, kde prebiehajú všetky výpočty.

- **Modely (Models/)**: Obsahuje POCO (Plain Old CLR Object) triedy ako `Person` a `SimulationParameters`. Trieda SimulationParameters je navrhnutá hybridne, aby mohla obsahovať ako jednoduché parametre pre sandbox, tak aj komplexné dátové tabuľky (Dictionary<int, double>?) pre dátovo-riadený model.
  
- **DTOs (DTOs/)**: Data Transfer Objects (`AgePyramidEntry`, atď.) slúžia ako 1:1 mapovanie na štruktúru vstupného JSON súboru, čo umožňuje typovo bezpečnú deserializáciu.

- **Služby (Services/)**:
  
  - **DataLoader**: Implementuje `IDataLoader`. Jeho metóda LoadParametersFromRealDataAsync je asynchrónna, aby neblokovala UI. CPU-intenzívna transformácia dát (vytvorenie 5.4+ milióna Person objektov z agregovaných kohort) je delegovaná na ThreadPool pomocou Task.Run().

  - **PopulationSimulator**: Implementuje `ISimulationService`. Jeho metóda RunYearStepAsync je vysoko optimalizovaná pre výkon:
    - **Paralelizácia**: Používa `Parallel.ForEach` z Task Parallel Library (TPL) na rozdelenie výpočtov úmrtí a narodení na všetky jadrá CPU.
    - **Thread Safety**: Používa `ConcurrentBag<T>` na bezpečné zbieranie výsledkov z paralelných úloh a Interlocked.Increment() na bezpečné sčítavanie.
    - **Hybridná logika**: Metóda vnútorne kontroluje, či sú v `Parameters` objekte prítomné detailné dátové tabuľky. Ak áno, použije ich. Ak sú null, prepne sa na "sandbox" logiku, ktorá používa sofistikované matematické modely (Gompertzov-Makehamov zákon pre úmrtnosť a Gaussovu krivku pre plodnosť).

### Projekt `PopulationSim.WPF`

Prezentačná vrstva zodpovedná za interakciu s používateľom.

- **App.xaml.cs**: Slúži ako Composition Root. Konfiguruje DI kontajner (`IServiceCollection`), kde sú všetky kľúčové služby registrované s Singleton životným cyklom.

- **ViewModels/MainViewModel.cs**: Centrálny koordinátor.
  - Implementuje `INotifyPropertyChanged` pre reaktívne UI.
  - Závislosti (ISimulationService, IDataLoader) sú mu vstreknuté cez konštruktor (Constructor Injection).
  - Používa vlastné implementácie `ICommand` (RelayCommand, AsyncRelayCommand) na oddelenie akcií od UI.
  - Spravuje stav aplikácie cez vlastnosti `IsBusy` (pre blokovanie UI počas operácií) a `CurrentMode` (pre dynamické prepínanie panelov).

- **Views (MainWindow.xaml)**:
  - Používa `Data Binding` ({Binding}) na prepojenie UI elementov s vlastnosťami a príkazmi vo MainViewModel.
  - Používa `DataTrigger-y` v rámci `<Style>` na deklaratívne menenie vzhľadu (napr. Visibility, IsEnabled) na základe zmien v stave ViewModelu.

## Riešenie Výkonnostných Problémov

Projekt rieši dva hlavné výkonnostné problémy:

- **Zamŕzanie UI pri načítaní dát**:  
  Vyriešené pomocou `async/await` a presunutím CPU-intenzívnej práce na ThreadPool cez Task.Run() v DataLoader-i.

- **Pomalé výpočty pri veľkej populácii**:  
  Vyriešené paralelizáciou výpočtov v `PopulationSimulator-i` pomocou Parallel.ForEach.
