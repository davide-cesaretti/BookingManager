using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.ConfirmReservation;

public sealed class ConfirmReservationCommandHandler(IReservationRepository repository)
    : IRequestHandler<ConfirmReservationCommandRequest, Result>
{
    public async Task<Result> Handle(
        ConfirmReservationCommandRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(request.ReservationId, cancellationToken);
        if (reservation is null)
            return Result.Failure(Error.NotFound("Reservation.NotFound", "Prenotazione non trovata."));

        var result = reservation.Confirm();
        if (result.IsFailure)
            return result;

        repository.Update(reservation);

        return Result.Success();
    }
}