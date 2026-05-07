using System.Text.Json.Serialization;

namespace COMP4300Project2.Model
{
    /// <summary>
    /// Base class Vehicle, used to define what makes up a vehicle
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "VehicleType")]
    [JsonDerivedType(typeof(Car), "Car")]
    [JsonDerivedType(typeof(Truck), "Truck")]
    public class Vehicle
    {
        private int year;
        private string make;
        private string model;
        private int mpg;

        /// <summary>
        /// The year the vehicle was released
        /// </summary>
        [JsonPropertyName("year")]
        public int Year
        {
            get => this.year; 
            set => this.year = value;
        }

        /// <summary>
        /// The manufacturer of the vehicle
        /// </summary>
        [JsonPropertyName("make")]
        public string Make
        {
            get => this.make;
            set => this.make = value;
        }

        /// <summary>
        /// The model of the vehicle
        /// </summary>
        [JsonPropertyName("model")]
        public string Model
        {
            get => this.model;
            set => this.model = value;
        }

        /// <summary>
        /// The vehicle's gas mileage
        /// </summary>
        [JsonPropertyName("mpg")]
        public int Mpg
        {
            get => this.mpg;
            set => this.mpg = value;
        }

        /// <summary>
        /// Gets and sets the vehicle ID
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="id">The ID for the vehicle in the list</param>
        /// <param name="year">The year the vehicle was released</param>
        /// <param name="make">The manufacturer of the vehicle</param>
        /// <param name="model">The model of the vehicle</param>
        /// <param name="mpg">The vehicle's gas mileage</param>
        [JsonConstructor]
        public Vehicle(int id, int year, string make, string model, int mpg)
        {
            this.Id = id;
            this.year = year;
            this.make = make;
            this.model = model;
            this.mpg = mpg;
        }

        /// <summary>
        /// Returns a custom string that contains all the vehicle's info
        /// </summary>
        /// <returns>the custom string</returns>
        public virtual string GetVehicleInfo()
        {
            return "Use the derivative classes' GetVehicleInfo() methods";
        }
    }
}
