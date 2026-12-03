using MediatR;
using VehicleRentalAPI.Common;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Commands
{
    public record ReturnVehicleTestCommand(
        string LicensePlate,
        int Days)
        : IRequest<Result<ReturnVehicleTestResponse>>;
     
    public record ReturnVehicleTestResponse(
        string LicensePlate,
        DateTime RentTime,
        DateTime SimulatedReturnTime,
        bool IsAvailable,  
        int DayBalance,
        decimal RentalCost);
      
    public class ReturnVehicleTestHandler
        : IRequestHandler<
            ReturnVehicleTestCommand, 
            Result<ReturnVehicleTestResponse>>
    { 
        private readonly IRentalManager _rentalManager;
           
        public ReturnVehicleTestHandler(IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<Result<ReturnVehicleTestResponse>> Handle(
            ReturnVehicleTestCommand request,
            CancellationToken cancellationToken)
        {
            Vehicle? vehicle =
                _rentalManager.GetVehicleByLicensePlate(
                    request.LicensePlate);

            if (vehicle == null)
            {
                return Task.FromResult(
                    Result<ReturnVehicleTestResponse>.NotFound(
                        "Vehicle not found"));
            }

            if (request.Days <= 0)
            {
                return Task.FromResult( 
                    Result<ReturnVehicleTestResponse>.BadRequest(
                        "Days must be greater than 0"));
            }
              
            if (vehicle.IsAvailable)
            {
                return Task.FromResult( 
                    Result<ReturnVehicleTestResponse>.BadRequest(
                        "Vehicle is not currently rented"));
            }

            if (vehicle.RentTime == null)
            {
                return Task.FromResult(
                    Result<ReturnVehicleTestResponse>.BadRequest(
                        "Vehicle does not have a rent time"));
            }

            DateTime rentTime =
                vehicle.RentTime.Value;

            DateTime simulatedReturnTime =
                rentTime.AddDays(request.Days);

            string message =
                _rentalManager.ReturnVehicle(
                    vehicle,
                    simulatedReturnTime);

            ReturnVehicleTestResponse response = new(
                vehicle.LicensePlate,
                rentTime,
                simulatedReturnTime,
                vehicle.IsAvailable,
                vehicle.DayBalance,
                vehicle.CalculateRentalCost());

            return Task.FromResult(
                Result<ReturnVehicleTestResponse>.Success(
                    response,
                    message));
        }
    }
}