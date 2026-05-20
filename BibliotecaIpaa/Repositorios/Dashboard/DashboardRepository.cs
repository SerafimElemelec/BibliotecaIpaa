using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Repositorios.Dashboard.DasboardDTO;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BibliotecaIpaa.Repositorios.Dashboard
{
    public class RelatorioRepository : BaseRepository
    {
        public RelatorioRepository(ConnectionFactory factory) : base(factory) { }

        // TOP 10 LIVROS
        public async Task<IEnumerable<TOP10DTO>> GetTop10Livros()
        {
            var conn = _connectionFactory.CreateConnection();

            string sql = @"
            SELECT TOP 10
                L.Id,
                L.Titulo,
                COUNT(E.IdLivro) AS TotalEmprestimos
            FROM Livro L
            LEFT JOIN Emprestimo E ON E.IdLivro = L.Id
            GROUP BY L.Id, L.Titulo
            ORDER BY TotalEmprestimos DESC;
        ";
            return await conn.QueryAsync<TOP10DTO>(sql);
        }

        // LIVROS POR MÊS
        public async Task<IEnumerable<PORMESDTO>> GetPorMes()
        {
            var conn = _connectionFactory.CreateConnection();

            string sql = @"
            SELECT 
                L.Id,
                L.Titulo,
                YEAR(E.DataEmprestimo) AS Ano,
                MONTH(E.DataEmprestimo) AS Mes,
                COUNT(E.IdLivro) AS TotalEmprestimos
            FROM Emprestimo E
            INNER JOIN Livro L ON E.IdLivro = L.Id
            GROUP BY 
                L.Id,
                L.Titulo,
                YEAR(E.DataEmprestimo),
                MONTH(E.DataEmprestimo)
            ORDER BY 
                Ano DESC,
                Mes DESC,
                TotalEmprestimos DESC;
        ";

            return await conn.QueryAsync<PORMESDTO>(sql);
        }

        // TOP 3 POR MÊS
        public async Task<IEnumerable<TOP3PORMESDTO>> GetTop3PorMes()
        {
            var conn = _connectionFactory.CreateConnection();

            string sql = @"
            WITH Ranking AS (
                SELECT 
                    L.Id,
                    L.Titulo,
                    FORMAT(E.DataEmprestimo, 'yyyy-MM') AS AnoMes,
                    COUNT(*) AS TotalEmprestimos,
                    ROW_NUMBER() OVER (
                        PARTITION BY FORMAT(E.DataEmprestimo, 'yyyy-MM')
                        ORDER BY COUNT(*) DESC
                    ) AS RankMes
                FROM Emprestimo E
                INNER JOIN Livro L ON E.IdLivro = L.Id
                GROUP BY 
                    L.Id,
                    L.Titulo,
                    FORMAT(E.DataEmprestimo, 'yyyy-MM')
            )
            SELECT *
            FROM Ranking
            WHERE RankMes <= 3
            ORDER BY AnoMes DESC, RankMes;
        ";
            return await conn.QueryAsync<TOP3PORMESDTO>(sql);
        }

        public async Task<IEnumerable<TOPALUNOSDTO>> GetTopAlunos()
        {
            var conn = _connectionFactory.CreateConnection();

            string sql = @"
        SELECT TOP 10
            A.Nome,
            A.SobreNome,
            COUNT(*) AS TotalEmprestimos
        FROM Emprestimo E
        INNER JOIN Aluno A ON E.IdAluno = A.Id
        GROUP BY A.Nome, A.SobreNome
        ORDER BY TotalEmprestimos DESC;
    ";

            return await conn.QueryAsync<TOPALUNOSDTO>(sql);
        }
    }
}
