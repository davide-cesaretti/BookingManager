namespace SmartCoworking.Booking.Domain.Reservations;

public interface IReservationRepository
{
    Task<IReadOnlyList<Reservation>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> HasOverlappingReservationAsync(
        Guid resourceId,
        TimeSlot timeSlot,
        Guid? excludeReservationId = null,
        CancellationToken cancellationToken = default);
    void Add(Reservation reservation);
    void Update(Reservation reservation);
    void Delete(Reservation reservation);
}