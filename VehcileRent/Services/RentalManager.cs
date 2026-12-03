using VehicleRentalAPI.Interfaces;
using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Services
{
    public class RentalManager : IRentalManager
    {
        private readonly List<Vehicle> _vehicles = new();

        public List<Vehicle> GetVehicles()
        {
            return _vehicles;
        }

        public Vehicle? GetVehicleByLicensePlate(
            string licensePlate)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
            {
                return null;
            }

            string normalizedLicensePlate =
                licensePlate.Trim();

            return _vehicles.FirstOrDefault(vehicle =>
                vehicle.LicensePlate.Equals(
                    normalizedLicensePlate,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool VehicleExists(string licensePlate)
        {
            return GetVehicleByLicensePlate(
                licensePlate) != null;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
        }

        public void RemoveVehicle(Vehicle vehicle)
        {
            _vehicles.Remove(vehicle);
        }

        public string RentVehicle(
            Vehicle vehicle,
            int days)
        {
            if (!_vehicles.Contains(vehicle))
            {
                return "Unknown vehicle";
            }

            if (!vehicle.IsAvailable)
            {
                return "Vehicle is already rented";
            }

            vehicle.Rent();
            vehicle.ExpectedIntervalInDays = days;

            return "Vehicle rented successfully";
        }

        public string ReturnVehicle(Vehicle vehicle)
        {
            if (!_vehicles.Contains(vehicle))
            {
                return "Unknown vehicle";
            }

            if (vehicle.IsAvailable)
            {
                return "Vehicle is already available";
            }

            vehicle.UnRent();

            return "Vehicle returned successfully";
        }

        public string ReturnVehicle(
            Vehicle vehicle,
            DateTime returnTime)
        {
            if (!_vehicles.Contains(vehicle))
            {
                return "Unknown vehicle";
            }

            if (vehicle.IsAvailable)
            {
                return "Vehicle is already available";
            }

            vehicle.UnRent(returnTime);

            return "Vehicle returned successfully";
        }
    }
}