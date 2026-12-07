using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.CancelReservation;

public sealed record CancelReservationCommandRequest(Guid ReservationId) : IRequest<Result>;