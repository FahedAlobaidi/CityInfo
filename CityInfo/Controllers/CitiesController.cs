using Asp.Versioning;
using AutoMapper;
using CityInfo.Models;
using CityInfo.ResourceParameters;
using CityInfo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.Controllers
{
    [ApiController]
    //[Authorize]
    [Route("api/v{version:apiVersion}/cities")]
    [ApiVersion(1)]
    [ApiVersion(2)]
    public class CitiesController:ControllerBase
    {
        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;
        const int maxPageSize = 20;

        public CitiesController(ICityInfoRepository cityInfoRepository,IMapper mapper)
        {
            _cityInfoRepository = cityInfoRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CityWithoutPointOfInterestDto>>> GetCities([FromQuery] SiteResourceParameters siteResourceParameters)
        {

            

            var cityEntities = await _cityInfoRepository.GetCitiesAsync(siteResourceParameters);
            //this is different from what i used in author project bcs in that project the cityEntities (the name there is different but for explanation only i used this) itself is a list bcs its inhereted from List here no i sisnt use this and u made a items list property
            return Ok(_mapper.Map<IEnumerable<CityWithoutPointOfInterestDto>>(cityEntities.Items));//cityEntities: is the source and || IEnumerable<CityWithoutPointOfInterestDto>: is the destination

            
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCity(int id,bool includePointOfInterest=false)
        {
            

            var city = await _cityInfoRepository.GetCityAsync(id,includePointOfInterest);

            if (city == null)
            {
                return NotFound();
            }

            if (includePointOfInterest)
            {
                return Ok(_mapper.Map<CityDto>(city));
            }

            
            return Ok(_mapper.Map<CityWithoutPointOfInterestDto>(city));

        }
    }
}
