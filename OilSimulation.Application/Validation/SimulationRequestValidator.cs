using System;
using FluentValidation;
using OilSimulation.Domain.Models;

namespace OilSimulation.Application.Validation;

public sealed class SimulationRequestValidator : AbstractValidator<SimulationRequest>
{
    public SimulationRequestValidator()
    {
        RuleFor(request => request.RequestId)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(request => request.RequestedAt)
            .Must(value => value > DateTimeOffset.MinValue)
            .WithMessage("RequestedAt must be a valid timestamp.");

        RuleFor(request => request.Reservoir)
            .NotNull()
            .SetValidator(new ReservoirDataValidator());

        RuleFor(request => request.Fluid)
            .NotNull()
            .SetValidator(new FluidDataValidator());

        RuleFor(request => request.Well)
            .NotNull()
            .SetValidator(new WellDataValidator());

        RuleFor(request => request.SurfaceEquipment)
            .NotNull()
            .SetValidator(new SurfaceEquipmentDataValidator());

        RuleFor(request => request.ArtificialLift!)
            .SetValidator(new ArtificialLiftDataValidator())
            .When(request => request.ArtificialLift is not null);

        RuleFor(request => request.Models)
            .NotNull()
            .SetValidator(new ModelConfigurationValidator());

        RuleFor(request => request.Constraints)
            .NotNull()
            .SetValidator(new OperationalConstraintsValidator());

        RuleFor(request => request.Environment)
            .NotNull()
            .SetValidator(new EnvironmentalConditionsValidator());

        RuleFor(request => request.Discretization)
            .NotNull()
            .SetValidator(new DiscretizationSettingsValidator());
    }
}

public sealed class ReservoirDataValidator : AbstractValidator<ReservoirData>
{
    public ReservoirDataValidator()
    {
        RuleFor(data => data.Name).NotEmpty().MaximumLength(120);
        RuleFor(data => data.Field).NotEmpty().MaximumLength(120);
        RuleFor(data => data.Formation).NotEmpty().MaximumLength(120);
        RuleFor(data => data.DepthTopMd).GreaterThan(0m);
        RuleFor(data => data.DepthBottomMd)
            .GreaterThan(data => data.DepthTopMd);
        RuleFor(data => data.TemperatureC).InclusiveBetween(10m, 300m);
        RuleFor(data => data.PressureKpa).GreaterThan(100m);
        RuleFor(data => data.PorosityFraction).InclusiveBetween(0.01m, 0.6m);
        RuleFor(data => data.PermeabilityMd).GreaterThan(0m);
        RuleFor(data => data.WaterSaturationFraction).InclusiveBetween(0m, 1m);
        RuleFor(data => data.GasOilContactDepthMd)
            .GreaterThanOrEqualTo(data => data.DepthTopMd)
            .LessThanOrEqualTo(data => data.DepthBottomMd);
        RuleFor(data => data.OilWaterContactDepthMd)
            .GreaterThanOrEqualTo(data => data.DepthTopMd)
            .LessThanOrEqualTo(data => data.DepthBottomMd);
        RuleFor(data => data)
            .Must(data => data.GasOilContactDepthMd < data.OilWaterContactDepthMd)
            .WithMessage("Gas-oil contact must be above oil-water contact.");
        RuleFor(data => data.InitialGasOilRatioScfPerStb).GreaterThan(0m);
    }
}

public sealed class FluidDataValidator : AbstractValidator<FluidData>
{
    public FluidDataValidator()
    {
        RuleFor(data => data.OilApiGravity).InclusiveBetween(5m, 60m);
        RuleFor(data => data.OilViscosityCp).GreaterThan(0m);
        RuleFor(data => data.GasSpecificGravity).InclusiveBetween(0.55m, 1.5m);
        RuleFor(data => data.WaterSalinityPpm).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.WaterViscosityCp).GreaterThan(0m);
        RuleFor(data => data.OilFormationVolumeFactorRbPerStb).GreaterThan(0m);
        RuleFor(data => data.GasFormationVolumeFactorRbPerMscf).GreaterThan(0m);
        RuleFor(data => data.BubblePointPressureKpa).GreaterThan(0m);
        RuleFor(data => data.SolutionGasOilRatioScfPerStb).GreaterThan(0m);
        RuleFor(data => data.CompressibilityOilPerKpa).GreaterThan(0m);
        RuleFor(data => data.CompressibilityWaterPerKpa).GreaterThan(0m);
    }
}

