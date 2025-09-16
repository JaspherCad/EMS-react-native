using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using AspNetApiProject.Models;

namespace AspNetApiProject.Data
{
    public class ApplicationDbContext: IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        // why DbContextOptions<ApplicationDbContext> options???
        // because this obj will be initiated on Program.cs
        // then program.cs will use the constructor to input the StringConnection of DB location and other configs
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            //did i triggered the options, which is a function??? no. we just passed the definition from program.cs to base(options) and who the fuck knows wherever it is triggered?? like "options()"...
        }

        // Add DbSets for all your models
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<EmsBase> EmsBases { get; set; }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Dispatch> Dispatches { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            

            // Configure relationships
            modelBuilder.Entity<Dispatch>()
                .HasOne(d => d.WhoDispatchedUser)
                .WithMany()
                .HasForeignKey(d => d.WhoDispatchedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Dispatch>()
                .HasOne(d => d.Hospital)
                .WithMany()
                .HasForeignKey(d => d.HospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Dispatch>()
                .HasOne(d => d.EmsBase)
                .WithMany(e => e.Dispatches) //required if there is reverse relationship
                .HasForeignKey(d => d.EmsBaseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Driver relationship
            modelBuilder.Entity<Dispatch>()
                .HasOne(d => d.Driver)
                .WithMany()
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure decimal precision for distance and time fields
            modelBuilder.Entity<Dispatch>()
                .Property(d => d.EmergencyLatitude)
                .HasPrecision(10, 8);

            modelBuilder.Entity<Dispatch>()
                .Property(d => d.EmergencyLongitude)
                .HasPrecision(11, 8);

            modelBuilder.Entity<Dispatch>()
                .Property(d => d.DistanceToHospitalKm)
                .HasPrecision(8, 3);

            modelBuilder.Entity<Dispatch>()
                .Property(d => d.DistanceToEmsBaseKm)
                .HasPrecision(8, 3);

            modelBuilder.Entity<Dispatch>()
                .Property(d => d.EstimatedTotalTimeMin)
                .HasPrecision(8, 2);

            // Configure Driver current location coordinates
            modelBuilder.Entity<Dispatch>()
                .Property(d => d.DriverCurrentLatitude)
                .HasPrecision(10, 8);

            modelBuilder.Entity<Dispatch>()
                .Property(d => d.DriverCurrentLongitude)
                .HasPrecision(11, 8);

            // Configure Hospital coordinates
            modelBuilder.Entity<Hospital>()
                .Property(h => h.Latitude)
                .HasPrecision(10, 8);

            modelBuilder.Entity<Hospital>()
                .Property(h => h.Longitude)
                .HasPrecision(11, 8);

            // Configure EmsBase coordinates
            modelBuilder.Entity<EmsBase>()
                .Property(e => e.Latitude)
                .HasPrecision(10, 8);

            modelBuilder.Entity<EmsBase>()
                .Property(e => e.Longitude)
                .HasPrecision(11, 8);

            modelBuilder.Entity<ApplicationUser>()
                .HasOne(u => u.EmsBase)
                .WithMany(e => e.Drivers) //required if there is reverse relationship
                .HasForeignKey(u => u.EmsBaseId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure UserSession relationships
            modelBuilder.Entity<UserSession>()
                .HasOne(us => us.User)
                .WithMany()
                .HasForeignKey(us => us.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Create index for efficient querying of active sessions
            modelBuilder.Entity<UserSession>()
                .HasIndex(us => new { us.UserId, us.Status, us.LastActivity })
                .HasDatabaseName("IX_UserSession_Active");

            modelBuilder.Entity<EmsBase>().HasData(
                new EmsBase
                {
                    Id = 163,
                    BaseName = "163 Base - Barangay Hall IVC",
                    Latitude = 14.6270218,
                    Longitude = 121.0797032,
                    Status = "Available",
                    LastAvailableTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new EmsBase
                {
                    Id = 166,
                    BaseName = "166 Base - CHO Office, Barangay Sto.niño",
                    Latitude = 14.6399746,
                    Longitude = 121.0965973,
                    Status = "Available",
                    LastAvailableTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new EmsBase
                {
                    Id = 167,
                    BaseName = "167 Base - Barangay Hall Kalumpang",
                    Latitude = 14.624179,
                    Longitude = 121.0933239,
                    Status = "Available",
                    LastAvailableTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new EmsBase
                {
                    Id = 164,
                    BaseName = "164 Base - DRRMO Building, Barangay Fortune",
                    Latitude = 14.6628689,
                    Longitude = 121.1214235,
                    Status = "Available",
                    LastAvailableTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new EmsBase
                {
                    Id = 165,
                    BaseName = "165 Base - St. Benedict Barangay Nangka",
                    Latitude = 14.6737274,
                    Longitude = 121.108795,
                    Status = "Available",
                    LastAvailableTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new EmsBase
                {
                    Id = 169,
                    BaseName = "169 Base - Pugad Lawin, Barangay Fortune",
                    Latitude = 14.6584306,
                    Longitude = 121.1312048,
                    Status = "Available",
                    LastAvailableTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

            modelBuilder.Entity<Hospital>().HasData(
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
                    HospitalName = "Garcia General Hospital",
                    Level = "1",
                    Latitude = 14.6512201,
                    Longitude = 121.1109386,
                    HasER = true
                },
                new Hospital
                {
                    Id = 3,
                    HospitalName = "Saint Anthony Medical Center",
                    Level = "3",
                    Latitude = 14.6245013,
                    Longitude = 121.1027964,
                    HasER = true
                },
                new Hospital
                {
                    Id = 4,
                    HospitalName = "SDS Medical Center",
                    Level = "1",
                    Latitude = 14.6394264,
                    Longitude = 121.1101051,
                    HasER = true
                },
                new Hospital
                {
                    Id = 5,
                    HospitalName = "Saint Victoria Hospital",
                    Level = "1",
                    Latitude = 14.6421814,
                    Longitude = 121.094689,
                    HasER = true
                },
                new Hospital
                {
                    Id = 6,
                    HospitalName = "St. Vincent Hospital",
                    Level = "1",
                    Latitude = 14.6509537,
                    Longitude = 121.1076272,
                    HasER = true
                },
                new Hospital
                {
                    Id = 7,
                    HospitalName = "VT Maternity Hospital",
                    Level = "1",
                    Latitude = 14.6371064,
                    Longitude = 121.09944,
                    HasER = true
                },
                new Hospital
                {
                    Id = 8,
                    HospitalName = "Marikina Doctors Hospital and Medical Center",
                    Level = "3",
                    Latitude = 14.6210693,
                    Longitude = 121.0825904,
                    HasER = true
                },
                new Hospital
                {
                    Id = 9,
                    HospitalName = "Marikina Valley Medical Center",
                    Level = "3",
                    Latitude = 14.6348962,
                    Longitude = 121.1041207,
                    HasER = true
                },
                new Hospital
                {
                    Id = 10,
                    HospitalName = "P. Gonzales Memorial Hospital",
                    Level = "1",
                    Latitude = 14.6491275,
                    Longitude = 121.0984563,
                    HasER = true
                }
            );
        }
    }
}