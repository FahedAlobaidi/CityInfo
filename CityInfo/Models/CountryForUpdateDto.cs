using System.ComponentModel.DataAnnotations;

namespace CityInfo.Models
{
    public class CountryForUpdateDto
    {
        [Required]
        [MaxLength(30)]
        public string Name { get; set; }

        [Required]
        public int Population { get; set; }
    }
}
