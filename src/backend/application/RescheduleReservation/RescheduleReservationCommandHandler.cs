using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.RescheduleReservation;

public sealed class RescheduleReservationCommandHandler(IReservationRepository repository)
    : IRequestHandler<RescheduleReservationCommandRequest, Result>
{
    public async Task<Result> Handle(
        RescheduleReservationCommandRequest request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByIdAsync(request.ReservationId, cancellationToken);
        if (reservation is null)
            return Result.Failure(Error.NotFound("Reservation.NotFound", "Prenotazione non trovata."));

        var newTimeSlotResult = TimeSlot.Create(request.NewStartUtc, request.NewEndUtc);
        if (newTimeSlotResult.IsFailure)
            return Result.Failure(newTimeSlotResult.Error);

        var hasOverlap = await repository.HasOverlappingReservationAsync(
            reservation.ResourceId,
            newTimeSlotResult.Value,
            excludeReservationId: reservation.Id,
            cancellationToken: cancellationToken);

        if (hasOverlap)
            return Result.Failure(ReservationErrors.TimeSlotOverlapping);

        var result = reservation.Reschedule(newTimeSlotResult.Value, DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        repository.Update(reservation);

        return Result.Success();
    }
}