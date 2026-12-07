using Virus.SharedKernel;

namespace SmartCoworking.Booking.Domain.Reservations;

public static class ReservationErrors
{
    public static Error CannotRescheduleCancelled => Error.Conflict(
    "Reservation.CannotRescheduleCancelled",
    "Impossibile modificare l'orario di una prenotazione cancellata.");

    public static Error NewTimeSlotInThePast => Error.Validation(
    "Reservation.NewTimeSlotInThePast",
    "Il nuovo orario non può essere nel passato.");

    public static Error TimeSlotOverlapping => Error.Conflict(
    "Reservation.TimeSlotOverlapping",
    "La risorsa è già prenotata nella fascia oraria selezionata.");

    public static Error InvalidTimeRange => Error.Validation(
        "Reservation.InvalidTimeRange",
        "La data di inizio deve essere precedente alla data di fine.");

    public static Error DurationTooShort => Error.Validation(
        "Reservation.DurationTooShort",
        "La durata minima della prenotazione è di 30 minuti.");

    public static Error NegativeAmount => Error.Validation(
        "Reservation.NegativeAmount",
        "L'importo non può essere negativo.");

    public static Error CurrencyMismatch => Error.Validation(
        "Reservation.CurrencyMismatch",
        "Impossibile operare su importi con valute diverse.");

    public static Error BookingInThePast => Error.Validation(
        "Reservation.BookingInThePast",
        "Non è possibile effettuare una prenotazione nel passato.");

    public static Error NotPending => Error.Conflict(
        "Reservation.NotPending",
        "Solo una prenotazione in attesa (Pending) può essere confermata.");

    public static Error AlreadyCancelled => Error.Conflict(
        "Reservation.AlreadyCancelled",
        "La prenotazione è già stata cancellata.");

    public static Error AlreadyStarted => Error.Conflict(
        "Reservation.AlreadyStarted",
        "Impossibile cancellare una prenotazione già iniziata o conclusa.");
}