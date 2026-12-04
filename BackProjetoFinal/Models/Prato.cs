using System.ComponentModel.DataAnnotations;
using System.Timers;
namespace BackProjetoFinal.Models
{
    public class Prato
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public ICollection<Ingredientes> Ingredientes { get; set; } = new List<Ingredientes>();
    }
}
