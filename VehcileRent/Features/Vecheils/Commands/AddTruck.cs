using MediatR;
using VehicleRentalAPI.Common;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Commands
{
    public record AddTruckCommand(
        string LicensePlate,
        decimal RentalRatePerDay,
        double CargoCapacityInTons)
        : IRequest<Result<Truck>>;

    public class AddTruckHandler
        : IRequestHandler<
            AddTruckCommand,
            Result<Truck>>
    {
        private readonly IRentalManager _rentalManager;

        public AddTruckHandler(
            IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<Result<Truck>> Handle(
            AddTruckCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(
                request.LicensePlate))
            {
                return Task.FromResult(
                    Result<Truck>.BadRequest(
                        "License plate is required"));
            }

            string licensePlate =
                request.LicensePlate.Trim();

            if (_rentalManager.VehicleExists(
                licensePlate))
            {
                return Task.FromResult(
                    Result<Truck>.BadRequest(
                        "Vehicle already exists"));
            }

            if (request.RentalRatePerDay <= 0)
            {
                return Task.FromResult(
                    Result<Truck>.BadRequest(
                        "Rental rate must be greater than 0"));
            }

            if (request.CargoCapacityInTons <= 0)
            {
                return Task.FromResult(
                    Result<Truck>.BadRequest(
                        "Cargo capacity must be greater than 0"));
            }

            Truck truck = new Truck(
                licensePlate,
                request.RentalRatePerDay,
                request.CargoCapacityInTons);

            _rentalManager.AddVehicle(truck);

            return Task.FromResult(
                Result<Truck>.Success(
                    truck,
                    "Truck added successfully"));
        }
    }
}