using BibliotecaIpaa.Repositorios.Dashboard;
using BibliotecaIpaa.Repositorios.Dashboard.DasboardDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Services
{
    public class DashboardService
    {
        private readonly RelatorioRepository _repo;

        public DashboardService(RelatorioRepository repo)
        {
            _repo = repo;
        }
        public Task<IEnumerable<TOP10DTO>> Top10()
            => _repo.GetTop10Livros();

        public Task<IEnumerable<PORMESDTO>> PorMes()
            => _repo.GetPorMes();

        public Task<IEnumerable<TOP3PORMESDTO>> Top3PorMes()
            => _repo.GetTop3PorMes();

        public Task<IEnumerable<TOPALUNOSDTO>> TopAlunos()
            => _repo.GetTopAlunos();
    }
}
