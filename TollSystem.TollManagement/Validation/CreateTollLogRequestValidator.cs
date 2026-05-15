using FluentValidation;
using TollSystem.Shared.Enums;
using TollSystem.TollManagement.DTOs;

namespace TollSystem.TollManagement.Validation;

public sealed class CreateTollLogRequestValidator : AbstractValidator<CreateTollLogRequest>
{
    public const int LicensePlateMaxLength = 32;

    public CreateTollLogRequestValidator()
    {
        RuleFor(x => x.LicensePlate)
            .NotEmpty()
            .MaximumLength(LicensePlateMaxLength);

        RuleFor(x => x.VehicleType)
            .Must(v => v is VehicleType.Car or VehicleType.Motorcycle or VehicleType.Truck)
            .WithMessage("Vehicle type must be Car, Motorcycle, or Truck.");
    }
}
