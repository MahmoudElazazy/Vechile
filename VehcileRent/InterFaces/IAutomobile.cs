namespace VehicleRentalAPI.Interfaces
{
    public interface IAutomobile
    {
        string LicensePlate { get; }

        bool IsAvailable { get; }

        void StartEngine();
    }
}