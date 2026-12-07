using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.GetReservationById;

public sealed class GetReservationByIdQueryHandler(IReservationRepository repository)
    : IRequestHandler<GetReservationByIdQueryRequest, Result<ReservationDto>>
{
    public async Task<Result<ReservationDto>> Handle(
        GetReservationByIdQueryRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(request.ReservationId, cancellationToken);
        if (reservation is null)
            return Result.Failure<ReservationDto>(Error.NotFound("Reservation.NotFound", "Prenotazione non trovata."));

        return Result.Success(reservation.ToDto());
    }
}