using MediatR;
using VehicleRentalAPI.Common;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Commands
{
    public record AddElectricCarCommand(
        string LicensePlate,
        decimal RentalRatePerDay,
        int BatteryCapacity)
        : IRequest<Result<ElectricCar>>;

    public class AddElectricCarHandler
        : IRequestHandler<
            AddElectricCarCommand,
            Result<ElectricCar>>
    {
        private readonly IRentalManager _rentalManager;

        public AddElectricCarHandler(
            IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<Result<ElectricCar>> Handle(
            AddElectricCarCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(
                request.LicensePlate))
            {
                return Task.FromResult(
                    Result<ElectricCar>.BadRequest(
                        "License plate is required"));
            }

            string licensePlate =
                request.LicensePlate.Trim();

            if (_rentalManager.VehicleExists(
                licensePlate))
            {
                return Task.FromResult(
                    Result<ElectricCar>.BadRequest(
                        "Vehicle already exists"));
            }

            if (request.RentalRatePerDay <= 0)
            {
                return Task.FromResult(
                    Result<ElectricCar>.BadRequest(
                        "Rental rate must be greater than 0"));
            }

            if (request.BatteryCapacity <= 0)
            {
                return Task.FromResult(
                    Result<ElectricCar>.BadRequest(
                        "Battery capacity must be greater than 0"));
            }

            ElectricCar electricCar =
                new ElectricCar(
                    licensePlate,
                    request.RentalRatePerDay,
                    request.BatteryCapacity);

            _rentalManager.AddVehicle(electricCar);

            return Task.FromResult(
                Result<ElectricCar>.Success(
                    electricCar,
                    "Electric car added successfully"));
        }
    }
}