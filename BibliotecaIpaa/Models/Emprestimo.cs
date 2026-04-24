using System;

namespace BibliotecaIpaa.Models
{

    public partial class Emprestimo
    {
        public int Id { get; set; }

        public int IdAluno { get; set; }

        public int IdLivro { get; set; }

        public DateTime? DataEmprestimo { get; set; }

        public DateTime? DataDevolucao { get; set; }

        public DateTime DataPrevista { get; set; }
        public string Estado { get; set; }

        public virtual Aluno IdAlunoNavigation { get; set; }

        public virtual Livro IdLivroNavigation { get; set; }
    }
}