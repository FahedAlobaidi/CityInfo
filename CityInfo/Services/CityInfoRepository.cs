using CityInfo.DbContexts;
using CityInfo.Entities;
using CityInfo.Helpers;
using CityInfo.ResourceParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CityInfo.Services
{
    public class CityInfoRepository : ICityInfoRepository
    {
        private readonly CityInfoContext _context;

        public CityInfoRepository(CityInfoContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<City>> GetCitiesAsync()
        {
            return await _context.cities.OrderBy(item => item.Name).ToListAsync();
        }

        public async Task<PagedList<City>> GetCitiesAsync(SiteResourceParameters siteResourceParameters)
        {
            

            var citiesCollection = _context.cities as IQueryable<City>;//deffered execution(waiting to run)

            if (!string.IsNullOrWhiteSpace(siteResourceParameters.Name))//its better than (string.IsNullOrEmpty(name)) bcs this will checks for: if the name is null,if name="" (empty) and if name=" " space accident
            {
                siteResourceParameters.Name = siteResourceParameters.Name.Trim();
                citiesCollection = citiesCollection.Where(city => city.Name == siteResourceParameters.Name);
            }

            if (!string.IsNullOrWhiteSpace(siteResourceParameters.SearchQuery))
            {
                siteResourceParameters.SearchQuery = siteResourceParameters.SearchQuery.Trim();
                citiesCollection = citiesCollection.Where(city => city.Name.Contains(siteResourceParameters.SearchQuery) || (city.Description != null && city.Description.Contains(siteResourceParameters.SearchQuery)));
            }

            var pagedList =await PagedList<City>.CreatePaginationAsync(citiesCollection,siteResourceParameters.PageNumber,siteResourceParameters.PageSize);

            return pagedList;
        }

        public async Task<City?> GetCityAsync(int cityId,bool includePointOfInterest)
        {
            if (includePointOfInterest)
            {
                // return await _context.cities.Where(item => item.Id == cityId).Include(item=>item.PointOfInterest).FirstOrDefaultAsync();
                return await _context.cities.Include(item => item.PointOfInterest).Where(item => item.Id == cityId).FirstOrDefaultAsync();
            }

            return await _context.cities.Where(item => item.Id == cityId).FirstOrDefaultAsync();

        }

        public async Task<bool> IsCityExistAsync(int cityId)
        {
            return await _context.cities.AnyAsync(item => item.Id == cityId);
        }

        public async Task<PointOfInterest?> GetPointOfInterestAsync(int cityId, int pointOfInterestId)
        {
            return await _context.pointOfInterests.Where(item => item.CityId == cityId && item.Id == pointOfInterestId).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PointOfInterest>> GetPointOfInterestsAsync(int cityId)
        {
            return await _context.pointOfInterests.Where(item => item.CityId == cityId).ToListAsync();
        }

        public async Task<IEnumerable<PointOfInterest>> GetPointOfInterestsAsync(int cityId,string? name, string? searchQuery,int pageNumber,int pageSize)
        {
            var pointOfinterestCollection = _context.pointOfInterests as IQueryable<PointOfInterest>;

            if (!string.IsNullOrWhiteSpace(name))
            {
                name = name.Trim();

                pointOfinterestCollection= pointOfinterestCollection.Where(point => point.Name == name);
            }

            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchQuery = searchQuery.Trim();

                pointOfinterestCollection = pointOfinterestCollection.Where(point => point.Name.Contains(searchQuery) || (point.Description != null && point.Description.Contains(searchQuery)));
            }

            return await pointOfinterestCollection.Where(point => point.CityId == cityId).AppltPaging(pageNumber, pageSize).ToListAsync();
        }

        public async Task AddPointOfInterestForCityAsync(int cityId, PointOfInterest pointOfInterest)
        {
            var city = await GetCityAsync(cityId,false);

            if (city != null)
            {
                city.PointOfInterest.Add(pointOfInterest);
            }
        }

        public async Task<bool> IsCityNameMatchesCityIdAsync(string? cityName, int cityId)
        {
            return await _context.cities.AnyAsync(City => (City.Name == cityName) && (City.Id == cityId));
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }

        
    }
}
