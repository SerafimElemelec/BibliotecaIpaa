using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LivroRepository : BaseRepository
{
    public LivroRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<LivroListarDTO>> GetAll()
    {
        var conn = _connectionFactory.CreateConnection();

        string sql = @"SELECT 
                    L.Id,
                    L.Titulo,
                    L.AnoPublicacao,
                    C.Nome AS Categoria,
                    C.Id AS IdCategoria,
                    L.Quantidade
                FROM Livro L
                LEFT JOIN Categoria C ON L.IdCategoria = C.Id
                ORDER BY L.Id DESC;
         ";
        return await conn.QueryAsync<LivroListarDTO>(sql);
    }
    public async Task<IEnumerable<Livro>> GetCompleto()
    {
        using (var conn = _connectionFactory.CreateConnection())
        {
            string sql = @"
            SELECT L.*, C.*
            FROM Livro L
            LEFT JOIN Categoria C ON L.IdCategoria = C.Id";

            return await conn.QueryAsync<Livro, Categoria, Livro>(
                sql,
                (livro, categoria) =>
                {
                    livro.Categoria = categoria;
                    return livro;
                },
                splitOn: "Id"
            );
        }
    }
    public async Task<IEnumerable<Livro>> GetAll1()
       => await QueryAsync<Livro>("SELECT * FROM Livro");

    public async Task<Livro> GetById(int id)
        => await QueryFirstAsync<Livro>("SELECT * FROM Livro WHERE Id = @Id", new { Id = id });

    public async Task<int> Insert(Livro l)
        => await ExecuteScalarAsync(
            "INSERT INTO Livro (Titulo, AnoPublicacao, IdCategoria, Quantidade) VALUES (@Titulo, @AnoPublicacao, @IdCategoria, @Quantidade); SELECT SCOPE_IDENTITY();",
            l);

    public async Task<bool> Update(Livro l)
        => await ExecuteAsync(
            "UPDATE Livro SET Titulo=@Titulo, AnoPublicacao=@AnoPublicacao, IdCategoria=@IdCategoria, Quantidade=@Quantidade WHERE Id=@Id",
            l) > 0;

    public async Task<bool> Delete(int id)
        => await ExecuteAsync("DELETE FROM Livro WHERE Id=@Id", new { Id = id }) > 0;

}