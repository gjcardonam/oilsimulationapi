using System;
using System.Collections.Generic;
using System.Linq;
using OilSimulation.Domain.Models;

namespace OilSimulation.Application.Simulation;

public sealed class PipeNetworkBuilder : IPipeNetworkBuilder
{
    public PipeNetwork Build(SimulationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var segmentLength = request.Discretization.SegmentLengthMeters;
        if (segmentLength <= 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.Discretization.SegmentLengthMeters),
                "Segment length must be greater than zero.");
        }

        if (request.Well.Tubing.Count == 0)
        {
            throw new InvalidOperationException("Tubing data is required to build the pipe network.");
        }

        var nodes = new List<PipeNode>();
        var equipmentMap = new Dictionary<int, NodeEquipmentBuilder>();
        var nodeId = 1;

        var tubingSections = request.Well.Tubing
            .OrderBy(section => section.TopDepthMd)
            .ToList();

        var wellheadElevation = request.Well.Wellhead.ElevationMeters;
        var tvdRatio = request.Well.TrueVerticalDepthMd / request.Well.TotalMeasuredDepthMd;

        foreach (var section in tubingSections)
        {
            var current = section.TopDepthMd;
            while (current < section.BottomDepthMd)
            {
                var end = Math.Min(section.BottomDepthMd, current + segmentLength);
                var startTvd = current * tvdRatio;
                var endTvd = end * tvdRatio;
                var startElevation = wellheadElevation - startTvd;
                var endElevation = wellheadElevation - endTvd;
                var elevationChange = endElevation - startElevation;
                var elevation = (startElevation + endElevation) / 2m;

                var geometry = new PipeGeometry(
                    PipeNodeType.Tubing,
                    end - current,
                    section.InnerDiameterIn,
                    section.OuterDiameterIn,
                    section.RoughnessMm,
                    elevationChange,
                    section.Grade);

                var node = new PipeNode(
                    nodeId,
                    PipeNodeType.Tubing,
                    current,
                    end,
                    startTvd,
                    endTvd,
                    elevation,
                    geometry,
                    new InitialConditions(null, null),
                    NodeEquipmentBuilder.Empty(),
                    null,
                    null);

                nodes.Add(node);
                equipmentMap[nodeId] = new NodeEquipmentBuilder();

                nodeId++;
                current = end;
            }
        }

        var flowline = request.SurfaceEquipment.Flowline;
        if (flowline.LengthMeters > 0m)
        {
            var flowlineStartMd = request.Well.TotalMeasuredDepthMd;
            var current = 0m;
            while (current < flowline.LengthMeters)
            {
                var endOffset = Math.Min(flowline.LengthMeters, current + segmentLength);
                var startElevation = wellheadElevation + (current / flowline.LengthMeters) * flowline.ElevationChangeMeters;
                var endElevation = wellheadElevation + (endOffset / flowline.LengthMeters) * flowline.ElevationChangeMeters;
                var elevationChange = endElevation - startElevation;
                var elevation = (startElevation + endElevation) / 2m;

                var startTvd = wellheadElevation - startElevation;
                var endTvd = wellheadElevation - endElevation;

                var geometry = new PipeGeometry(
                    PipeNodeType.Flowline,
                    endOffset - current,
                    flowline.InnerDiameterIn,
                    null,
                    flowline.RoughnessMm,
                    elevationChange,
                    null);

                var node = new PipeNode(
                    nodeId,
                    PipeNodeType.Flowline,
                    flowlineStartMd + current,
                    flowlineStartMd + endOffset,
                    startTvd,
                    endTvd,
                    elevation,
                    geometry,
                    new InitialConditions(null, null),
                    NodeEquipmentBuilder.Empty(),
                    null,
                    null);

                nodes.Add(node);
                equipmentMap[nodeId] = new NodeEquipmentBuilder();

                nodeId++;
                current = endOffset;
            }
        }

        nodes = LinkNodes(nodes);

        ApplyInitialConditions(nodes, request, tubingSections, wellheadElevation);
        ApplyEquipment(nodes, request, equipmentMap);

        return new PipeNetwork(nodes, nodes.First().Id, nodes.Last().Id);
    }

    private static List<PipeNode> LinkNodes(IReadOnlyList<PipeNode> nodes)
    {
        var linked = new List<PipeNode>(nodes.Count);
        for (var i = 0; i < nodes.Count; i++)
        {
            var previous = i > 0 ? nodes[i - 1].Id : (int?)null;
            var next = i < nodes.Count - 1 ? nodes[i + 1].Id : (int?)null;
            linked.Add(nodes[i] with { PreviousNodeId = previous, NextNodeId = next });
        }

        return linked;
    }

    private static void ApplyInitialConditions(
        IList<PipeNode> nodes,
        SimulationRequest request,
        IReadOnlyList<WellStringSection> tubingSections,
        decimal wellheadElevation)
    {
        if (nodes.Count == 0)
        {
            return;
        }

        var surfaceNodeIndex = nodes
            .Select((node, index) => new { node, index })
            .First(entry => entry.node.NodeType == PipeNodeType.Tubing).index;

        nodes[surfaceNodeIndex] = nodes[surfaceNodeIndex] with
        {
            Initial = new InitialConditions(
                request.Well.Wellhead.TubingHeadPressureKpa,
                request.Environment.AmbientTemperatureC)
        };

        var deepestTubingDepth = tubingSections.Max(section => section.BottomDepthMd);
        var bottomNodeIndex = nodes
            .Select((node, index) => new { node, index })
            .Where(entry => entry.node.NodeType == PipeNodeType.Tubing)
            .OrderByDescending(entry => entry.node.EndMeasuredDepth)
            .First(entry => entry.node.EndMeasuredDepth <= deepestTubingDepth).index;

        nodes[bottomNodeIndex] = nodes[bottomNodeIndex] with
        {
            Initial = new InitialConditions(
                request.Reservoir.PressureKpa,
                request.Reservoir.TemperatureC)
        };
    }

    private static void ApplyEquipment(
        IList<PipeNode> nodes,
        SimulationRequest request,
        IDictionary<int, NodeEquipmentBuilder> equipmentMap)
    {
        if (nodes.Count == 0)
        {
            return;
        }

        var surfaceNodeIndex = nodes
            .Select((node, index) => new { node, index })
            .First(entry => entry.node.NodeType == PipeNodeType.Flowline || entry.node.NodeType == PipeNodeType.Tubing)
            .index;

        equipmentMap[nodes[surfaceNodeIndex].Id].Choke = request.SurfaceEquipment.Choke;
        equipmentMap[nodes[surfaceNodeIndex].Id].Separator = request.SurfaceEquipment.Separator;

        if (request.ArtificialLift?.Esp is not null)
        {
            var espNodeId = FindNodeByDepth(nodes, request.ArtificialLift.Esp.PumpDepthMd);
            if (espNodeId.HasValue)
            {
                equipmentMap[espNodeId.Value].Esp = request.ArtificialLift.Esp;
            }
        }

        if (request.ArtificialLift?.GasLift is not null)
        {
            foreach (var valve in request.ArtificialLift.GasLift.Valves)
            {
                var nodeId = FindNodeByDepth(nodes, valve.DepthMd);
                if (nodeId.HasValue)
                {
                    equipmentMap[nodeId.Value].GasLiftValves.Add(valve);
                }
            }
        }

        for (var i = 0; i < nodes.Count; i++)
        {
            var equipment = equipmentMap[nodes[i].Id].ToRecord();
            nodes[i] = nodes[i] with { Equipment = equipment };
        }
    }

    private static int? FindNodeByDepth(IList<PipeNode> nodes, decimal depthMd)
    {
        var node = nodes.FirstOrDefault(n =>
            n.NodeType == PipeNodeType.Tubing &&
            depthMd >= n.StartMeasuredDepth &&
            depthMd <= n.EndMeasuredDepth);

        return node?.Id;
    }

    private sealed class NodeEquipmentBuilder
    {
        public EspData? Esp { get; set; }
        public List<GasLiftValve> GasLiftValves { get; } = new();
        public ChokeData? Choke { get; set; }
        public SeparatorData? Separator { get; set; }

        public static NodeEquipment Empty() => new(null, Array.Empty<GasLiftValve>(), null, null);

        public NodeEquipment ToRecord()
        {
            return new NodeEquipment(Esp, GasLiftValves, Choke, Separator);
        }
    }
}
