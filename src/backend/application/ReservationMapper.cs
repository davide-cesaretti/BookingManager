using SmartCoworking.Booking.Domain.Reservations;
using Virus.SharedKernel;

namespace SmartCoworking.Booking.Application.Reservations;

public static class ReservationMapper
{
    // Domain -> DTO
    public static ReservationDto ToDto(this Reservation reservation) => new(
        reservation.Id,
        reservation.ResourceId,
        reservation.UserId,
        reservation.TimeSlot.StartUtc,
        reservation.TimeSlot.EndUtc,
        reservation.TotalPrice.Amount,
        reservation.PenaltyAmount.Amount,
        reservation.TotalPrice.Currency,
        reservation.Status.ToString());

    public static IReadOnlyList<ReservationDto> ToDtoList(this IEnumerable<Reservation> reservations) =>
        reservations.Select(r => r.ToDto()).ToList();

    // DTO -> Domain (Nuova entità)
    public static Result<Reservation> ToDomain(this ReservationDto dto)
    {
        var timeSlotResult = TimeSlot.Create(dto.StartUtc, dto.EndUtc);
        if (timeSlotResult.IsFailure)
            return Result.Failure<Reservation>(timeSlotResult.Error);

        var priceResult = Money.Create(dto.TotalPrice, dto.Currency);
        if (priceResult.IsFailure)
            return Result.Failure<Reservation>(priceResult.Error);

        return Reservation.Create(
            dto.ResourceId,
            dto.UserId,
            timeSlotResult.Value,
            priceResult.Value,
            DateTime.UtcNow);
    }
}