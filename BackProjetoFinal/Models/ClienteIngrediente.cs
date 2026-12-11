using System.ComponentModel.DataAnnotations;

namespace BackProjetoFinal.Models
{
    public class ClienteIngrediente
    {
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        [Required]
        public int IngredientesId { get; set; }
        public Ingredientes? Ingrediente { get; set; }

        [Required(ErrorMessage = "Informe a quantidade ou observação.")]
        [MaxLength(200)]
        public string ObservacaoQuantidade { get; set; } = string.Empty;
    }
}