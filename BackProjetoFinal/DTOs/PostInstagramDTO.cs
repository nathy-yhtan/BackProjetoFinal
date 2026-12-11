using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.DTOs
{
    public class PostInstagramDTO
    {
        [Required(ErrorMessage = "A URL da imagem é obrigatória.")]
        public string ImagemUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "A legenda do post é obrigatória.")]
        [MaxLength(500, ErrorMessage = "A legenda deve ter no máximo 500 caracteres.")]
        public string Legenda { get; set; } = string.Empty;

        public string? LinkInstagram { get; set; }
    }
}