using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Collections.Concurrent;
using System.Threading;

namespace PopulationSim.Core.Services;

/// <summary>
/// Main simulation engine. Responsible for carrying out one step (year) of population simulation.
/// Implements ISimulationService and is designed for flexibility and high performance (parallelism).
/// </summary>
public class PopulationSimulator : ISimulationService
{
    // ------ Properties ------
    private List<Person> _population = new();
    public SimulationParameters Parameters { get; set; } = new();
    public int CurrentYear { get; private set; }
    public int LastYearBirths { get; private set; }
    public int LastYearDeaths { get; private set; }
    public int PopulationCount => _population.Count;

    private static readonly ThreadLocal<Random> _random = new(() => new Random(Interlocked.Increment(ref _seed)));
    private static int _seed = Environment.TickCount;

    // Constructor
    public PopulationSimulator() { }

    /// <summary>
    /// Prepares or resets simulation to default state based on parameters. 
    /// Supports hybrid initialization.
    /// </summary>
    public void Reset()
    {
        // Checks if more specific data are available for RealData mode from file.
        // If yes, then it uses InitialPopulationList.
        if (Parameters.InitialPopulationList?.Any() == true)
        {
            foreach (var person in Parameters.InitialPopulationList)
            {
                person.ResetAge();
            }

            _population = new List<Person>(Parameters.InitialPopulationList);
        }
        // If not, it randomly generates population for SANDBOX mode based on InitialPopulation.
        else
        {
            _population.Clear();
            var random = new Random();
            for (int i = 0; i < Parameters.InitialPopulation; i++)
            {
                // 50/50 chance between man and women
                Gender gender = random.Next(0, 2) == 0 ? Gender.Male : Gender.Female;

                // More people will have younger age because we generate random number between <0.0, 1.0) and 
                // then exponentionate it with 2.5, meaning we'll have a lot of smaller numbers. Then when we 
                // multiply it by MeanLifeExpectancy, we transform the small numbers to age in years. In the 
                // end we'll have age pyramid that is wide at the bottom (more kids) and narrow at the top (small number of elders). 
                int age = (int)(Math.Pow(random.NextDouble(), 2.5) * Parameters.MeanLifeExpectancy);
                _population.Add(new Person(age, gender));
            }
        }

        // Resets parameters for UI.
        CurrentYear = 0;
        LastYearBirths = 0;
        LastYearDeaths = 0;
    }

