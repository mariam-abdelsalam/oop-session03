namespace SmartDelivery
{
    // AGGREGATION: Driver is a standalone class. It is created OUTSIDE of
    // DeliveryCenter and is only referenced by it, so it can exist independently.
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
