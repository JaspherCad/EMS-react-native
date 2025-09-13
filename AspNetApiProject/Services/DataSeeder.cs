using AspNetApiProject.Data;
using AspNetApiProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetApiProject.Services
{
    public static class DataSeeder
    {
        public static async Task SeedDataAsync(ApplicationDbContext context)
        {
            // Check if data already exists
            if (await context.Hospitals.AnyAsync() || await context.EmsBases.AnyAsync())
            {
                return; // Data already seeded
            }

            // Seed EMS Bases (matching your FastAPI data)
            var emsBases = new List<EmsBase>
            {
                new EmsBase
                {
                    Id = 163,
                    BaseName = "163 Base - Barangay Hall IVC",
                    Latitude = 14.6270218,
                    Longitude = 121.0797032,
                    Status = "Available",
                    LastAvailableTime = DateTime.UtcNow
                },
                new EmsBase
                {
                    Id = 166,
                    BaseName = "166 Base - CHO Office, Barangay Sto.niño",
                    Latitude = 14.6399746,
                    Longitude = 121.0965973,
                    Status = "Available",
                    LastAvailableTime = DateTime.UtcNow
                },
                new EmsBase
                {
                    Id = 167,
                    BaseName = "167 Base - Barangay Hall Kalumpang",
                    Latitude = 14.624179,
                    Longitude = 121.0933239,
                    Status = "Available",
                    LastAvailableTime = DateTime.UtcNow
                },
                new EmsBase
                {
                    Id = 164,
                    BaseName = "164 Base - DRRMO Building, Barangay Fortune",
                    Latitude = 14.6628689,
                    Longitude = 121.1214235,
                    Status = "Available",
                    LastAvailableTime = DateTime.UtcNow
                },
                new EmsBase
                {
                    Id = 165,
                    BaseName = "165 Base - St. Benedict Barangay Nangka",
                    Latitude = 14.6737274,
                    Longitude = 121.108795,
                    Status = "Available",
                    LastAvailableTime = DateTime.UtcNow
                },
                new EmsBase
                {
                    Id = 169,
                    BaseName = "169 Base - Pugad Lawin, Barangay Fortune",
                    Latitude = 14.6584306,
                    Longitude = 121.1312048,
                    Status = "Available",
                    LastAvailableTime = DateTime.UtcNow
                }
            };

            // Seed Hospitals (sample data - you can update with your actual hospital dataset)
            var hospitals = new List<Hospital>
            {
                new Hospital
                {
                    Id = 1,
                    HospitalName = "Amang Rodriguez Memorial Medical Center",
                    Level = "3",
                    Latitude = 14.6361025,
                    Longitude = 121.0984445,
                    HasER = true
                },
                new Hospital
                {
                    Id = 2,
                    HospitalName = "Marikina Valley Medical Center",
                    Level = "2",
                    Latitude = 14.6400000,
                    Longitude = 121.1000000,
                    HasER = true
                },
                new Hospital
                {
                    Id = 3,
                    HospitalName = "Marikina City Health Center",
                    Level = "1",
                    Latitude = 14.6500000,
                    Longitude = 121.1100000,
                    HasER = false
                }
                // Add more hospitals as needed based on your hospital dataset
            };

            // Use explicit ID insertion for PostgreSQL
            foreach (var emsBase in emsBases)
            {
                context.Entry(emsBase).Property("Id").CurrentValue = emsBase.Id;
            }
            await context.EmsBases.AddRangeAsync(emsBases);
            await context.SaveChangesAsync();

            foreach (var hospital in hospitals)
            {
                context.Entry(hospital).Property("Id").CurrentValue = hospital.Id;
            }
            await context.Hospitals.AddRangeAsync(hospitals);
            await context.SaveChangesAsync();
        }
    }
}
