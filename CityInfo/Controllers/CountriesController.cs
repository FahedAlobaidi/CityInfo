using CityInfo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace CityInfo.Controllers
{
    [Route("api/countries")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<CountryDto>> GetCountries()
        {
            var countries = CountriesDataStore.current.Countries;

            return Ok(countries);
        }

        [HttpGet("{countryId}",Name ="GetCountry")]
        public ActionResult<CountryDto> GetCountry(int countryId)
        {
            var country = CountriesDataStore.current.Countries.FirstOrDefault(item => item.Id == countryId);

            if (country == null)
            {
                return NotFound();
            }

            return Ok(country);
        }

        [HttpPost]
        public ActionResult<CountryDto> CreaateCountry(CountryForCreationDto createdCountry)
        {
             
            var maxCountryId = CountriesDataStore.current.Countries.Max(item => item.Id);

            var finalCountry = new CountryDto()
            {
                Id = maxCountryId + 1,
                Name = createdCountry.Name,
                Population = createdCountry.Population
            };

            CountriesDataStore.current.Countries.Add(finalCountry);

            return CreatedAtRoute("GetCountry", new
            {
                countryId = finalCountry.Id,

            },finalCountry);
        }

        [HttpPut("{countryId}")]
        public ActionResult UpdateCountry(int countryId,CountryForUpdateDto updateDto)
        {
            var country = CountriesDataStore.current.Countries.FirstOrDefault(item => item.Id ==countryId);

            if (country == null)
            {
                return NotFound();
            }

            country.Name = updateDto.Name;
            country.Population = updateDto.Population;

            return NoContent();
        }

        [HttpPatch("countryId")]
        public ActionResult PartiallyUpdateCountry(int countryId,JsonPatchDocument<CountryForUpdateDto> patchDocument)
        {
            var country = CountriesDataStore.current.Countries.FirstOrDefault(country => country.Id == countryId);

            if (country == null)
            {
                return NotFound();
            }

            var countryForPatch = new CountryForUpdateDto()
            {
                Name = country.Name,
                Population = country.Population
            };

            patchDocument.ApplyTo(countryForPatch, ModelState);

            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (!TryValidateModel(countryForPatch))
            {
                return BadRequest();
            }

            country.Name = countryForPatch.Name;
            country.Population = countryForPatch.Population;

            return NoContent();
        }
    }
}
