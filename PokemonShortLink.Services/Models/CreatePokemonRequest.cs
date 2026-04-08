using System.ComponentModel.DataAnnotations;

namespace PokemonShortLink.Services.Models
{
    public class CreatePokemonRequest
    {
        
        [Required(ErrorMessage = "Pokemon name is required")]
        [RegularExpression(@"^[a-zA-Z\-]+$", ErrorMessage = "Pokemon name can only contain letters and hyphens")]
        [MaxLength(255, ErrorMessage = "Pokemon name cannot exceed 255 characters")]
        public string Name { get; set; } = string.Empty;
    }
}