    /// <summary>
    /// Asynchronously performs one complete year in simulation (aging, deaths, births, migration)
    /// It's parallelized for maximum performance on multiple CPU cores.
    /// </summary>
    /// <returns>Task, signalizes operation without return value, for which we can wait for.</returns>
    public Task RunYearStepAsync()
    {
        // Whole method is encapsulated in Task.Run so it can run on back without blocking UI. 
        return Task.Run(() =>
        {
            // Aging of the whole population, for consistency.
            foreach (var person in _population)
            {
                person.GetOlder();
            }

            // Use of ConcurrentBag because it's thread-safe collection of 
            // objects for collecting deceased from several CPU cores at once.
            var deceasedThisYearBag = new ConcurrentBag<Person>();

            // Parallel.ForEach divides work on all CPU cores available.
            Parallel.ForEach(_population, person =>
            {
                var localRandom = _random.Value;
                double deathProbability;

                // If mortality tables are available, then it finds age bracket lower or equal of person's age. 
                // From that we lookup mortality rate, modify it with MortalityModifier (which we can manually alter)
                if (person.PersonGender == Gender.Male && Parameters.MaleMortalityRates != null && Parameters.MaleMortalityRates.Any())
                {
                    var ageBracket = Parameters.MaleMortalityRates.Keys.Where(k => k <= person.Age).DefaultIfEmpty(0).Max();
                    deathProbability = Parameters.MaleMortalityRates[ageBracket] * Parameters.MortalityModifier;
                }
                else if (person.PersonGender == Gender.Female && Parameters.FemaleMortalityRates != null && Parameters.FemaleMortalityRates.Any())
                {
                    var ageBracket = Parameters.FemaleMortalityRates.Keys.Where(k => k <= person.Age).DefaultIfEmpty(0).Max();
                    deathProbability = Parameters.FemaleMortalityRates[ageBracket] * Parameters.MortalityModifier;
                }
                else // If mortality tables aren't available we use Gompertz-Makeham mortality model.
                {
                    // Parameter for Gompertz-Makeham. These values ​​are only estimates for a realistic outcome.
                    // Their exact values ​​would be determined through statistical analysis in the real world.
                    const double a = 0.00005; // Baseline death rate, which grows exponentially
                    const double b = 0.085;   // Rate (ratio), at which risk increases with aging
                    const double c = 0.0008;  // Makeham component - risk independent of age (accidents, etc.)

                    // Calculation of Gompertz component - exponentional risk growth with aging.
                    double gompertzTerm = a * Math.Exp(b * person.Age);

                    // We will increase the overall risk for men to simulate demographic reality.
                    double genderFactor = (person.PersonGender == Gender.Male ? 1.15 : 1.0);

                    // The total probability is the sum of the components (Gompertz + Makeham), 
                    // adjusted for the DeathRate from UI and gender.
                    deathProbability = (gompertzTerm + c + Parameters.DeathRate) * genderFactor;
                }

                // Randomly decides if person dies, then add him to collection of deceased.  
                if (localRandom?.NextDouble() < deathProbability)
                {
                    deceasedThisYearBag.Add(person);
                }
            });

            // We switch the deceased collecting for HashSet for constant lookup time. 
            var deceasedSet = new HashSet<Person>(deceasedThisYearBag);

            int birthsThisYear = 0;
            var fertileWomen = _population.Where(p => p.PersonGender == Gender.Female && !deceasedSet.Contains(p)).ToList();

            // Parallel birth probability calculations 
            Parallel.ForEach(fertileWomen, woman =>
            {
                var localRandom = _random.Value;
                double birthProbability;

                // If fertility tables are available, then it finds age bracket lower or equal of person's age. 
                // From that we lookup fertility rate, modify it with FertilityModifier (which we can manually alter)
                if (Parameters.AgeSpecificFertilityRates?.Any() == true)
                {
                    var ageBracket = Parameters.AgeSpecificFertilityRates.Keys.Where(k => k <= woman.Age).DefaultIfEmpty(0).Max();
                    birthProbability = Parameters.AgeSpecificFertilityRates.GetValueOrDefault(ageBracket, 0.0) * Parameters.FertilityModifier;
                }
                else // If fertility tables aren't available we use Gaussian Curve
                {
                    // Parameters for Gaussian fertility curve. Defines the "bell" shape of fertility. 
                    const double peakFertilityAge = 30.0;          // Average age at which fertility is highest (μ).
                    const double fertilityWindowWidth = 7.0;       // Width of the fertile window (standart deviation σ).

                    // Calculation of the Gaussian function that will determine the probability based on age. 
                    double exponent = -Math.Pow(woman.Age - peakFertilityAge, 2) / (2 * Math.Pow(fertilityWindowWidth, 2));

                    // The parameter BirthRate from the UI now serves as the maximum value of the curve (amplitude A).
                    // This still allows the user to influence the overall fertility rate.
                    birthProbability = Parameters.BirthRate * Math.Exp(exponent);
                }

                // Randomly decides if women will give birth, based on birth probability.
                // Then it safely (thread-safe) increments birthThisYear. 
                if (localRandom?.NextDouble() < birthProbability)
                {
                    Interlocked.Increment(ref birthsThisYear);
                }
            });


            // Fast removing all deceased with HashSet.
            _population.RemoveAll(p => deceasedSet.Contains(p));

            // Randomly decides gender for each newborn, then adding him to the population.  
            var newBorns = new List<Person>(birthsThisYear);
            var randomForNewborns = new Random();
            for (int i = 0; i < birthsThisYear; i++)
            {
                Gender gender = randomForNewborns.Next(0, 2) == 0 ? Gender.Male : Gender.Female;
                newBorns.Add(new Person(0, gender));
            }
            _population.AddRange(newBorns);

            // Migration parameter
            int netMigration = Parameters.NetMigration;
            // If we have data from file, we can use MigrationModifier. 
            if (Parameters.InitialPopulationList?.Any() == true)
            {
                netMigration += Parameters.MigrationModifier;
            }

            // Positive migration, new people are coming. 
            // Every new person has random gender and is from 18 to 40 y.o.
            if (netMigration > 0)
            {
                for (int i = 0; i < netMigration; i++)
                {
                    Gender gender = randomForNewborns.Next(0, 2) == 0 ? Gender.Male : Gender.Female;
                    _population.Add(new Person(randomForNewborns.Next(18, 40), gender));
                }
            }

            // Negative migration, people are leaving.
            // First we filter people that are from 18 to 60 y.o. and then we randomly delete them from population.
            else
            {
                var eligibleForMigration = _population.Where(p => p.Age >= 18 && p.Age <= 60).ToList();
                if (eligibleForMigration.Any())
                {
                    for (int i = 0; i < Math.Min(Math.Abs(netMigration), eligibleForMigration.Count); i++)
                    {
                        var personToRemove = eligibleForMigration[randomForNewborns.Next(eligibleForMigration.Count)];
                        _population.Remove(personToRemove);
                        eligibleForMigration.Remove(personToRemove);
                    }
                }
            }

            // Updating statistics.
            CurrentYear++;
            LastYearBirths = birthsThisYear;
            LastYearDeaths = deceasedSet.Count;
        });
    }
    
    public IEnumerable<Person> GetCurrentPopulation()
    {
        return new List<Person>(_population);
    }
}