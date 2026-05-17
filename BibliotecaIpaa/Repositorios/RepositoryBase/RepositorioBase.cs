using BibliotecaIpaa.Controllers.ConnectionString;
using BibliotecaIpaa.Repositorios.DTOs;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

public class BaseRepository
{
    protected readonly ConnectionFactory _connectionFactory;

    public BaseRepository(ConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    //protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
    //{
    //    using (var conn = _connectionFactory.CreateConnection())
    //    {
    //        return await conn.QueryAsync<T>(sql, param);
    //    }
    //}
    protected async Task<IEnumerable<T>> QueryAsync<T>(string sql, object param = null)
    {
        using (var conn = _connectionFactory.CreateConnection())
        {
            return await conn.QueryAsync<T>(sql, param);
        }
    }
    protected async Task<T> QueryFirstAsync<T>(string sql, object param = null)
    {
        using (var conn = _connectionFactory.CreateConnection())
        {
            return await conn.QueryFirstOrDefaultAsync<T>(sql, param);
        }
    }

    protected async Task<int> ExecuteAsync(string sql, object param = null)
    {
        using (var conn = _connectionFactory.CreateConnection())
        {
            return await conn.ExecuteAsync(sql, param);
        }
    }

    protected async Task<int> ExecuteScalarAsync(string sql, object param = null)
    {
        using (var conn = _connectionFactory.CreateConnection())
        {
            return await conn.ExecuteScalarAsync<int>(sql, param);
        }
    }
}