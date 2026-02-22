using CityInfo.Entities;
using Microsoft.EntityFrameworkCore;

namespace CityInfo.DbContexts
{
    public class CityInfoContext: DbContext
    {
        public DbSet<City> cities { get; set; }

        public DbSet<PointOfInterest> pointOfInterests { get; set; }

        public CityInfoContext(DbContextOptions<CityInfoContext> options)
            :base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>().HasData(
                    new City("Baghdad")
                    {
                        Id=1,
                        Description= "was one of the best cities in the world",
                    },
                    new City("Amman")
                    {
                        Id = 2,
                        Description = "the city that i lived in for the most of my live",
                    },
                    new City("Dubai")
                    {
                        Id = 3,
                        Description = "most beautiful skyscraper in the world",
                    }
                );

            modelBuilder.Entity<PointOfInterest>().HasData(
                    new PointOfInterest("Central park")
                    {
                        Id=1,
                        CityId=1,
                        Description = "the most visited urban park"
                    },
                    new PointOfInterest("Empire State building")
                    {
                        Id = 2,
                        CityId=1,
                        Description = "skyscraper located in the midtowm"
                    },
                    new PointOfInterest("Burj khalifa")
                    {
                        Id=3,
                        CityId=2,
                        Description = "most beautiful skyscraper in the world",
                    },
                    new PointOfInterest("Camp Nou")
                    {
                        Id=4,
                        CityId=3,
                        Description="biggest staduim in eurpe",
                    }
                    
                );
            base.OnModelCreating(modelBuilder);
        }

        

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //}
    }
}
