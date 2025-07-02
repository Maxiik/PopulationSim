using PopulationSim.Core.Services;

namespace PopulationSim.Tests;

[TestClass]
public class SimulatorTests
{
    [TestMethod]
    public async Task RunYearStep_IncrementsYearByOne()
    {
        // Arrange
        var simulator = new PopulationSimulator();
        var initialYear = simulator.CurrentYear;

        // Act
        await simulator.RunYearStepAsync();

        // Assert
        Assert.AreEqual(initialYear + 1, simulator.CurrentYear);
    }

    [TestMethod]
    public async Task Reset_ResetsYearToZero()
    {
        var simulator = new PopulationSimulator();
        await simulator.RunYearStepAsync(); // Make the year non-zero

        simulator.Reset();

        Assert.AreEqual(0, simulator.CurrentYear);
    }
}
