using System.ComponentModel.DataAnnotations;
using System.Timers;
namespace BackProjetoFinal.Models
{
    public class Prato
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public int? RefeicaoId { get; set; }
        public Refeicao? Refeicao { get; set; }

        public ICollection<Ingredientes> Ingredientes { get; set; } = new List<Ingredientes>();
        //public object PratoIngredientes { get; internal set; }
    }
}
