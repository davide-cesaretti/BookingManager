using MediatR;
using MeetingBooking.Api.Extensions;
using Microsoft.AspNetCore.Mvc;
using SmartCoworking.Booking.Application.Reservations.CancelReservation;
using SmartCoworking.Booking.Application.Reservations.ConfirmReservation;
using SmartCoworking.Booking.Application.Reservations.CreateReservation;
using SmartCoworking.Booking.Application.Reservations.DeleteReservation;
using SmartCoworking.Booking.Application.Reservations.GetAllReservations;
using SmartCoworking.Booking.Application.Reservations.GetReservationById;
using SmartCoworking.Booking.Application.Reservations.RescheduleReservation;

namespace MeetingBooking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ReservationsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllReservationsQueryRequest(), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetReservationByIdQueryRequest(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateReservationBody body,
        CancellationToken cancellationToken)
    {
        var command = new CreateReservationCommandRequest(
            body.ResourceId,
            body.UserId,
            body.StartUtc,
            body.EndUtc,
            body.TotalPrice,
            body.Currency);

        var result = await sender.Send(command, cancellationToken);
        if (result.IsFailure)
            return result.ToActionResult();

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value });
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ConfirmReservationCommandRequest(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CancelReservationCommandRequest(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPut("{id:guid}/reschedule")]
    public async Task<IActionResult> Reschedule(
        Guid id,
        [FromBody] RescheduleReservationBody body,
        CancellationToken cancellationToken)
    {
        var command = new RescheduleReservationCommandRequest(id, body.NewStartUtc, body.NewEndUtc);
        var result = await sender.Send(command, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteReservationCommandRequest(id), cancellationToken);
        return result.ToActionResult();
    }
}

public sealed record CreateReservationBody(
    Guid ResourceId,
    Guid UserId,
    DateTime StartUtc,
    DateTime EndUtc,
    decimal TotalPrice,
    string Currency = "EUR");

public sealed record RescheduleReservationBody(
    DateTime NewStartUtc,
    DateTime NewEndUtc);