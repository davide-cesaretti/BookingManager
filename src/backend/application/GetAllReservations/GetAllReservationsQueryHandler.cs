using MediatR;
using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations.GetAllReservations;

public sealed class GetAllReservationsQueryHandler(IReservationRepository repository)
    : IRequestHandler<GetAllReservationsQueryRequest, Result<IReadOnlyList<ReservationDto>>>
{
    public async Task<Result<IReadOnlyList<ReservationDto>>> Handle(
        GetAllReservationsQueryRequest request,
        CancellationToken cancellationToken)
    {
        var reservations = await repository.GetAllAsync(cancellationToken);
        return Result.Success(reservations.ToDtoList());
    }
}