using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.RescheduleReservation;

public sealed record RescheduleReservationCommandRequest(
    Guid ReservationId,
    DateTime NewStartUtc,
    DateTime NewEndUtc) : IRequest<Result>;