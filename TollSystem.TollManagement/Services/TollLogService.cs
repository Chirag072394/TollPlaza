using FluentValidation;
using Microsoft.Extensions.Logging;
using TollSystem.Pricing.Abstraction;
using TollSystem.Shared.Contracts;
using TollSystem.Shared.Enums;
using TollSystem.Shared.Persistence;
using TollSystem.Shared.Tenancy;
using TollSystem.TollManagement.Abstraction;
using TollSystem.TollManagement.DTOs;
using TollSystem.TollManagement.Entities;
using TollSystem.TollManagement.Repositories;
using TollSystem.VehicleDetection.Abstraction;

namespace TollSystem.TollManagement.Services;

public sealed class TollLogService : ITollLogService
{
    private readonly ITollLogRepository _tollLogRepository;
    private readonly ITollPlazaRepository _tollPlazaRepository;
    private readonly ITollFeeCalculator _feeCalculator;
    private readonly IVehicleDetectionService _vehicleDetectionService;
    private readonly ITenantProvider _tenantProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateTollLogRequest> _createValidator;
    private readonly ILogger<TollLogService> _logger;

    public TollLogService(
        ITollLogRepository tollLogRepository,
        ITollPlazaRepository tollPlazaRepository,
        ITollFeeCalculator feeCalculator,
        IVehicleDetectionService vehicleDetectionService,
        ITenantProvider tenantProvider,
        IUnitOfWork unitOfWork,
        IValidator<CreateTollLogRequest> createValidator,
        ILogger<TollLogService> logger)
    {
        _tollLogRepository = tollLogRepository;
        _tollPlazaRepository = tollPlazaRepository;
        _feeCalculator = feeCalculator;
        _vehicleDetectionService = vehicleDetectionService;
        _tenantProvider = tenantProvider;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
        _logger = logger;
    }

    public async Task<TollLogResponse> CreateAsync(CreateTollLogRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var tollPlazaId = await TenantPlazaScope.ResolvePlazaIdForPersistenceAsync(_tenantProvider, cancellationToken);

        var plaza = await _tollPlazaRepository.GetByIdAsync(tollPlazaId, cancellationToken: cancellationToken);
        if (plaza is null)
        {
            throw new KeyNotFoundException($"Toll plaza '{tollPlazaId}' was not found.");
        }

        var fee = _feeCalculator.CalculateFee(request.VehicleType, request.IsOfficialVehicle);
        var detectionSource = await _vehicleDetectionService.GetDetectionSourceAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var entity = new TollLog
        {
            Id = Guid.NewGuid(),
            LicensePlate = request.LicensePlate.Trim(),
            VehicleType = request.VehicleType,
            TollFee = fee,
            Status = TollStatus.Completed,
            IsOfficialVehicle = request.IsOfficialVehicle,
            DetectionSource = detectionSource,
            CreatedOnUtc = now,
            LastModifiedOnUtc = now,
            IsDeleted = false,
        };

        await _tollLogRepository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Recorded toll log {LogId} for plaza {PlazaId} plate {Plate}.", entity.Id, entity.TollPlazaId, entity.LicensePlate);

        return MapToResponse(entity);
    }

    public async Task<IReadOnlyList<TollLogResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var logs = await _tollLogRepository.GetAllAsync(cancellationToken);
        return logs.Select(MapToResponse).ToList();
    }

    private static TollLogResponse MapToResponse(TollLog log)
    {
        return new TollLogResponse
        {
            Id = log.Id,
            LicensePlate = log.LicensePlate,
            VehicleType = log.VehicleType,
            TollFee = log.TollFee,
            Status = log.Status,
            CreatedOnUtc = log.CreatedOnUtc,
            DetectionSource = log.DetectionSource,
            IsOfficialVehicle = log.IsOfficialVehicle,
        };
    }
}
