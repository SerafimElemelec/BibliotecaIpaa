using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PeriodoRepository : BaseRepository
{
    public PeriodoRepository(ConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<Periodo>> GetAll()
          => await QueryAsync<Periodo>("SELECT * FROM Periodo");

    public async Task<Periodo> GetById(int id)
        => await QueryFirstAsync<Periodo>("SELECT * FROM Periodo WHERE Id = @Id", new { Id = id });

    public async Task<int> Insert(Periodo p)
        => await ExecuteScalarAsync("INSERT INTO Periodo (Nome) VALUES (@Nome); SELECT SCOPE_IDENTITY();", p);

    public async Task<bool> Update(Periodo p)
        => await ExecuteAsync("UPDATE Periodo SET Nome = @Nome WHERE Id = @Id", p) > 0;

    public async Task<bool> Delete(int id)
        => await ExecuteAsync("DELETE FROM Periodo WHERE Id = @Id", new { Id = id }) > 0;

}