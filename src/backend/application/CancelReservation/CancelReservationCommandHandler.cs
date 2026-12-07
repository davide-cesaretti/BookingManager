using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.CancelReservation;

public sealed class CancelReservationCommandHandler(IReservationRepository repository)
    : IRequestHandler<CancelReservationCommandRequest, Result>
{
    public async Task<Result> Handle(
        CancelReservationCommandRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(request.ReservationId, cancellationToken);
        if (reservation is null)
            return Result.Failure(Error.NotFound("Reservation.NotFound", "Prenotazione non trovata."));

        var result = reservation.Cancel(DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        repository.Update(reservation);

        return Result.Success();
    }
}