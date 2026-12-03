using MediatR;
using VehicleRentalAPI.Common;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Commands
{
    public record ReturnVehicleCommand(
        string LicensePlate)
        : IRequest<Result<ReturnVehicleResponse>>;

    public record ReturnVehicleResponse(
        string LicensePlate,
        DateTime? RentTime,
        DateTime ReturnTime,
        bool IsAvailable,
        int DayBalance,
        decimal RentalCost);

    public class ReturnVehicleHandler
        : IRequestHandler<
            ReturnVehicleCommand,
            Result<ReturnVehicleResponse>>
    {
        private readonly IRentalManager _rentalManager;

        public ReturnVehicleHandler(
            IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<Result<ReturnVehicleResponse>> Handle(
            ReturnVehicleCommand request,
            CancellationToken cancellationToken)
        {
            Vehicle? vehicle =
                _rentalManager.GetVehicleByLicensePlate(
                    request.LicensePlate);

            if (vehicle == null)
            {
                return Task.FromResult(
                    Result<ReturnVehicleResponse>.NotFound(
                        "Vehicle not found"));
            }

            if (vehicle.IsAvailable)
            {
                return Task.FromResult(
                    Result<ReturnVehicleResponse>.BadRequest(
                        "Vehicle is already available"));
            }

            DateTime returnTime = DateTime.Now;

            string message =
                _rentalManager.ReturnVehicle(vehicle);

            ReturnVehicleResponse response = new(
                vehicle.LicensePlate,
                vehicle.RentTime,
                returnTime,
                vehicle.IsAvailable,
                vehicle.DayBalance,
                vehicle.CalculateRentalCost());

            return Task.FromResult(
                Result<ReturnVehicleResponse>.Success(
                    response,
                    message));
        }
    }
}