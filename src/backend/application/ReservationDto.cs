namespace SmartCoworking.Booking.Application.Reservations;

public sealed record ReservationDto(
    Guid Id,
    Guid ResourceId,
    Guid UserId,
    DateTime StartUtc,
    DateTime EndUtc,
    decimal TotalPrice,
    decimal PenaltyAmount,
    string Currency,
    string Status);