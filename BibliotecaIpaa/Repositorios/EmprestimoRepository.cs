using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class EmprestimoRepository : BaseRepository
{
    public EmprestimoRepository(ConnectionFactory factory) : base(factory) { }

    //public async Task<IEnumerable<Emprestimo>> GetCompleto()
    //{
    //    using (var conn = _connectionFactory.CreateConnection())
    //    {
    //        string sql = @"
    //        SELECT E.*, A.*, L.*
    //        FROM Emprestimo E
    //        JOIN Aluno A ON E.IdAluno = A.Id
    //        JOIN Livro L ON E.IdLivro = L.Id";

    //        return await conn.QueryAsync<Emprestimo, Aluno, Livro, Emprestimo>(
    //            sql,
    //            (emp, aluno, livro) =>
    //            {
    //                emp.IdAlunoNavigation = aluno;
    //                emp.IdLivroNavigation = livro;
    //                return emp;
    //            },
    //            splitOn: "Id,Id"
    //        );
    //    }
    //}
    public async Task<IEnumerable<Emprestimo>> GetAll()
       => await QueryAsync<Emprestimo>("SELECT * FROM Emprestimo");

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