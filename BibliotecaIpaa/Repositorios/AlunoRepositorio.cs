using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AlunoRepository : BaseRepository
{
    public AlunoRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<AlunoListaDTO>> GetAll()
    {
        var conn = _connectionFactory.CreateConnection();

        string sql = @" 
        SELECT
            A.Id,
            A.Nome, 
            A.SobreNome, 
            A.NumeroEstudante,
            C.Nome AS Classe,
            P.Nome AS Periodo,
            T.Nome AS Turma,
            T.Id As IdTurma,
            A.DataCadastro
        FROM Aluno A
        JOIN Turma T ON A.IdTurma = T.Id
        JOIN Classe C ON T.IdClasse = C.Id
        JOIN Periodo P ON T.IdPeriodo = P.Id
        ORDER BY A.Id DESC;
    ";

        return await conn.QueryAsync<AlunoListaDTO>(sql);
    }
    public async Task<IEnumerable<Aluno>> GetCompleto()
    {
        var conn = _connectionFactory.CreateConnection();

        string sql = @"
        SELECT 
            A.Id, A.Nome, A.SobreNome, A.NumeroMatricula, A.DataCadastro,

            T.Id, T.Nome, T.IdClasse, T.IdPeriodo,

            C.Id, C.Nome,

            P.Id, P.Nome

        FROM Aluno A
        INNER JOIN Turma T ON A.IdTurma = T.Id
        INNER JOIN Classe C ON T.IdClasse = C.Id
        INNER JOIN Periodo P ON T.IdPeriodo = P.Id;
    ";
            var result = await conn.QueryAsync<Aluno, Turma, Classe, Periodo, Aluno>(
            sql,
            (aluno, turma, classe, periodo) =>
            {
                turma.Classe = classe;
                turma.Periodo = periodo;
                aluno.Turma = turma;
                return aluno;
            },
            splitOn: "Id,Id,Id"
        );

        return result;
    }

    public async Task<Aluno> GetById(int id)
    {
        return await QueryFirstAsync<Aluno>(
            "SELECT * FROM Aluno WHERE Id = @Id",
            new { Id = id });
    }

    public async Task<int> Insert(Aluno aluno)
    {
        string sql = @"INSERT INTO Aluno (Nome, NumeroEstudante, IdTurma, Sobrenome)
        VALUES (@Nome, @NumeroEstudante, @IdTurma, @Sobrenome);
        SELECT CAST(SCOPE_IDENTITY() AS INT);";

        return await ExecuteScalarAsync(sql, aluno);
    }

    public async Task<bool> Update(Aluno aluno)
    {
        string sql = @"UPDATE Aluno
        SET Nome = @Nome,
            Sobrenome = @Sobrenome,
            NumeroEstudante = @NumeroEstudante,
            IdTurma = @IdTurma
        WHERE Id = @Id";

        return await ExecuteAsync(sql, aluno) > 0;
    }
    public async Task<bool> Delete(int id)
    {
        return await ExecuteAsync(
            "DELETE FROM Aluno WHERE Id = @Id",
            new { Id = id }) > 0;
    }
}