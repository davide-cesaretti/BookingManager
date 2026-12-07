using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.DeleteReservation;

public sealed record DeleteReservationCommandRequest(Guid ReservationId) : IRequest<Result>;