public sealed class WellDataValidator : AbstractValidator<WellData>
{
    public WellDataValidator()
    {
        RuleFor(data => data.Name).NotEmpty().MaximumLength(120);
        RuleFor(data => data.ApiNumber).NotEmpty().MaximumLength(32);
        RuleFor(data => data.TotalMeasuredDepthMd).GreaterThan(0m);
        RuleFor(data => data.TrueVerticalDepthMd)
            .GreaterThan(0m)
            .LessThanOrEqualTo(data => data.TotalMeasuredDepthMd);
        RuleFor(data => data.KickOffPointMd)
            .GreaterThanOrEqualTo(0m)
            .LessThanOrEqualTo(data => data.TotalMeasuredDepthMd);
        RuleFor(data => data.BuildRateDegPer100m).GreaterThanOrEqualTo(0m);

        RuleFor(data => data.Wellhead)
            .NotNull()
            .SetValidator(new WellheadDataValidator());

        RuleFor(data => data.Casing)
            .NotNull()
            .NotEmpty();

        RuleForEach(data => data.Casing)
            .SetValidator(new WellStringSectionValidator());

        RuleFor(data => data.Tubing)
            .NotNull()
            .NotEmpty();

        RuleForEach(data => data.Tubing)
            .SetValidator(new WellStringSectionValidator());

        RuleFor(data => data.Completion)
            .NotNull()
            .SetValidator(new WellCompletionDataValidator());
    }
}

public sealed class WellheadDataValidator : AbstractValidator<WellheadData>
{
    public WellheadDataValidator()
    {
        RuleFor(data => data.ElevationMeters).GreaterThanOrEqualTo(-500m);
        RuleFor(data => data.TubingHeadPressureKpa).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.CasingHeadPressureKpa).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.TreeType).NotEmpty().MaximumLength(80);
    }
}

public sealed class WellStringSectionValidator : AbstractValidator<WellStringSection>
{
    public WellStringSectionValidator()
    {
        RuleFor(data => data.TopDepthMd).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.BottomDepthMd)
            .GreaterThan(data => data.TopDepthMd);
        RuleFor(data => data.OuterDiameterIn).GreaterThan(0m);
        RuleFor(data => data.InnerDiameterIn)
            .GreaterThan(0m)
            .LessThan(data => data.OuterDiameterIn);
        RuleFor(data => data.RoughnessMm).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.WeightLbsPerFt).GreaterThan(0m);
        RuleFor(data => data.Grade).NotEmpty().MaximumLength(40);
    }
}

public sealed class WellCompletionDataValidator : AbstractValidator<WellCompletionData>
{
    public WellCompletionDataValidator()
    {
        RuleFor(data => data.CompletionType).NotEmpty().MaximumLength(80);
        RuleFor(data => data.Perforations)
            .NotNull()
            .NotEmpty();
        RuleForEach(data => data.Perforations)
            .SetValidator(new PerforationIntervalValidator());
        RuleFor(data => data.SkinFactor).InclusiveBetween(-10m, 50m);
        RuleFor(data => data.ProductivityIndexStbPerDayPerKpa).GreaterThan(0m);
    }
}

public sealed class PerforationIntervalValidator : AbstractValidator<PerforationInterval>
{
    public PerforationIntervalValidator()
    {
        RuleFor(data => data.TopMd).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.BottomMd)
            .GreaterThan(data => data.TopMd);
        RuleFor(data => data.ShotDensitySpf).GreaterThan(0m);
        RuleFor(data => data.PhasingDegrees).InclusiveBetween(0m, 360m);
    }
}

public sealed class SurfaceEquipmentDataValidator : AbstractValidator<SurfaceEquipmentData>
{
    public SurfaceEquipmentDataValidator()
    {
        RuleFor(data => data.Separator)
            .NotNull()
            .SetValidator(new SeparatorDataValidator());
        RuleFor(data => data.Choke)
            .NotNull()
            .SetValidator(new ChokeDataValidator());
        RuleFor(data => data.Flowline)
            .NotNull()
            .SetValidator(new FlowlineDataValidator());
    }
}

