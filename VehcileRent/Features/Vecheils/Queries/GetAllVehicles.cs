using MediatR;
using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Features.Vehicles.Queries
{
    public record GetAllVehiclesQuery
        : IRequest<List<Vehicle>>;

    public class GetAllVehiclesHandler
        : IRequestHandler<
            GetAllVehiclesQuery,
            List<Vehicle>>
    {
        private readonly IRentalManager _rentalManager;

        public GetAllVehiclesHandler(
            IRentalManager rentalManager)
        {
            _rentalManager = rentalManager;
        }

        public Task<List<Vehicle>> Handle(
            GetAllVehiclesQuery request,
            CancellationToken cancellationToken)
        {
            List<Vehicle> vehicles =
                _rentalManager.GetVehicles();

            return Task.FromResult(vehicles);
        }
    }
}