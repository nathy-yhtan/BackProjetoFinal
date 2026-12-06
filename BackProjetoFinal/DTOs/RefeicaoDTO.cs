using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.DTOs
{
    public class RefeicaoDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Mínimo de 2 caractéres e máximo de 100.")]
        public string Nome { get; set; } = string.Empty;
    }
}
