using System.Text.Json.Serialization;

namespace COMP4300Project2.Model
{
    /// <summary>
    /// The model class Truck that is derived from the base class Vehicle
    /// </summary>
    public class Truck : Vehicle
    {
        private bool is4Wd;
        private bool isCrewCab;

        /// <summary>
        /// Returns true if the truck is 4-Wheel Drive, false otherwise
        /// </summary>
        [JsonPropertyName("is4Wd")]
        public bool Is4Wd
        {
            get => this.is4Wd;
            set => this.is4Wd = value;
        }

        /// <summary>
        /// Returns true if the truck is a crew cab (contains four doors), false otherwise
        /// </summary>
        [JsonPropertyName("isCrewCab")]
        public bool IsCrewCab
        {
            get => this.isCrewCab;
            set => this.isCrewCab = value;
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="id">The ID for the vehicle in the list</param>
        /// <param name="year">The year the vehicle was released</param>
        /// <param name="make">The manufacturer of the vehicle</param>
        /// <param name="model">The model of the vehicle</param>
        /// <param name="mpg">The vehicle's gas mileage</param>
        /// <param name="isCrewCab">Returns true if the truck is a crew cab (contains four doors), false otherwise</param>
        /// <param name="is4Wd">Returns true if the truck is 4-Wheel Drive, false otherwise</param>
        public Truck(int id, int year, string make, string model, int mpg, bool isCrewCab, bool is4Wd) : base(id, year, make, model, mpg)
        {
            this.isCrewCab = isCrewCab;
            this.is4Wd = is4Wd;
        }

        /// <summary>
        /// Returns a custom string that contains all the vehicle's info
        /// </summary>
        /// <returns>the custom string</returns>
        public override string GetVehicleInfo()
        {
            // This looks terrible. If someone knows how to clean this up, please do so.
            string result1;
            string result2;
            if (this.is4Wd)
            {
                result1 = "YES";
            }
            else
            {
                result1 = "NO";
            }

            if (this.isCrewCab)
            {
                result2 = "YES";
            }
            else
            {
                result2 = "NO";
            }
            
            // This return part is fine though
            return $@"{Year} {Make} {Model}, MPG: {Mpg}, 4-Wheel Drive? {result1}, Crew Cab? {result2}";
        }
    }
}
