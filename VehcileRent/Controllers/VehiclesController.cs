using MediatR;
using Microsoft.AspNetCore.Mvc;
using VehicleRentalAPI.Common;
using VehicleRentalAPI.Features.Vehicles.Commands;
using VehicleRentalAPI.Features.Vehicles.Queries;

namespace VehicleRentalAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly ISender _sender;

        public VehiclesController(ISender sender)
        {
            _sender = sender;
        }

        // GET: api/Vehicles
        [HttpGet]
        public async Task<IActionResult> GetAllVehicles(
            CancellationToken cancellationToken)
        {
            var vehicles = await _sender.Send(
                new GetAllVehiclesQuery(),
                cancellationToken);

            return Ok(vehicles);
        }

        // GET: api/Vehicles/TRUCK-1
        [HttpGet("{licensePlate}")]
        public async Task<IActionResult> GetVehicle(
            string licensePlate,
            CancellationToken cancellationToken)
        {
            var vehicle = await _sender.Send(
                new GetVehicleQuery(licensePlate),
                cancellationToken);

            if (vehicle == null)
            {
                return NotFound(new
                {
                    Message = "Vehicle not found",
                    LicensePlate = licensePlate
                });
            }

            return Ok(vehicle);
        }

        // POST:
        // api/Vehicles/add-truck?
        // licensePlate=TRUCK-2&
        // rentalRatePerDay=150&
        // cargoCapacityInTons=20
        [HttpPost("add-truck")]
        public async Task<IActionResult> AddTruck(
            string licensePlate,
            decimal rentalRatePerDay,
            double cargoCapacityInTons,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new AddTruckCommand(
                    licensePlate,
                    rentalRatePerDay,
                    cargoCapacityInTons),
                cancellationToken);

            return ToActionResult(result);
        }

        // POST:
        // api/Vehicles/add-electric-car?
        // licensePlate=EV-2&
        // rentalRatePerDay=30&
        // batteryCapacity=90
        [HttpPost("add-electric-car")]
        public async Task<IActionResult> AddElectricCar(
            string licensePlate,
            decimal rentalRatePerDay,
            int batteryCapacity,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new AddElectricCarCommand(
                    licensePlate,
                    rentalRatePerDay,
                    batteryCapacity),
                cancellationToken);

            return ToActionResult(result);
        }

        // POST: api/Vehicles/TRUCK-1/rent/5
        [HttpPost("{licensePlate}/rent/{days:int}")]
        public async Task<IActionResult> RentVehicle(
            string licensePlate,
            int days,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new RentVehicleCommand(
                    licensePlate,
                    days),
                cancellationToken);

            return ToActionResult(result);
        }

        // POST: api/Vehicles/TRUCK-1/return
        [HttpPost("{licensePlate}/return")]
        public async Task<IActionResult> ReturnVehicle(
            string licensePlate,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new ReturnVehicleCommand(licensePlate),
                cancellationToken);

            return ToActionResult(result);
        }

        // POST: api/Vehicles/TRUCK-1/return-test/5
        [HttpPost("{licensePlate}/return-test/{days:int}")]
        public async Task<IActionResult> ReturnVehicleTest(
            string licensePlate,
            int days,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new ReturnVehicleTestCommand(
                    licensePlate,
                    days),
                cancellationToken);

            return ToActionResult(result);
        }

        private IActionResult ToActionResult<T>(
            Result<T> result)
        {
            var response = new
            {
                result.Message,
                result.Data
            };

            return result.StatusCode switch
            {
                200 => Ok(response),

                400 => BadRequest(response),

                404 => NotFound(response),

                _ => StatusCode(
                    result.StatusCode,
                    response)
            };
        }
    }
}