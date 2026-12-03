using VehicleRentalAPI.Interfaces;

namespace VehicleRentalAPI.Models
{
    public class Truck
        : Vehicle, IMaintainable, IGpsTracker
    {
        public double CargoCapacityInTons { get; set; }

        public Truck(
            string licensePlate,
            decimal rentalRatePerDay,
            double cargoCapacityInTons)
            : base(licensePlate, rentalRatePerDay)
        {
            CargoCapacityInTons =
                cargoCapacityInTons;
        }

        public override void StartEngine()
        {
            Console.WriteLine("Truck engine started");
        }

        public void PerformMaintenance()
        {
            Console.WriteLine("Truck maintained");
        }

        public string GetCurrentLocation()
        {
            return "My location is XY";
        }

        public override decimal CalculateRentalCost()
        {
            decimal cost =
                base.CalculateRentalCost();

            /*
             * Keeping your original calculation:
             * subtract one rental day.
             */
            if (DayBalance > 0)
            {
                cost -= RentalRatePerDay;
            }

            if (CargoCapacityInTons > 10)
            {
                cost += 50m;
            }

            return Math.Max(0, cost);
        }
    }
}