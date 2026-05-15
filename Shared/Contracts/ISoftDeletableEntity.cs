namespace TollSystem.Shared.Contracts;

public interface ISoftDeletableEntity
{
    bool IsDeleted { get; set; }

    DateTimeOffset? DeletedOnUtc { get; set; }

    string? DeletedBy { get; set; }
}
