using System.Text.Json.Serialization;

namespace COMP4300Project2.Model
{
    /// <summary>
    /// The model class Car that is derived from the base class Vehicle
    /// </summary>
    public class Car : Vehicle
    {
        private bool hasEcoMode;

        /// <summary>
        /// True if the vehicle has an eco mode, false otherwise
        /// </summary>
        [JsonPropertyName("hasEcoMode")]
        public bool HasEcoMode
        {
            get => this.hasEcoMode;
            set => this.hasEcoMode = value;
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="id">The ID for the vehicle in the list</param>
        /// <param name="year">The year the vehicle was released</param>
        /// <param name="make">The manufacturer of the vehicle</param>
        /// <param name="model">The model of the vehicle</param>
        /// <param name="mpg">The vehicle's gas mileage</param>
        /// <param name="hasEcoMode">True if the vehicle has an eco mode, false otherwise</param>
        public Car(int id, int year, string make, string model, int mpg, bool hasEcoMode) : base(id, year, make, model, mpg)
        {
            this.hasEcoMode = hasEcoMode;
        }

        /// <summary>
        /// Returns a custom string that contains all the vehicle's info
        /// </summary>
        /// <returns>the custom string</returns>
        public override string GetVehicleInfo()
        {
            // This looks terrible. If someone knows how to clean this up, please do so.
            string result;
            if (this.hasEcoMode)
            {
                result = "YES";
            }
            else
            {
                result = "NO";
            }

            // This return part is fine though
            return $@"{Year} {Make} {Model}, MPG: {Mpg}, Eco Mode? {result}";
        }
    }
}
