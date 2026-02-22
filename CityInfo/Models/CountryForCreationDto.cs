using System.ComponentModel.DataAnnotations;

namespace CityInfo.Models
{
    public class CountryForCreationDto
    {
        [Required]
        [MaxLength(30)]
        public string Name { get; set; }

        [Required]
        public int Population { get; set; }
    }
}
