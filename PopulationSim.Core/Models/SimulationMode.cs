namespace PopulationSim.Core.Models;

/// <summary>
/// Simple POCO object that defines mode in which simulation is currently at.
/// Sandbox is basic mode where user can modify default parameters.
/// RealData is mode where user which uploaded data can modify computing tables.
/// </summary>
public enum SimulationMode { Sandbox, RealData }