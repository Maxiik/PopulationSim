namespace PopulationSim.Core.Models;

/// <summary>
/// Simple POCO object, that represents person in a population.
/// Each person has age and gender.
/// </summary>
public class Person
{
    public int InitialAge { get; }
    public int Age { get; private set; }
    public Gender PersonGender { get; private set; }

    public Person(int age, Gender gender)
    {
        InitialAge = age;
        Age = age;
        PersonGender = gender;
    }

    /// <summary>
    /// Increments age by one. 
    /// </summary>
    public void GetOlder() { Age++; }

    /// <summary>
    /// Resets the person's current age back to their initial age.
    /// </summary>
    public void ResetAge()
    {
        Age = InitialAge;
    }
}