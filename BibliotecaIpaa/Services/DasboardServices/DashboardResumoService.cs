using BibliotecaIpaa.Repositorios.Dashboard;
using BibliotecaIpaa.Repositorios.Dashboard.DasboardDTO;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Services.DasboardServices
{
    public class DashboardResumoService
    {
        private readonly DashboardResumoRepository _repo;

        public DashboardResumoService(DashboardResumoRepository repo)
        {
            _repo = repo;
        }
        public Task<DashboardResumoDTO> GetResumo()
            => _repo.GetResumo();
    }
}
