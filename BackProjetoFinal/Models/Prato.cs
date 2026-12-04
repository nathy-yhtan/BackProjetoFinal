using System.ComponentModel.DataAnnotations;
using System.Timers;
namespace BackProjetoFinal.Models
{
    public class Prato
    {
        public int Id { get; set; }

        [Required]
        public DateTime DataHora { get; set; }

        public int RefeicaoId { get; set; }
        public Refeicao? Refeicao { get; set; }
    }
}
