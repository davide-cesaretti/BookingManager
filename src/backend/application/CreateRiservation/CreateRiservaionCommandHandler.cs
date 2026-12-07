using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.CreateReservation;

public sealed class CreateReservationCommandHandler(IReservationRepository repository)
    : IRequestHandler<CreateReservationCommandRequest, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateReservationCommandRequest request,
        CancellationToken cancellationToken)
    {
        var timeSlotResult = TimeSlot.Create(request.StartUtc, request.EndUtc);
        if (timeSlotResult.IsFailure)
            return Result.Failure<Guid>(timeSlotResult.Error);

        var hasOverlap = await repository.HasOverlappingReservationAsync(
            request.ResourceId,
            timeSlotResult.Value,
            cancellationToken: cancellationToken);

        if (hasOverlap)
            return Result.Failure<Guid>(ReservationErrors.TimeSlotOverlapping);

        var priceResult = Money.Create(request.TotalPrice, request.Currency);
        if (priceResult.IsFailure)
            return Result.Failure<Guid>(priceResult.Error);

        var reservationResult = Reservation.Create(
            request.ResourceId,
            request.UserId,
            timeSlotResult.Value,
            priceResult.Value,
            DateTime.UtcNow);

        if (reservationResult.IsFailure)
            return Result.Failure<Guid>(reservationResult.Error);

        repository.Add(reservationResult.Value);

        return Result.Success(reservationResult.Value.Id);
    }
}