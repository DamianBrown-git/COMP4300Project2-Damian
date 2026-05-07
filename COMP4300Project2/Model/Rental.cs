namespace COMP4300Project2.Model
{
    /// <summary>
    /// Model class Rental, used to create a record of a customer successfully renting a vehicle. Removes both them and the vehicle from the database
    /// </summary>
    public class Rental
    {
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="veh">The vehicle that was rented</param>
        /// <param name="person">The person renting the vehicle</param>
        public Rental(Vehicle veh, Customer person)
        {
            CustomerList.Customers.Remove(person);
            VehicleList.Vehicles.Remove(veh);
        }
    }
}
