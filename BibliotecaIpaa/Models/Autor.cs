using System.Collections.Generic;

namespace BibliotecaIpaa.Models
{

    public partial class Autor
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public virtual ICollection<Livro> IdLivros { get; set; } = new List<Livro>();
    }
}