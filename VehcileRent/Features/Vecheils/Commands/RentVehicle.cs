using MediatR;
using VehicleRentalAPI.Common;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Commands
{
    public record RentVehicleCommand(
        string LicensePlate,
        int Days)
        : IRequest<Result<RentVehicleResponse>>;

    public record RentVehicleResponse(
        string LicensePlate,
        bool IsAvailable,
        DateTime? RentTime,
        int ExpectedIntervalInDays,
        DateTime? ExpectedReturnTime);

    public class RentVehicleHandler
        : IRequestHandler<
            RentVehicleCommand,
            Result<RentVehicleResponse>>
    {
        private readonly IRentalManager _rentalManager;

        public RentVehicleHandler(
            IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<Result<RentVehicleResponse>> Handle(
            RentVehicleCommand request,
            CancellationToken cancellationToken)
        {
            Vehicle? vehicle =
                _rentalManager.GetVehicleByLicensePlate(
                    request.LicensePlate);

            if (vehicle == null)
            {
                return Task.FromResult(
                    Result<RentVehicleResponse>.NotFound(
                        "Vehicle not found"));
            }

            if (request.Days <= 0)
            {
                return Task.FromResult(
                    Result<RentVehicleResponse>.BadRequest(
                        "Days must be greater than 0"));
            }

            if (!vehicle.IsAvailable)
            {
                return Task.FromResult(
                    Result<RentVehicleResponse>.BadRequest(
                        "Vehicle is already rented"));
            }

            string message =
                _rentalManager.RentVehicle(
                    vehicle,
                    request.Days);

            DateTime? expectedReturnTime =
                vehicle.RentTime?.AddDays(
                    vehicle.ExpectedIntervalInDays);

            RentVehicleResponse response = new(
                vehicle.LicensePlate,
                vehicle.IsAvailable,
                vehicle.RentTime,
                vehicle.ExpectedIntervalInDays,
                expectedReturnTime);

            return Task.FromResult(
                Result<RentVehicleResponse>.Success(
                    response,
                    message));
        }
    }
}