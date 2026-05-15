using Microsoft.EntityFrameworkCore;
using TollSystem.Shared;
using TollSystem.Shared.Enums;
using TollSystem.TollManagement.Entities;

namespace TollSystem.Infrastructure.Data;

public static class SeedData
{
    /// <summary>Same as <see cref="WellKnownTollPlazaIds.DevelopmentSeedPlazaId"/> (seed data + default tenant scope).</summary>
    public static readonly Guid DefaultTollPlazaId = WellKnownTollPlazaIds.DevelopmentSeedPlazaId;

    public static async Task ApplyAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (!await db.TollPlazas.AnyAsync(cancellationToken))
        {
            var now = DateTimeOffset.UtcNow;
            var plaza = new TollPlaza
            {
                Id = DefaultTollPlazaId,
                Name = "Main Gate Plaza",
                Location = "Highway NH-1, Sample City",
                CreatedOnUtc = now,
                LastModifiedOnUtc = now,
                IsDeleted = false,
            };

            await db.TollPlazas.AddAsync(plaza, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }

        if (!await db.TollLogs.AnyAsync(cancellationToken))
        {
            var timestamp = DateTimeOffset.UtcNow;
            var sample = new TollLog
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                TollPlazaId = DefaultTollPlazaId,
                LicensePlate = "DEMO-1234",
                VehicleType = VehicleType.Car,
                TollFee = 5m,
                Status = TollStatus.Completed,
                IsOfficialVehicle = false,
                DetectionSource = DetectionSource.Manual,
                CreatedOnUtc = timestamp,
                LastModifiedOnUtc = timestamp,
                IsDeleted = false,
            };

            await db.TollLogs.AddAsync(sample, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
