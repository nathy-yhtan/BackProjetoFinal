using BackProjetoFinal.Models;
using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.DTOs
{
    public class IngredientesDTO
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Mínimo de 2 caractéres e máximo de 100.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o ID do grupo.")]
        public int GrupoId { get; set; }

        [Required(ErrorMessage = "Informe o ID da refeição.")]
        public int RefeicaoId { get; set; }        
    }
}
