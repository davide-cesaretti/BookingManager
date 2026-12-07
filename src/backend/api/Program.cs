using MediatR;
using SmartCoworking.Booking.Application.Reservations.GetAllReservations;
using SmartCoworking.Booking.Domain.Reservations;
using SmartCoworking.Booking.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(configuration =>
    configuration.RegisterServicesFromAssembly(typeof(GetAllReservationsQueryHandler).Assembly));
builder.Services.AddSingleton<IReservationRepository, InMemoryReservationRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
