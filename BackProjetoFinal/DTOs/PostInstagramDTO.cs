using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.DTOs
{
    public class PostInstagramDTO
    {
        public string? ImagemUrl { get; set; }

        [MaxLength(500, ErrorMessage = "A legenda deve ter no máximo 500 caracteres.")]
        public string? Legenda { get; set; }

        public string? LinkInstagram { get; set; }
    }
}