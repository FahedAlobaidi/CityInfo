using CityInfo.Entities;
using CityInfo.Helpers;
using CityInfo.ResourceParameters;

namespace CityInfo.Services
{
    public interface ICityInfoRepository
    {
        Task<IEnumerable<City>> GetCitiesAsync();

        Task<PagedList<City>> GetCitiesAsync(SiteResourceParameters siteResourceParameters);

        Task<City?> GetCityAsync(int cityId, bool includePointOfInterest);

        Task<IEnumerable<PointOfInterest>> GetPointOfInterestsAsync(int cityId,string? name,string? searchQuery, int pageNumber, int pageSize);

        Task<bool> IsCityExistAsync(int cityId);

        Task<PointOfInterest?> GetPointOfInterestAsync(int cityId, int pointOfInterest);

        Task AddPointOfInterestForCityAsync(int cityId, PointOfInterest pointOfInterest);

        Task<bool> IsCityNameMatchesCityIdAsync(string? cityName, int cityId);

        Task<bool> SaveChangesAsync();
    }
}
