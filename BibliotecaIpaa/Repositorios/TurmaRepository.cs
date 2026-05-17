using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TurmaRepository : BaseRepository
{
    public TurmaRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<Turma>> GetAll()
    {
        using (var conn = _connectionFactory.CreateConnection())
        {
            string sql = @"
            SELECT T.*, C.*, P.*
            FROM Turma T
            JOIN Classe C ON T.IdClasse = C.Id
            JOIN Periodo P ON T.IdPeriodo = P.Id";

            return await conn.QueryAsync<Turma, Classe, Periodo, Turma>(
                sql,
                (turma, classe, periodo) =>
                {
                    turma.Classe = classe;
                    turma.Periodo = periodo;
                    return turma;
                },
                splitOn: "Id,Id"
            );
        }
    }
    public async Task<IEnumerable<Turma>> GetAll1()
   => await QueryAsync<Turma>(
       @"SELECT
                T.Id,
                T.Nome,
                C.Nome[Classe],
                P.Nome[Período]
            FROM Turma T
            INNER JOIN Classe C ON T.IdClasse = C.Id
            INNER JOIN Periodo P ON T.IdPeriodo = P.Id
            ORDER BY T.Id DESC;"

            );

    public async Task<Turma> GetById(int id)
        => await QueryFirstAsync<Turma>("SELECT * FROM Turma WHERE Id = @Id", new { Id = id });

    public async Task<int> Insert(Turma t)
        => await ExecuteScalarAsync(
            "INSERT INTO Turma (Nome, IdClasse, IdPeriodo) VALUES (@Nome, @IdClasse, @IdPeriodo); SELECT SCOPE_IDENTITY();",
            t);

    public async Task<bool> Update(Turma t)
        => await ExecuteAsync(
            "UPDATE Turma SET Nome = @Nome, IdClasse = @IdClasse, IdPeriodo = @IdPeriodo WHERE Id = @Id",
            t) > 0;

    public async Task<bool> Delete(int id)
        => await ExecuteAsync("DELETE FROM Turma WHERE Id = @Id", new { Id = id }) > 0;
}