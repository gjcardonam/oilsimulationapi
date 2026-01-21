using System.Collections.Generic;

namespace OilSimulation.Domain.Models;

public sealed record PipeNetwork(
    IReadOnlyList<PipeNode> Nodes,
    int HeadNodeId,
    int TailNodeId);

public sealed record PipeNode(
    int Id,
    PipeNodeType NodeType,
    decimal StartMeasuredDepth,
    decimal EndMeasuredDepth,
    decimal StartTvd,
    decimal EndTvd,
    decimal ElevationMeters,
    PipeGeometry Geometry,
    InitialConditions Initial,
    NodeEquipment Equipment,
    int? PreviousNodeId,
    int? NextNodeId);

public enum PipeNodeType
{
    Tubing = 1,
    Flowline = 2
}

public sealed record PipeGeometry(
    PipeNodeType NodeType,
    decimal SegmentLengthMeters,
    decimal InnerDiameterIn,
    decimal? OuterDiameterIn,
    decimal RoughnessMm,
    decimal ElevationChangeMeters,
    string? MaterialGrade);

public sealed record InitialConditions(
    decimal? PressureKpa,
    decimal? TemperatureC);

public sealed record NodeEquipment(
    EspData? Esp,
    IReadOnlyList<GasLiftValve> GasLiftValves,
    ChokeData? Choke,
    SeparatorData? Separator);
