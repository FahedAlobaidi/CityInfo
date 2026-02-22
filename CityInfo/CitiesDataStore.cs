using CityInfo.Models;

namespace CityInfo
{
    public class CitiesDataStore
    {
        public List<CityDto> Cities { get; set; }

        public static CitiesDataStore Current { get; } = new CitiesDataStore();

        public CitiesDataStore()
        {
            Cities = new List<CityDto>()
            {
                new CityDto()
                {
                    Id=1,
                    Name="Baghdad",
                    Description="was one of the best cities in the world",
                    PointOfInterest = new List<PointOfInterestDto>()
                    {
                        new PointOfInterestDto()
                        {
                            Id=1,
                            Name="Central park",
                            Description="the most visited urban park"
                        },
                        new PointOfInterestDto()
                        {
                            Id=2,
                            Name="Central park",
                            Description="the most visited urban park"
                        }
                    }
                },
                new CityDto()
                {
                    Id=2,
                    Name="Amman",
                    Description="the city that i lived in for the most of my live",
                    PointOfInterest=new List<PointOfInterestDto>()
                    {
                        new PointOfInterestDto()
                        {
                            Id=3,
                            Name="Empire State building",
                            Description="skyscraper located in the midtowm",
                        }
                    }
                },
                new CityDto()
                {
                    Id=3,
                    Name="Dubai",
                    Description="futurestic city",
                    PointOfInterest=new List<PointOfInterestDto>()
                    {
                        new PointOfInterestDto()
                        {
                            Id=4,
                            Name="Burj khalifa",
                            Description="most beautiful skyscraper in the world",
                        }
                    }

                }
            };
        }
    }
}
