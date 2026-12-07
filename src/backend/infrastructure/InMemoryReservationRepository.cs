using System.Collections.Concurrent;
using SmartCoworking.Booking.Domain.Reservations;

namespace SmartCoworking.Booking.Infrastructure.Persistence;

public sealed class InMemoryReservationRepository : IReservationRepository
{
    private readonly ConcurrentDictionary<Guid, Reservation> _store = new();

    public Task<IReadOnlyList<Reservation>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Reservation> list = _store.Values.ToList();
        return Task.FromResult(list);
    }

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _store.TryGetValue(id, out var reservation);
        return Task.FromResult(reservation);
    }

    public Task<bool> HasOverlappingReservationAsync(
        Guid resourceId,
        TimeSlot timeSlot,
        Guid? excludeReservationId = null,
        CancellationToken cancellationToken = default)
    {
        var overlaps = _store.Values.Any(r =>
            r.ResourceId == resourceId &&
            r.Status != ReservationStatus.Cancelled &&
            (!excludeReservationId.HasValue || r.Id != excludeReservationId.Value) &&
            r.TimeSlot.StartUtc < timeSlot.EndUtc &&
            r.TimeSlot.EndUtc > timeSlot.StartUtc);

        return Task.FromResult(overlaps);
    }

    public void Add(Reservation reservation) => _store[reservation.Id] = reservation;

    public void Update(Reservation reservation) => _store[reservation.Id] = reservation;

    public void Delete(Reservation reservation) => _store.TryRemove(reservation.Id, out _);
}