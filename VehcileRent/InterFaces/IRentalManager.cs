using VehicleRentalAPI.Models;

namespace VehicleRentalAPI.Interfaces
{
    public interface IRentalManager
    {
        List<Vehicle> GetVehicles();

        Vehicle? GetVehicleByLicensePlate(string licensePlate);

        bool VehicleExists(string licensePlate);

        void AddVehicle(Vehicle vehicle);

        void RemoveVehicle(Vehicle vehicle);

        string RentVehicle(Vehicle vehicle, int days);

        string ReturnVehicle(Vehicle vehicle);

        string ReturnVehicle(
            Vehicle vehicle,
            DateTime returnTime);
    }
}