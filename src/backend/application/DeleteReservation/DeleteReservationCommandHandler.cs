using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.DeleteReservation;

public sealed class DeleteReservationCommandHandler(IReservationRepository repository)
    : IRequestHandler<DeleteReservationCommandRequest, Result>
{
    public async Task<Result> Handle(
        DeleteReservationCommandRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(request.ReservationId, cancellationToken);
        if (reservation is null)
            return Result.Failure(Error.NotFound("Reservation.NotFound", "Prenotazione non trovata."));

        repository.Delete(reservation);

        return Result.Success();
    }
}