using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.DTOs
{
    public class PratoDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Mínimo de 2 caractéres e máximo de 100.")]
        public string Nome { get; set; } = string.Empty;

        public int? UsuarioId { get; set; }

        public int? RefeicaoId { get; set; }

        public List<int> IngredientesIds { get; set; } = new();
    }
}
