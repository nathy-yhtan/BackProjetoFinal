using System.ComponentModel.DataAnnotations;
using System.Timers;
namespace BackProjetoFinal.Models
{
    public class Ingredientes
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }

        public int GrupoId { get; set; }
        public Grupo? Grupo { get; set; }

        public int RefeicaoId { get; set; }
        public Refeicao? Refeicao { get; set; }

        public ICollection<Prato> Pratos { get; set; } = new List<Prato>();
    }
}
