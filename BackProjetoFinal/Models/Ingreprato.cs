using System.ComponentModel.DataAnnotations;
using System.Timers;
namespace BackProjetoFinal.Models
{
    public class Ingreprato
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        public int PratoId { get; set; }
        public Prato? Prato { get; set; }

        public int IngredientesId { get; set; }
        public Ingredientes? Ingredientes { get; set; }
    }
}
