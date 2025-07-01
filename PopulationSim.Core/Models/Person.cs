namespace PopulationSim.Core.Models;

/// <summary>
/// Simple POCO object, that represents person in a population
/// Each person has age and gender.
/// </summary>
public class Person
{
    public int Age { get; private set; }
    public Gender PersonGender { get; private set; }

    public Person(int age, Gender gender)
    {
        Age = age;
        PersonGender = gender;
    }
    public void GetOlder() { Age++; }
}