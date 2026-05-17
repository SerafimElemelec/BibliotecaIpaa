using System.Collections.Generic;

namespace BibliotecaIpaa.Models
{

    public partial class Categoria
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        //public virtual ICollection<Livro> Livros { get; set; } = new List<Livro>();
    }
}