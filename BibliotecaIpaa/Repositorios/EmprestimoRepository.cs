using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class EmprestimoRepository : BaseRepository
{
    public EmprestimoRepository(ConnectionFactory factory) : base(factory) { }

    //public async Task<IEnumerable<Emprestimo>> GetAll()
    //   => await QueryAsync<Emprestimo>("SELECT * FROM Emprestimo");
    public async Task<IEnumerable<EmprestimoDTO>> GetAll()
    {
        var conn = _connectionFactory.CreateConnection();

        string sql = @"
                  SELECT 
                        E.Id,
                        A.Id AS IdAluno,
                        A.Nome AS Nome,
                        A.Sobrenome AS Sobrenome,
                        L.Id AS IdLivro,
                        L.Titulo AS Titulo,
                        E.DataEmprestimo,
                        E.DataDevolucao,
                        E.DataPrevista,
                        E.Estado
                    FROM Emprestimo E
                    JOIN Aluno A ON E.IdAluno = A.Id
                    JOIN Livro L ON E.IdLivro = L.Id
                    ORDER BY E.Id DESC;
                 ";
        return await conn.QueryAsync<EmprestimoDTO>(sql);
    }

    public async Task<Emprestimo> GetById(int id)
        => await QueryFirstAsync<Emprestimo>("SELECT * FROM Emprestimo WHERE Id = @Id", new { Id = id });

    public async Task<int> Insert(Emprestimo e)
    {
        return await ExecuteScalarAsync(
            @"INSERT INTO Emprestimo 
        (IdAluno, IdLivro, DataEmprestimo, DataPrevista, Estado) 
        VALUES (@IdAluno, @IdLivro, @DataEmprestimo, @DataPrevista, @Estado);
        SELECT CAST(SCOPE_IDENTITY() AS INT);",
            e);
    }

    public async Task<bool> Update(Emprestimo e)
    {
        return await ExecuteAsync(
            @"UPDATE Emprestimo 
          SET DataDevolucao = @DataDevolucao,
              Estado = @Estado
          WHERE Id = @Id",
            e) > 0;
    }
    public async Task<bool> Delete(int id)
        => await ExecuteAsync("DELETE FROM Emprestimo WHERE Id=@Id", new { Id = id }) > 0;
}