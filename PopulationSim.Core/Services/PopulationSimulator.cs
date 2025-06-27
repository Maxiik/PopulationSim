using PopulationSim.Core.Interfaces;
using PopulationSim.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PopulationSim.Core.Services;

public class PopulationSimulator : ISimulationService
{
    private List<Person> _population;
    public SimulationParameters Parameters { get; set; }

    public int CurrentYear { get; private set; }
    public int LastYearBirths { get; private set; }
    public int LastYearDeaths { get; private set; }
    public int PopulationCount => _population.Count;

    public PopulationSimulator()
    {
        Parameters = new SimulationParameters();
        _population = new List<Person>();
        Reset();
    }

    public void Reset()
    {
        _population.Clear();
        var random = new Random();

        for (int i = 0; i < Parameters.InitialPopulation; i++)
        {
            _population.Add(new Person(random.Next(0, Parameters.MeanLifeExpectancy)));
        }

        CurrentYear = 0;
        LastYearBirths = 0;
        LastYearDeaths = 0;
    }

    public void RunYearStep()
    {
        int deathsThisYear = 0;
        var random = new Random();

        // Aging and Deaths
        var deceased = new List<Person>();

        foreach (var person in _population)
        {
            person.GetOlder();
            double deathProbability = Parameters.DeathRate + Math.Pow((double)person.Age / Parameters.MeanLifeExpectancy, 4);
            if (random.NextDouble() < deathProbability || person.Age > 110)
            {
                deceased.Add(person);
            }
        }

        foreach (var person in deceased)
        {
            _population.Remove(person);
            deathsThisYear++;
        }

        // Births
        int potentialParents = _population.Count(p => p.Age >= 18 && p.Age <= 45);
        int birthsThisYear = (int)(potentialParents * Parameters.BirthRate / 2);

        for (int i = 0; i < birthsThisYear; i++)
        {
            _population.Add(new Person(0));
        }

        // Migration
        if (Parameters.NetMigration > 0)
        {
            for (int i = 0; i < Parameters.NetMigration; i++)
            {
                _population.Add(new Person(random.Next(18, 40)));
            }
        }
        else
        {
            for (int i = 0; i < Math.Abs(Parameters.NetMigration) && _population.Any(); i++)
            {
                _population.RemoveAt(random.Next(0, _population.Count));
            }
        }

        // Update stats
        CurrentYear++;
        LastYearBirths = birthsThisYear;
        LastYearDeaths = deathsThisYear;
    }
}