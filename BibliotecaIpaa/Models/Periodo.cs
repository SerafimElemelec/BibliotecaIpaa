using System.Collections.Generic;

namespace BibliotecaIpaa.Models
{
    public partial class Periodo
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public virtual ICollection<Turma> Turmas { get; set; } = new List<Turma>();
    }
}