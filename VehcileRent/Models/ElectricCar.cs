using VehicleRentalAPI.Interfaces;

namespace VehicleRentalAPI.Models
{
    public class ElectricCar
        : Vehicle, IMaintainable
    {
        public int BatteryCapacitykWh { get; set; }

        public ElectricCar(
            string licensePlate,
            decimal rentalRatePerDay,
            int batteryCapacity)
            : base(licensePlate, rentalRatePerDay)
        {
            BatteryCapacitykWh = batteryCapacity;
        }

        public override void StartEngine()
        {
            Console.WriteLine(
                "Electric car started");
        }

        public override decimal CalculateRentalCost()
        {
            decimal cost =
                base.CalculateRentalCost();

            return cost * 0.90m;
        }

        public void PerformMaintenance()
        {
            if (BatteryCapacitykWh > 80)
            {
                Console.WriteLine(
                    "Car needs maintenance");
            }
        }
    }
}