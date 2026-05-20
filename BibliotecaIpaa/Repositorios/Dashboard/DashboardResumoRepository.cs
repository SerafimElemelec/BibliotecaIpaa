using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Repositorios.Dashboard.DasboardDTO;
using Dapper;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Repositorios.Dashboard
{
    public class DashboardResumoRepository : BaseRepository
    {
        public DashboardResumoRepository(ConnectionFactory factory) : base(factory) { }

        public async Task<DashboardResumoDTO> GetResumo()
        {
            var conn = _connectionFactory.CreateConnection();

            string sql = @"
                        SELECT
                            (SELECT COUNT(*) FROM Categoria) AS TotalCategorias,
                            (SELECT COUNT(*) FROM Autor) AS TotalAutores,
                            (SELECT COUNT(*) FROM Usuario) AS TotalUsuarios,
                            (SELECT COUNT(*) FROM Emprestimo) AS TotalEmprestimos,
                            (SELECT COUNT(*) FROM Aluno) AS TotalAlunos,
                            (SELECT COUNT(*) FROM Livro) AS TotalLivros;
                    ";
            return await conn.QueryFirstOrDefaultAsync<DashboardResumoDTO>(sql);
        }
    }
}
