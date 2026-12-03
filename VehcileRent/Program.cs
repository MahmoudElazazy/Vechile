using MediatR;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;
using VehicleRentalAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddSingleton<
    IRentalManager,
    RentalManager>();

builder.Services.AddMediatR(configuration =>
{
    configuration.RegisterServicesFromAssembly(
        typeof(Program).Assembly);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Get the same Singleton instance.
IRentalManager rentalManager =
    app.Services.GetRequiredService<IRentalManager>();

rentalManager.AddVehicle(
    new Truck(
        "TRUCK-1",
        100m,
        70));

rentalManager.AddVehicle(
    new ElectricCar(
        "EV-1",
        20m,
        98));

app.Run();