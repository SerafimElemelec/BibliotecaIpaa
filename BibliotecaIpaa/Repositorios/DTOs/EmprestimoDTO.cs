using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Repositorios.DTOs
{
    public class EmprestimoDTO
    {
        public int Id { get; set; }
        public int IdAluno { get; set; }
        public string Nome { get; set; }
        public int IdLivro { get; set; }
        public string Titulo { get; set; }
        public DateTime? DataEmprestimo { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public DateTime DataPrevista { get; set; }
        public string Estado { get; set; }
    }
}
