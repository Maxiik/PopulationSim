using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Collections.Concurrent;
using System.Threading;

namespace PopulationSim.Core.Services;

public class PopulationSimulator : ISimulationService
{
    private List<Person> _population = new();
    public SimulationParameters Parameters { get; set; } = new();

    public int CurrentYear { get; private set; }
    public int LastYearBirths { get; private set; }
    public int LastYearDeaths { get; private set; }
    public int PopulationCount => _population.Count;

    public PopulationSimulator() { }

    public void Reset()
    {
        // Use of more specific data from file
        if (Parameters.InitialPopulationList?.Any() == true)
        {
            _population = new List<Person>(Parameters.InitialPopulationList);
        }
        else // Random generation of basic data
        {
            _population.Clear();
            var random = new Random();
            for (int i = 0; i < Parameters.InitialPopulation; i++)
            {
                Gender gender = random.Next(0, 2) == 0 ? Gender.Male : Gender.Female;
                int age = (int)(Math.Pow(random.NextDouble(), 2.5) * Parameters.MeanLifeExpectancy);
                _population.Add(new Person(age, gender));
            }
        }

        CurrentYear = 0;
        LastYearBirths = 0;
        LastYearDeaths = 0;
    }

    public Task RunYearStepAsync()
    {
        return Task.Run(() =>
        {
            foreach (var person in _population)
            {
                person.GetOlder();
            }

            var deceasedThisYearBag = new ConcurrentBag<Person>();
            Parallel.ForEach(_population, person =>
            {
                var localRandom = new Random();
                double deathProbability;

                // logika pre úmrtnosť
                if (person.PersonGender == Gender.Male && Parameters.MaleMortalityRates?.Any() == true)
                {
                    var ageBracket = Parameters.MaleMortalityRates.Keys.Where(k => k <= person.Age).DefaultIfEmpty(0).Max();
                    deathProbability = Parameters.MaleMortalityRates[ageBracket] * Parameters.MortalityModifier;
                }
                else if (person.PersonGender == Gender.Female && Parameters.FemaleMortalityRates?.Any() == true)
                {
                    var ageBracket = Parameters.FemaleMortalityRates.Keys.Where(k => k <= person.Age).DefaultIfEmpty(0).Max();
                    deathProbability = Parameters.FemaleMortalityRates[ageBracket] * Parameters.MortalityModifier;
                }
                else // Fallback
                {
                    double ageFactor = Math.Pow((double)person.Age / Parameters.MeanLifeExpectancy, 4);
                    deathProbability = Parameters.DeathRate + ageFactor * (person.PersonGender == Gender.Male ? 1.15 : 1.0);
                }

                if (localRandom.NextDouble() < deathProbability)
                {
                    deceasedThisYearBag.Add(person);
                }
            });

            var deceasedSet = new HashSet<Person>(deceasedThisYearBag);

            int birthsThisYear = 0;
            var fertileWomen = _population.Where(p => p.PersonGender == Gender.Female && !deceasedSet.Contains(p)).ToList();

            Parallel.ForEach(fertileWomen, woman =>
            {
                var localRandom = new Random();
                double birthProbability;

                // logika pre narodenie nových detí 
                if (Parameters.AgeSpecificFertilityRates?.Any() == true)
                {
                    var ageBracket = Parameters.AgeSpecificFertilityRates.Keys.Where(k => k <= woman.Age).DefaultIfEmpty(0).Max();
                    birthProbability = Parameters.AgeSpecificFertilityRates.GetValueOrDefault(ageBracket, 0.0) * Parameters.FertilityModifier;
                }
                else // Fallback
                {
                    birthProbability = (woman.Age >= 18 && woman.Age <= 45) ? Parameters.BirthRate : 0;
                }

                if (localRandom.NextDouble() < birthProbability)
                {
                    Interlocked.Increment(ref birthsThisYear);
                }
            });


            // odstránenie mŕtvych
            _population.RemoveAll(p => deceasedSet.Contains(p));

            // pridanie novorodencov
            var newBorns = new List<Person>(birthsThisYear);
            var randomForNewborns = new Random();
            for (int i = 0; i < birthsThisYear; i++)
            {
                Gender gender = randomForNewborns.Next(0, 2) == 0 ? Gender.Male : Gender.Female;
                newBorns.Add(new Person(0, gender));
            }
            _population.AddRange(newBorns);

            // migrácia 
            int netMigration = Parameters.NetMigration;
            // Ak máme načítané reálne dáta, môžeme použiť aj modifikátor
            if (Parameters.InitialPopulationList?.Any() == true)
            {
                netMigration += Parameters.MigrationModifier;
            }

            if (netMigration > 0)
            {
                for (int i = 0; i < netMigration; i++)
                {
                    Gender gender = randomForNewborns.Next(0, 2) == 0 ? Gender.Male : Gender.Female;
                    _population.Add(new Person(randomForNewborns.Next(18, 40), gender));
                }
            }
            else
            {
                for (int i = 0; i < Math.Abs(Parameters.NetMigration) && _population.Any(); i++)
                {
                    _population.RemoveAt(randomForNewborns.Next(0, _population.Count));
                }
            }

            // Aktualizácia štatistík
            CurrentYear++;
            LastYearBirths = birthsThisYear;
            LastYearDeaths = deceasedSet.Count;
        });
    }
}