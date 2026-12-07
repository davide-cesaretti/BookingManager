using Virus.SharedKernel;

namespace SmartCoworking.Booking.Domain.Reservations;

public sealed class Reservation : Entity
{
    public Guid ResourceId { get; private set; }
    public Guid UserId { get; private set; }
    public TimeSlot TimeSlot { get; private set; } = null!;
    public Money TotalPrice { get; private set; } = null!;
    public Money PenaltyAmount { get; private set; } = null!;
    public ReservationStatus Status { get; private set; }

    // Costruttore privato richiesto da EF Core
    private Reservation() { }

    private Reservation(
        Guid id,
        Guid resourceId,
        Guid userId,
        TimeSlot timeSlot,
        Money totalPrice) : base(id)
    {
        ResourceId = resourceId;
        UserId = userId;
        TimeSlot = timeSlot;
        TotalPrice = totalPrice;
        PenaltyAmount = Money.Zero(totalPrice.Currency);
        Status = ReservationStatus.Pending;
    }

    public static Result<Reservation> Create(
        Guid resourceId,
        Guid userId,
        TimeSlot timeSlot,
        Money totalPrice,
        DateTime utcNow)
    {
        if (timeSlot.StartUtc <= utcNow)
            return Result.Failure<Reservation>(ReservationErrors.BookingInThePast);

        var reservation = new Reservation(
            Guid.NewGuid(),
            resourceId,
            userId,
            timeSlot,
            totalPrice);

        reservation.Raise(new ReservationCreatedDomainEvent(
            reservation.Id,
            reservation.ResourceId,
            reservation.UserId));

        return Result.Success(reservation);
    }

    public Result Confirm()
    {
        if (Status != ReservationStatus.Pending)
            return Result.Failure(ReservationErrors.NotPending);

        Status = ReservationStatus.Confirmed;

        Raise(new ReservationConfirmedDomainEvent(
            Id,
            UserId,
            TimeSlot.StartUtc,
            TimeSlot.EndUtc));

        return Result.Success();
    }

    public Result Cancel(DateTime utcNow)
    {
        if (Status == ReservationStatus.Cancelled)
            return Result.Failure(ReservationErrors.AlreadyCancelled);

        if (utcNow >= TimeSlot.StartUtc)
            return Result.Failure(ReservationErrors.AlreadyStarted);

        // Regola delle 24 ore: penale del 50% se già confermata e mancano meno di 24 ore
        var hoursUntilStart = (TimeSlot.StartUtc - utcNow).TotalHours;
        if (Status == ReservationStatus.Confirmed && hoursUntilStart < 24)
        {
            PenaltyAmount = TotalPrice.Multiply(0.5m);
        }

        Status = ReservationStatus.Cancelled;

        Raise(new ReservationCancelledDomainEvent(
            Id,
            UserId,
            PenaltyAmount.Amount,
            PenaltyAmount.Currency));

        return Result.Success();
    }
    public Result Reschedule(TimeSlot newTimeSlot, DateTime utcNow)
{
    if (Status == ReservationStatus.Cancelled)
        return Result.Failure(ReservationErrors.CannotRescheduleCancelled);

    if (utcNow >= TimeSlot.StartUtc)
        return Result.Failure(ReservationErrors.AlreadyStarted);

    if (newTimeSlot.StartUtc <= utcNow)
        return Result.Failure(ReservationErrors.NewTimeSlotInThePast);

    var oldTimeSlot = TimeSlot;

    // Penale del 50% se già confermata e la modifica avviene a meno di 24h dall'inizio originario
    var hoursUntilOriginalStart = (oldTimeSlot.StartUtc - utcNow).TotalHours;
    if (Status == ReservationStatus.Confirmed && hoursUntilOriginalStart < 24)
    {
        var fee = TotalPrice.Multiply(0.5m);
        PenaltyAmount = Money.Create(PenaltyAmount.Amount + fee.Amount, PenaltyAmount.Currency).Value;
    }

    TimeSlot = newTimeSlot;

    Raise(new ReservationRescheduledDomainEvent(
        Id,
        UserId,
        oldTimeSlot.StartUtc,
        oldTimeSlot.EndUtc,
        newTimeSlot.StartUtc,
        newTimeSlot.EndUtc,
        PenaltyAmount.Amount,
        PenaltyAmount.Currency));

    return Result.Success();
}

}