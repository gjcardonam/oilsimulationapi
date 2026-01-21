using OilSimulation.Domain.Models;

namespace OilSimulation.Application.Simulation;

public interface IPipeNetworkBuilder
{
    PipeNetwork Build(SimulationRequest request);
}
