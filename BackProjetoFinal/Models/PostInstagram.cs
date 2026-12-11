using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.Models
{
    public class PostInstagram
    {
        public int Id { get; set; }

        public string? ImagemUrl { get; set; }

        [MaxLength(500, ErrorMessage = "A legenda deve ter no máximo 500 caracteres.")]
        public string? Legenda { get; set; }

        public string? LinkInstagram { get; set; }

        public DateTime DataPublicacao { get; set; } = DateTime.UtcNow;
    }
}