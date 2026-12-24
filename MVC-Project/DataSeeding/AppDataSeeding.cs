using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.Entities.DetailsEntities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVC_Project.DataSeeding
{
    public static class AppDataSeeding
    {
        /*
        Seeding data :
          1] HasData
          2] Using DbContext
          3] UseSeeding - EF Core 9+
          4] JSON File Seeding 
             C# => JSON [Serialization]
             JSON => C# [Deserialization]
        */
        public static async Task SeedAsync(AppDbContext dbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedFilesPath);
                    if (plans.Count > 0)
                    {
                        //State --> Added
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded {plans.Count} plans");
                    }
                }

                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data seeding failed");
                throw;
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            //Combine the path
            //var filePath = $"{folderPath}/{fileName}";
            //var filePath = folderPath + "\\" + fileName;
            //var filePath = Path.Join(folderPath, fileName);
            var filePath = Path.Combine(folderPath, fileName);

            //Check if the json file exists
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"seed data file not found : {filePath} ");

            //Read the entire json file as a string
            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(new JsonStringEnumConverter());

            /*
              Enum MemberStatus {Active = 1 , Inactive = 2}

              Status : "1" [Json] --> {MemberStatus.Active}

              Status : "Active" [Json] --> [Deserialization] {MemberStatus.Active}
                                       --> [Serialization] [MemberStatus.Active --> "Active"]
            */
            //Deserialize from json into List<T>
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
        }
    }
}
