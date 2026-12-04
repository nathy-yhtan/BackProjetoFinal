using System.ComponentModel.DataAnnotations;
using System.Timers;
namespace BackProjetoFinal.Models
{
    public class Refeicao
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nome { get; set; }
    }
}
