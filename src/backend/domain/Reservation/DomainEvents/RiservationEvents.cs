using Virus.SharedKernel;

namespace SmartCoworking.Booking.Domain.Reservations;

public sealed class ReservationCreatedDomainEvent(
    Guid reservationId,
    Guid resourceId,
    Guid userId) : DomainEvent
{
    public Guid ReservationId { get; } = reservationId;
    public Guid ResourceId { get; } = resourceId;
    public Guid UserId { get; } = userId;
}

public sealed class ReservationConfirmedDomainEvent(
    Guid reservationId,
    Guid userId,
    DateTime startUtc,
    DateTime endUtc) : DomainEvent
{
    public Guid ReservationId { get; } = reservationId;
    public Guid UserId { get; } = userId;
    public DateTime StartUtc { get; } = startUtc;
    public DateTime EndUtc { get; } = endUtc;
}

public sealed class ReservationCancelledDomainEvent(
    Guid reservationId,
    Guid userId,
    decimal penaltyAmount,
    string currency) : DomainEvent
{
    public Guid ReservationId { get; } = reservationId;
    public Guid UserId { get; } = userId;
    public decimal PenaltyAmount { get; } = penaltyAmount;
    public string Currency { get; } = currency;
}

public sealed class ReservationRescheduledDomainEvent(
    Guid reservationId,
    Guid userId,
    DateTime oldStartUtc,
    DateTime oldEndUtc,
    DateTime newStartUtc,
    DateTime newEndUtc,
    decimal penaltyAmount,
    string currency) : DomainEvent
{
    public Guid ReservationId { get; } = reservationId;
    public Guid UserId { get; } = userId;
    public DateTime OldStartUtc { get; } = oldStartUtc;
    public DateTime OldEndUtc { get; } = oldEndUtc;
    public DateTime NewStartUtc { get; } = newStartUtc;
    public DateTime NewEndUtc { get; } = newEndUtc;
    public decimal PenaltyAmount { get; } = penaltyAmount;
    public string Currency { get; } = currency;
}
