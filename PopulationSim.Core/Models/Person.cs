namespace PopulationSim.Core.Models;
public class Person
{
    public int Age { get; private set; }
    public Person(int initialAge) { Age = initialAge; }
    public void GetOlder() { Age++; }
}