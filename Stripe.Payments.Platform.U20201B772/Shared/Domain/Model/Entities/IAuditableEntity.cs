namespace Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Entities;

/// <summary>
///     Marks an entity as having audit timestamps populated automatically by the persistence layer.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public interface IAuditableEntity
{
    /// <summary>Gets or sets the date and time when the record was created.</summary>
    DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Gets or sets the date and time when the record was last updated.</summary>
    DateTimeOffset? UpdatedAt { get; set; }
}