using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.GetAllReservations;

public sealed record GetAllReservationsQueryRequest() : IRequest<Result<IReadOnlyList<ReservationDto>>>;