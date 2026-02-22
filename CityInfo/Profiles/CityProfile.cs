using AutoMapper;
using CityInfo.Entities;
using CityInfo.Models;

namespace CityInfo.Profiles
{
    public class CityProfile:Profile
    {  
        public CityProfile()
        {
            CreateMap<City, CityWithoutPointOfInterestDto>();
            CreateMap<City, CityDto>();
        }
    }
}
