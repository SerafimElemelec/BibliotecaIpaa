using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AutorRepository : BaseRepository
{
    public AutorRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<Autor>> GetAll()
        => await QueryAsync<Autor>("SELECT * FROM Autor");

    public async Task<Autor> GetById(int id)
        => await QueryFirstAsync<Autor>("SELECT * FROM Autor WHERE Id = @Id", new { Id = id });

    public async Task<int> Insert(Autor a)
        => await ExecuteScalarAsync("INSERT INTO Autor (Nome) VALUES (@Nome); SELECT SCOPE_IDENTITY();", a);

    public async Task<bool> Update(Autor a)
        => await ExecuteAsync("UPDATE Autor SET Nome = @Nome WHERE Id = @Id", a) > 0;

    public async Task<bool> Delete(int id)
        => await ExecuteAsync("DELETE FROM Autor WHERE Id = @Id", new { Id = id }) > 0;

}