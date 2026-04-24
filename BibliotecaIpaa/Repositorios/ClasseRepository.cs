using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ClasseRepository : BaseRepository
{
    public ClasseRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<Classe>> GetAll()
        => await QueryAsync<Classe>("SELECT * FROM Classe");

    public async Task<Classe> GetById(int id)
        => await QueryFirstAsync<Classe>("SELECT * FROM Classe WHERE Id = @Id", new { Id = id });

    public async Task<int> Insert(Classe c)
        => await ExecuteScalarAsync("INSERT INTO Classe (Nome) VALUES (@Nome); SELECT SCOPE_IDENTITY();", c);

    public async Task<bool> Update(Classe c)
        => await ExecuteAsync("UPDATE Classe SET Nome = @Nome WHERE Id = @Id", c) > 0;

    public async Task<bool> Delete(int id)
        => await ExecuteAsync("DELETE FROM Classe WHERE Id = @Id", new { Id = id }) > 0;

}