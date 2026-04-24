using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CategoriaRepository : BaseRepository
{
    public CategoriaRepository(ConnectionFactory factory) : base(factory) { }

    // SELECT ALL
    public async Task<IEnumerable<Categoria>> GetAll()
        => await QueryAsync<Categoria>("SELECT * FROM Categoria");

    // SELECT BY ID
    public async Task<Categoria> GetById(int id)
        => await QueryFirstAsync<Categoria>(
            "SELECT * FROM Categoria WHERE Id = @Id",
            new { Id = id });

    // INSERT
    public async Task<int> Insert(Categoria cat)
        => await ExecuteScalarAsync(
            "INSERT INTO Categoria (Nome) VALUES (@Nome); SELECT SCOPE_IDENTITY();",
            cat);

    // UPDATE
    public async Task<bool> Update(Categoria cat)
        => await ExecuteAsync(
            "UPDATE Categoria SET Nome = @Nome WHERE Id = @Id",
            cat) > 0;

    // DELETE
    public async Task<bool> Delete(int id)
        => await ExecuteAsync(
            "DELETE FROM Categoria WHERE Id = @Id",
            new { Id = id }) > 0;
}