using System;
using System.Collections.Generic;

namespace OilSimulation.Domain.Models;

public sealed record SimulationRequest(
    string RequestId,
    DateTimeOffset RequestedAt,
    ReservoirData Reservoir,
    FluidData Fluid,
    WellData Well,
    SurfaceEquipmentData SurfaceEquipment,
    ArtificialLiftData? ArtificialLift,
    ModelConfiguration Models,
    OperationalConstraints Constraints,
    EnvironmentalConditions Environment,
    DiscretizationSettings Discretization);

public sealed record ReservoirData(
    string Name,
    string Field,
    string Formation,
    decimal DepthTopMd,
    decimal DepthBottomMd,
    decimal TemperatureC,
    decimal PressureKpa,
    decimal PorosityFraction,
    decimal PermeabilityMd,
    decimal WaterSaturationFraction,
    decimal GasOilContactDepthMd,
    decimal OilWaterContactDepthMd,
    decimal InitialGasOilRatioScfPerStb);

public sealed record FluidData(
    decimal OilApiGravity,
    decimal OilViscosityCp,
    decimal GasSpecificGravity,
    decimal WaterSalinityPpm,
    decimal WaterViscosityCp,
    decimal OilFormationVolumeFactorRbPerStb,
    decimal GasFormationVolumeFactorRbPerMscf,
    decimal BubblePointPressureKpa,
    decimal SolutionGasOilRatioScfPerStb,
    decimal CompressibilityOilPerKpa,
    decimal CompressibilityWaterPerKpa);

public sealed record WellData(
    string Name,
    string ApiNumber,
    bool IsHorizontal,
    decimal TotalMeasuredDepthMd,
    decimal TrueVerticalDepthMd,
    decimal KickOffPointMd,
    decimal BuildRateDegPer100m,
    WellheadData Wellhead,
    IReadOnlyList<WellStringSection> Casing,
    IReadOnlyList<WellStringSection> Tubing,
    WellCompletionData Completion);

public sealed record WellheadData(
    decimal ElevationMeters,
    decimal TubingHeadPressureKpa,
    decimal CasingHeadPressureKpa,
    string TreeType);

public sealed record WellStringSection(
    decimal TopDepthMd,
    decimal BottomDepthMd,
    decimal OuterDiameterIn,
    decimal InnerDiameterIn,
    decimal RoughnessMm,
    decimal WeightLbsPerFt,
    string Grade);

public sealed record WellCompletionData(
    string CompletionType,
    IReadOnlyList<PerforationInterval> Perforations,
    decimal SkinFactor,
    decimal ProductivityIndexStbPerDayPerKpa);

public sealed record PerforationInterval(
    decimal TopMd,
    decimal BottomMd,
    decimal ShotDensitySpf,
    decimal PhasingDegrees);

public sealed record SurfaceEquipmentData(
    SeparatorData Separator,
    ChokeData Choke,
    FlowlineData Flowline);

public sealed record SeparatorData(
    string SeparatorType,
    decimal OperatingPressureKpa,
    decimal OperatingTemperatureC,
    decimal LiquidResidenceTimeMin,
    decimal GasCapacityMscfPerDay);

public sealed record ChokeData(
    decimal Cv,
    decimal OpeningFraction,
    decimal UpstreamPressureKpa,
    decimal DownstreamPressureKpa);

public sealed record FlowlineData(
    decimal LengthMeters,
    decimal InnerDiameterIn,
    decimal RoughnessMm,
    decimal ElevationChangeMeters,
    decimal AmbientTemperatureC);

public sealed record ArtificialLiftData(
    ArtificialLiftType Type,
    EspData? Esp,
    GasLiftData? GasLift);

public enum ArtificialLiftType
{
    Esp = 1,
    GasLift = 2
}

public sealed record EspData(
    decimal PumpDepthMd,
    decimal MotorPowerHp,
    int Stages,
    decimal FrequencyHz,
    decimal PumpIntakePressureKpa,
    decimal PumpDischargePressureKpa,
    decimal MaxOperatingTemperatureC,
    bool GasSeparatorEnabled);

public sealed record GasLiftData(
    decimal InjectionGasSpecificGravity,
    decimal InjectionPressureKpa,
    decimal InjectionTemperatureC,
    decimal InjectionRateMscfPerDay,
    IReadOnlyList<GasLiftValve> Valves);

public sealed record GasLiftValve(
    decimal DepthMd,
    decimal PortSizeIn,
    decimal ClosingPressureKpa);

public sealed record ModelConfiguration(
    ModelSelection Inflow,
    ModelSelection Wellbore,
    ModelSelection Pvt,
    ModelSelection Thermal,
    ModelSelection Surface,
    SimulationOptions Options);

public sealed record ModelSelection(
    string Name,
    IReadOnlyList<ModelParameter> Parameters);

public sealed record ModelParameter(
    string Name,
    decimal Value,
    string Unit);

public sealed record SimulationOptions(
    int MaxIterations,
    decimal ConvergenceTolerance,
    int TimeStepSeconds);

public sealed record OperationalConstraints(
    decimal MinWellheadPressureKpa,
    decimal MaxWellheadPressureKpa,
    decimal MaxBottomholePressureKpa,
    decimal MaxLiquidRateStbPerDay,
    decimal MaxGasRateMscfPerDay,
    decimal MaxWaterCutFraction,
    decimal MinTemperatureC,
    decimal MaxTemperatureC);

public sealed record EnvironmentalConditions(
    decimal AmbientTemperatureC,
    decimal SurfacePressureKpa,
    decimal GeothermalGradientCPer100m);

public sealed record DiscretizationSettings(
    decimal SegmentLengthMeters);
