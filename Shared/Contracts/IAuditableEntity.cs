namespace TollSystem.Shared.Contracts;

public interface IAuditableEntity
{
    string? CreatedBy { get; set; }
    DateTimeOffset CreatedOnUtc { get; set; }
    string? LastModifiedBy { get; set; }
    DateTimeOffset LastModifiedOnUtc { get; set; }
}
