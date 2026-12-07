using Virus.SharedKernel;

namespace SmartCoworking.Booking.Domain.Reservations;

public sealed class TimeSlot : ValueObject
{
    public DateTime StartUtc { get; }
    public DateTime EndUtc { get; }

    private TimeSlot(DateTime startUtc, DateTime endUtc)
    {
        StartUtc = startUtc;
        EndUtc = endUtc;
    }

    public static Result<TimeSlot> Create(DateTime startUtc, DateTime endUtc)
    {
        if (startUtc >= endUtc)
            return Result.Failure<TimeSlot>(ReservationErrors.InvalidTimeRange);

        if ((endUtc - startUtc).TotalMinutes < 30)
            return Result.Failure<TimeSlot>(ReservationErrors.DurationTooShort);

        return Result.Success(new TimeSlot(startUtc, endUtc));
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return StartUtc;
        yield return EndUtc;
    }
}