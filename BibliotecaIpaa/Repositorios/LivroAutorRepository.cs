using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using BibliotecaIpaa.Repositorios.DTOs;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LivroAutorRepository : BaseRepository
{
    public LivroAutorRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<AutorLivroDTO>> GetAll()
    {
        var conn = _connectionFactory.CreateConnection();

        string sql = @"SELECT 
                        A.Nome AS Autor,
                        LA.IdAutor AS IdAutor,
                        L.Titulo AS Titulo,
                        LA.IdLivro AS IdLivro
                    FROM LivroAutor LA
                    JOIN Livro L ON LA.IdLivro = L.Id
                    JOIN Autor A ON LA.IdAutor = A.Id
                    ORDER BY A.Id DESC;
        ";
        return await conn.QueryAsync<AutorLivroDTO>(sql);
    }

    public Task<int> Insert(AutorLivro al)
        => ExecuteScalarAsync(@"
            INSERT INTO LivroAutor (IdLivro, IdAutor)
            VALUES (@IdLivro, @IdAutor)
        ", al);

    public Task<int> Delete(int idLivro, int idAutor)
         => ExecuteAsync(@"
            DELETE FROM LivroAutor 
            WHERE IdLivro = @IdLivro AND IdAutor = @IdAutor
        ", new { IdLivro = idLivro, IdAutor = idAutor });

}