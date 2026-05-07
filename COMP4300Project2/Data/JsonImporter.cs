using System.Text.Json;
using COMP4300Project2.Model;

namespace COMP4300Project2.Data
{
    /// <summary>
    /// Data class JsonImporter, used to import the vehicle database json data to the list of vehicles within this program
    /// </summary>
    public static class JsonImporter
    {
        /// <summary>
        /// Imports the vehicle json data and adds it to the vehicle list
        /// </summary>
        public static void ImportJsonData()
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            string fileName = Path.Combine(Directory.GetParent(Environment.CurrentDirectory)!.Parent!.Parent!.FullName, @"Data\vehicledb.json");
            using StreamReader reader = new StreamReader(fileName);
            try
            {
                var json = reader.ReadToEnd();
                List<Vehicle>? jsonInput = JsonSerializer.Deserialize<List<Vehicle>>(json, options);
                
                if (jsonInput != null)
                {
                    foreach (var vehicle in jsonInput)
                    {
                        VehicleList.AddToList(vehicle);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
