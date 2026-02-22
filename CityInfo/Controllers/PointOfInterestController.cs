using Asp.Versioning;
using AutoMapper;
using CityInfo.Entities;
using CityInfo.Models;
using CityInfo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.Controllers
{
    [Route("api/v{version:apiVersion}/cities/{cityId}/pointofinterest")]
   // [Authorize(Policy = "MustBeFromBaghdad")]
    [ApiController]
    [ApiVersion(2)]
    public class PointOfInterestController : ControllerBase
    {

        private readonly ILogger<PointOfInterestController> _logger;
        private readonly IMailService _mailService;
        private readonly ICityInfoRepository _cityInfoRepository;
        private readonly IMapper _mapper;
        const int defaultPageSize = 5;

        public PointOfInterestController(ILogger<PointOfInterestController> logger,IMailService mailService,ICityInfoRepository cityInfoRepository,IMapper mapper)
        {
            _logger = logger;
            _mailService = mailService;
            _cityInfoRepository = cityInfoRepository;
            _mapper = mapper;
        }

        

        [HttpGet]
        public async  Task<ActionResult<IEnumerable<PointOfInterestDto>>> GetPointsOfInterests(int cityId,string? name,string? searchQuery,int pageNumber=1,int pageSize=5)
        {
            // throw new Exception("exception sample");

            if (pageSize < defaultPageSize)
            {
                pageSize = defaultPageSize;
            }

            //var cityName = User.Claims.FirstOrDefault(user => user.Type == "city")?.Value;

            //if (!await _cityInfoRepository.IsCityNameMatchesCityIdAsync(cityName, cityId))
            //{
            //    return Forbid();//403
            //}

            var cityExist = await _cityInfoRepository.IsCityExistAsync(cityId);

            if (!cityExist)
            {
                return NotFound();
            }

            var pointOfInterest = await _cityInfoRepository.GetPointOfInterestsAsync(cityId, name, searchQuery, pageNumber, pageSize);

            if (pointOfInterest == null)
            {

                _logger.LogInformation($"the city with id {cityId} wasnt found");
                return NotFound();

            }

            return Ok(_mapper.Map<IEnumerable< PointOfInterestDto>>(pointOfInterest));

        }

        [HttpGet("{pointOfInterestId}",Name ="GetPointOfInterest")]
        public async Task<ActionResult<PointOfInterestDto>> GetPointOfInterest(int cityId,int pointOfInterestId)
        {
            //var city = CitiesDataStore.Current.Cities.FirstOrDefault(item => item.Id == cityId);

            //if (city == null)
            //{
            //    return NotFound();
            //}

            //var pointOfInterest = city.PointOfInterest.FirstOrDefault(item => item.Id == pointOfInterestId);

            //if (pointOfInterest == null)
            //{
            //    return NotFound();
            //}

            //return pointOfInterest;

            var isCityExist = await _cityInfoRepository.IsCityExistAsync(cityId);

            if (!isCityExist)
            {
                return NotFound();
            }

            var pointOfInterest = await _cityInfoRepository.GetPointOfInterestAsync(cityId, pointOfInterestId);

            if (pointOfInterest == null)
            {
                return NotFound();
            }

            var returnedPointOfInterest = _mapper.Map<PointOfInterestDto>(pointOfInterest);

            return Ok(returnedPointOfInterest);


        }


        [HttpPost]
        public async Task<ActionResult<PointOfInterestDto>> CreatePointOfInterest(int cityId,PointOfInterestForCreationDto pointOfInterest)
        {
            //var city = CitiesDataStore.Current.Cities.FirstOrDefault(item => item.Id == cityId);

            //if (city == null)
            //{
            //    return NotFound();
            //}

            //var maxPointOfInterestId = CitiesDataStore.Current.Cities.SelectMany(item => item.PointOfInterest).Max(item => item.Id);

            //var finalPointOfInterest = new PointOfInterestDto()
            //{
            //    Id = maxPointOfInterestId + 1,
            //    Name = pointOfInterest.Name,
            //    Description = pointOfInterest.Description
            //};

            //city.PointOfInterest.Add(finalPointOfInterest);

            //return CreatedAtRoute("GetPointOfInterest", new
            //{
            //    cityId = cityId,
            //    pointOfInterestId = finalPointOfInterest.Id,
            //}, finalPointOfInterest);


            var IsCityExist = await _cityInfoRepository.IsCityExistAsync(cityId);

            if (!IsCityExist)
            {
                return NotFound();
            }

            var finalPointOfInterest = _mapper.Map<PointOfInterest>(pointOfInterest);
            
            await _cityInfoRepository.AddPointOfInterestForCityAsync(cityId, finalPointOfInterest);

            await _cityInfoRepository.SaveChangesAsync();

            var createdPointOfinterest = _mapper.Map<PointOfInterestDto>(finalPointOfInterest);

            return CreatedAtRoute("GetPointOfInterest", new
            {
                cityId = cityId,
                pointOfInterestId = createdPointOfinterest.Id,
            }, createdPointOfinterest);

        }

        [HttpPut("{pointOfInterestId}")]
        public async Task<ActionResult> UpdatePointOfInterest(int cityId,int pointOfInterestId,PointOfInterestForUpdateDto pointOfInterest)
        {
            //var city = CitiesDataStore.Current.Cities.FirstOrDefault(item => item.Id == cityId);

            //if (city == null)
            //{
            //    return NotFound();
            //}

            //var newPointOfInterest = city.PointOfInterest.FirstOrDefault(item => item.Id == pointOfInterestId);
            //if (newPointOfInterest == null)
            //{
            //    return NotFound();
            //}

            //newPointOfInterest.Name = pointOfInterest.Name;
            //newPointOfInterest.Description = pointOfInterest.Description;

            //return NoContent();

            if(!await _cityInfoRepository.IsCityExistAsync(cityId))
            {
                return NotFound();
            }

            var pointOfInterestEntity =await _cityInfoRepository.GetPointOfInterestAsync(cityId,pointOfInterestId);

            if (pointOfInterestEntity == null)
            {
                return NotFound();
            }

            //_mapper.Map<PointOfInterest>(pointOfInterest);//this is for creation

            _mapper.Map(pointOfInterest, pointOfInterestEntity);//this is for uopdating

            await _cityInfoRepository.SaveChangesAsync();

            return NoContent();
        }

        [HttpPatch("{pointOfInterestId}")]
        public async Task<ActionResult> PartiallyUpdatePointOfInterest(int cityId,int pointOfInterestId,JsonPatchDocument <PointOfInterestForUpdateDto> patchDocument)
        {
            if(!await _cityInfoRepository.IsCityExistAsync(cityId))
            {
                return NotFound();
            }

            var pointOfInterestEntity = await _cityInfoRepository.GetPointOfInterestAsync(cityId, pointOfInterestId);

            if (pointOfInterestEntity == null)
            {
                return NotFound();
            }

            var pointOfInterestForPatch=_mapper.Map<PointOfInterestForUpdateDto>(pointOfInterestEntity);

            patchDocument.ApplyTo(pointOfInterestForPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (!TryValidateModel(pointOfInterestForPatch))
            {
                return BadRequest();
            }

            _mapper.Map(pointOfInterestForPatch, pointOfInterestEntity);

            await _cityInfoRepository.SaveChangesAsync();

            return NoContent();

        }

        [HttpDelete("{pointOfInterestId}")]
        public ActionResult DeletePointOfInterest(int cityId,int pointOfInterestId)
        {
            var city = CitiesDataStore.Current.Cities.FirstOrDefault(item => item.Id == cityId);

            if (city == null)
            {
                return NotFound();
            }

            var pointOfInterest = city.PointOfInterest.FirstOrDefault(item => item.Id == pointOfInterestId);

            if (pointOfInterest == null)
            {
                return NotFound();
            }

            city.PointOfInterest.Remove(pointOfInterest);

            _mailService.Send("point of interest deleted", $"point of interest {pointOfInterest} with id {pointOfInterest.Id} was deleted");

            return NoContent();
        }

    }
}
