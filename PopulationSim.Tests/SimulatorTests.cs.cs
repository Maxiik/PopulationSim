using PopulationSim.Core.Services;

namespace PopulationSim.Tests;

[TestClass]
public class SimulatorTests
{
    [TestMethod]
    public void RunYearStep_IncrementsYearByOne()
    {
        // Arrange
        var simulator = new PopulationSimulator();
        var initialYear = simulator.CurrentYear;

        // Act
        simulator.RunYearStep();

        // Assert
        Assert.AreEqual(initialYear + 1, simulator.CurrentYear);
    }

    [TestMethod]
    public void Reset_ResetsYearToZero()
    {
        var simulator = new PopulationSimulator();
        simulator.RunYearStep(); // Make the year non-zero

        simulator.Reset();

        Assert.AreEqual(0, simulator.CurrentYear);
    }
}
