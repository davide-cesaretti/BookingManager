using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.ConfirmReservation;

public sealed record ConfirmReservationCommandRequest(Guid ReservationId) : IRequest<Result>;