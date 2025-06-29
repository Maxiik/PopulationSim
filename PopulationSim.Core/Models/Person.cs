namespace PopulationSim.Core.Models;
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