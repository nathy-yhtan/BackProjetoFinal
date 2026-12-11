using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.DTOs
{
    public class ClienteIngredienteDTO
    {
        [Required]
        public int UsuarioId { get; set; }

        [Required]
        public int IngredientesId { get; set; }

        [Required(ErrorMessage = "A quantidade/observação é obrigatória.")]
        [MaxLength(200)]
        public string ObservacaoQuantidade { get; set; } = string.Empty;
    }
}