public sealed class SeparatorDataValidator : AbstractValidator<SeparatorData>
{
    public SeparatorDataValidator()
    {
        RuleFor(data => data.SeparatorType).NotEmpty().MaximumLength(80);
        RuleFor(data => data.OperatingPressureKpa).GreaterThan(0m);
        RuleFor(data => data.OperatingTemperatureC).InclusiveBetween(-20m, 200m);
        RuleFor(data => data.LiquidResidenceTimeMin).GreaterThan(0m);
        RuleFor(data => data.GasCapacityMscfPerDay).GreaterThan(0m);
    }
}

public sealed class ChokeDataValidator : AbstractValidator<ChokeData>
{
    public ChokeDataValidator()
    {
        RuleFor(data => data.Cv).GreaterThan(0m);
        RuleFor(data => data.OpeningFraction).InclusiveBetween(0m, 1m);
        RuleFor(data => data.UpstreamPressureKpa).GreaterThan(0m);
        RuleFor(data => data.DownstreamPressureKpa).GreaterThanOrEqualTo(0m);
        RuleFor(data => data)
            .Must(data => data.UpstreamPressureKpa >= data.DownstreamPressureKpa)
            .WithMessage("Upstream pressure must be greater than downstream pressure.");
    }
}

public sealed class FlowlineDataValidator : AbstractValidator<FlowlineData>
{
    public FlowlineDataValidator()
    {
        RuleFor(data => data.LengthMeters).GreaterThan(0m);
        RuleFor(data => data.InnerDiameterIn).GreaterThan(0m);
        RuleFor(data => data.RoughnessMm).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.ElevationChangeMeters).InclusiveBetween(-5000m, 5000m);
        RuleFor(data => data.AmbientTemperatureC).InclusiveBetween(-40m, 80m);
    }
}

public sealed class ArtificialLiftDataValidator : AbstractValidator<ArtificialLiftData>
{
    public ArtificialLiftDataValidator()
    {
        RuleFor(data => data.Type).IsInEnum();
        RuleFor(data => data)
            .Must(data =>
                (data.Type == ArtificialLiftType.Esp && data.Esp is not null && data.GasLift is null) ||
                (data.Type == ArtificialLiftType.GasLift && data.GasLift is not null && data.Esp is null))
            .WithMessage("Specify only one artificial lift system (ESP or Gas Lift).");

        When(data => data.Esp is not null, () =>
        {
            RuleFor(data => data.Esp!).SetValidator(new EspDataValidator());
        });

        When(data => data.GasLift is not null, () =>
        {
            RuleFor(data => data.GasLift!).SetValidator(new GasLiftDataValidator());
        });
    }
}

public sealed class EspDataValidator : AbstractValidator<EspData>
{
    public EspDataValidator()
    {
        RuleFor(data => data.PumpDepthMd).GreaterThan(0m);
        RuleFor(data => data.MotorPowerHp).GreaterThan(0m);
        RuleFor(data => data.Stages).GreaterThan(0);
        RuleFor(data => data.FrequencyHz).GreaterThan(0m);
        RuleFor(data => data.PumpIntakePressureKpa).GreaterThan(0m);
        RuleFor(data => data.PumpDischargePressureKpa)
            .GreaterThan(data => data.PumpIntakePressureKpa);
        RuleFor(data => data.MaxOperatingTemperatureC).GreaterThan(0m);
    }
}

public sealed class GasLiftDataValidator : AbstractValidator<GasLiftData>
{
    public GasLiftDataValidator()
    {
        RuleFor(data => data.InjectionGasSpecificGravity).InclusiveBetween(0.55m, 1.5m);
        RuleFor(data => data.InjectionPressureKpa).GreaterThan(0m);
        RuleFor(data => data.InjectionTemperatureC).InclusiveBetween(-20m, 200m);
        RuleFor(data => data.InjectionRateMscfPerDay).GreaterThan(0m);
        RuleFor(data => data.Valves)
            .NotNull()
            .NotEmpty();
        RuleForEach(data => data.Valves)
            .SetValidator(new GasLiftValveValidator());
    }
}

