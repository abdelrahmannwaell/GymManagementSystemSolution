using GymManagementSystemOnline.Contexts;
using GymManagementSystemOnline.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystemOnline.DataSeeding
{
    public static class GymDataSeeding
    {
        /*
         * Serialization: C#  into Json 
         * Deserialization : json into C#
         * JSON:JAVASCRIPT Object Notion
         */

        // Load Data from json  : [folder,File]
        // load data from json into RAM [List <objects>]



        public static async Task SeedAsync(GymDbContext dbContext,string seedFolderPath,ILogger logger,CancellationToken ct = default)
        {
            try
            {
                if(!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedFolderPath);

                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans); //added locally in RAM
                        logger.LogInformation($"Seeded {plans.Count} plans in RAM");
                    }

                }

                if (dbContext.ChangeTracker.HasChanges())  //optimization Ef Core
                    await dbContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "Gym Seeding Has Failed");
                throw;
            }
        }




        private static List<T> LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            // Combile file Path   => files/plans.json

            //var filePath = $"{folderPath}/{fileName}";

            //var filePath = folderPath + "\\" + fileName;

            var filePath = Path.Combine(folderPath, fileName);


            if (!File.Exists(filePath))
                throw new FileNotFoundException("Seeded File Not Found");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };


            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];


        }
    }
}
