namespace COMP4300Project2.Model
{
    /// <summary>
    /// Model class VehicleList, used to store a static list of vehicles to be accessed from anywhere in the application
    /// </summary>
    public class VehicleList
    {
        /// <summary>
        /// A list that contains all the imported vehicles from the json file
        /// </summary>
        public List<Vehicle> VehiclesList { get; set; } = new();

        /// <summary>
        /// A static list of all the vehicles for the program to use
        /// </summary>
        public static List<Vehicle> Vehicles = new();

        /// <summary>
        /// Adds a vehicle to the list of vehicles
        /// </summary>
        /// <param name="obj">The vehicle object to add</param>
        public static void AddToList(Vehicle obj)
        {
            Vehicles.Add(obj);
        }
    }
}
