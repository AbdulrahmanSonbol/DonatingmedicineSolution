using DonatingmedicineDAL.Data.Context;
using DonatingmedicineDAL.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DonatingmedicineDAL.Data.DataSeeding
{
    public static class DonatingmedicineDBContextSeeding
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static void SeedData(DonatingmedicineDBContext dbContext, string contentRootPath)
        {
            try
            {
                
                if (dbContext.Users.Count() == 0)
                {
                    var users = LoadDataFromJsonFile<User>(contentRootPath, "users.json");
                    if (users.Count > 0)
                    {
                        dbContext.Users.AddRange(users);
                        dbContext.SaveChanges();
                    }
                }

              
                if (dbContext.Medicines.Count() == 0)
                {
                    var medicines = LoadDataFromJsonFile<Medicine>(contentRootPath, "medicines.json");
                    if (medicines.Count > 0)
                    {
                        dbContext.Medicines.AddRange(medicines);
                        dbContext.SaveChanges();
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed: {ex.Message}");
            }
        }

        private static List<T> LoadDataFromJsonFile<T>(string contentRootPath, string fileName)
        {
            var filePath = Path.Combine(contentRootPath, "wwwroot", "Files", fileName);
            if (!File.Exists(filePath)) return [];

            string jsonData = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<T>>(jsonData, _options) ?? [];
        }
    }
}