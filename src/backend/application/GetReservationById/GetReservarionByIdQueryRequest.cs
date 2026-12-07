using MediatR;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.GetReservationById;

public sealed record GetReservationByIdQueryRequest(Guid ReservationId) : IRequest<Result<ReservationDto>>;