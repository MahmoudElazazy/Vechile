using VehicleRentalAPI.Interfaces;

namespace VehicleRentalAPI.Models
{
    public abstract class Vehicle : IAutomobile
    {
        public string LicensePlate { get; }

        public bool IsAvailable { get; private set; } = true;

        public decimal RentalRatePerDay { get; set; }

        public DateTime? RentTime { get; set; }

        public int DayBalance { get; private set; }

        public int ExpectedIntervalInDays { get; set; }

        protected Vehicle(
            string licensePlate,
            decimal rentalRatePerDay)
        {
            LicensePlate = licensePlate;
            RentalRatePerDay = rentalRatePerDay;
        }

        public abstract void StartEngine();

        public virtual decimal CalculateRentalCost()
        {
            return RentalRatePerDay * DayBalance;
        }

        public decimal CalculateRentalCost(
            int days,
            decimal discountCode)
        {
            return days * discountCode;
        }

        public void Rent()
        {
            IsAvailable = false;
            RentTime = DateTime.Now;
            DayBalance = 0;
        }

        public void UnRent()
        {
            UnRent(DateTime.Now);
        }

        public void UnRent(DateTime returnTime)
        {
            if (RentTime == null)
            {
                return;
            }

            TimeSpan difference =
                returnTime - RentTime.Value;

            DayBalance = Math.Max(0, difference.Days);
            IsAvailable = true;
        }
    }
}