public sealed class GasLiftValveValidator : AbstractValidator<GasLiftValve>
{
    public GasLiftValveValidator()
    {
        RuleFor(data => data.DepthMd).GreaterThan(0m);
        RuleFor(data => data.PortSizeIn).GreaterThan(0m);
        RuleFor(data => data.ClosingPressureKpa).GreaterThan(0m);
    }
}

public sealed class ModelConfigurationValidator : AbstractValidator<ModelConfiguration>
{
    public ModelConfigurationValidator()
    {
        RuleFor(data => data.Inflow)
            .NotNull()
            .SetValidator(new ModelSelectionValidator());
        RuleFor(data => data.Wellbore)
            .NotNull()
            .SetValidator(new ModelSelectionValidator());
        RuleFor(data => data.Pvt)
            .NotNull()
            .SetValidator(new ModelSelectionValidator());
        RuleFor(data => data.Thermal)
            .NotNull()
            .SetValidator(new ModelSelectionValidator());
        RuleFor(data => data.Surface)
            .NotNull()
            .SetValidator(new ModelSelectionValidator());
        RuleFor(data => data.Options)
            .NotNull()
            .SetValidator(new SimulationOptionsValidator());
    }
}

public sealed class ModelSelectionValidator : AbstractValidator<ModelSelection>
{
    public ModelSelectionValidator()
    {
        RuleFor(data => data.Name).NotEmpty().MaximumLength(120);
        RuleFor(data => data.Parameters)
            .NotNull()
            .NotEmpty();
        RuleForEach(data => data.Parameters)
            .SetValidator(new ModelParameterValidator());
    }
}

public sealed class ModelParameterValidator : AbstractValidator<ModelParameter>
{
    public ModelParameterValidator()
    {
        RuleFor(data => data.Name).NotEmpty().MaximumLength(80);
        RuleFor(data => data.Unit).NotEmpty().MaximumLength(40);
        RuleFor(data => data.Value).GreaterThanOrEqualTo(0m);
    }
}

public sealed class SimulationOptionsValidator : AbstractValidator<SimulationOptions>
{
    public SimulationOptionsValidator()
    {
        RuleFor(data => data.MaxIterations).InclusiveBetween(1, 1000);
        RuleFor(data => data.ConvergenceTolerance).InclusiveBetween(0.0000001m, 1m);
        RuleFor(data => data.TimeStepSeconds).GreaterThan(0);
    }
}

public sealed class OperationalConstraintsValidator : AbstractValidator<OperationalConstraints>
{
    public OperationalConstraintsValidator()
    {
        RuleFor(data => data.MinWellheadPressureKpa).GreaterThanOrEqualTo(0m);
        RuleFor(data => data.MaxWellheadPressureKpa)
            .GreaterThanOrEqualTo(data => data.MinWellheadPressureKpa);
        RuleFor(data => data.MaxBottomholePressureKpa).GreaterThan(0m);
        RuleFor(data => data.MaxLiquidRateStbPerDay).GreaterThan(0m);
        RuleFor(data => data.MaxGasRateMscfPerDay).GreaterThan(0m);
        RuleFor(data => data.MaxWaterCutFraction).InclusiveBetween(0m, 1m);
        RuleFor(data => data.MinTemperatureC).GreaterThan(-50m);
        RuleFor(data => data.MaxTemperatureC)
            .GreaterThan(data => data.MinTemperatureC);
    }
}

public sealed class EnvironmentalConditionsValidator : AbstractValidator<EnvironmentalConditions>
{
    public EnvironmentalConditionsValidator()
    {
        RuleFor(data => data.AmbientTemperatureC).InclusiveBetween(-50m, 70m);
        RuleFor(data => data.SurfacePressureKpa).GreaterThan(50m);
        RuleFor(data => data.GeothermalGradientCPer100m).GreaterThan(0m);
    }
}

public sealed class DiscretizationSettingsValidator : AbstractValidator<DiscretizationSettings>
{
    public DiscretizationSettingsValidator()
    {
        RuleFor(data => data.SegmentLengthMeters).GreaterThan(0m);
    }
}
