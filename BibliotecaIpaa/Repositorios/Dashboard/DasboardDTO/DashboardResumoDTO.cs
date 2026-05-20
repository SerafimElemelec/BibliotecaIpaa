using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Repositorios.Dashboard.DasboardDTO
{
    public class DashboardResumoDTO
    {
        public int TotalCategorias { get; set; }
        public int TotalAutores { get; set; }
        public int TotalUsuarios { get; set; }
        public int TotalEmprestimos { get; set; }
        public int TotalAlunos { get; set; }
        public int TotalLivros { get; set; }
    }
}
