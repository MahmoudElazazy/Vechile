using MediatR;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Queries
{
    public record GetVehicleQuery(
        string LicensePlate)
        : IRequest<Vehicle?>;

    public class GetVehicleHandler
        : IRequestHandler<
            GetVehicleQuery,
            Vehicle?>
    {
        private readonly IRentalManager _rentalManager;

        public GetVehicleHandler(
            IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<Vehicle?> Handle(
            GetVehicleQuery request,
            CancellationToken cancellationToken)
        {
            Vehicle? vehicle =
                _rentalManager.GetVehicleByLicensePlate(
                    request.LicensePlate);

            return Task.FromResult(vehicle);
        }
    }
}