using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.CreateReservation;

public sealed record CreateReservationCommandRequest(
    Guid ResourceId,
    Guid UserId,
    DateTime StartUtc,
    DateTime EndUtc,
    decimal TotalPrice,
    string Currency = "EUR") : IRequest<Result<Guid>>;