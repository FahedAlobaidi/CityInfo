using CityInfo.Models;

namespace CityInfo
{
    public class CountriesDataStore
    {
        public List<CountryDto> Countries { get; set; }

        public static CountriesDataStore current { get; } = new CountriesDataStore();

        public CountriesDataStore()
        {
            Countries = new List<CountryDto>()
            {
                new CountryDto()
                {
                    Id=1,
                    Name="Jordan",
                    Population=11000000,
                },
                new CountryDto()
                {
                    Id=2,
                    Name="UAE",
                    Population=9600000,
                },
                new CountryDto()
                {
                    Id=3,
                    Name="Saudi Arabia",
                    Population=35000000,
                }
            };
        }
    }
}
