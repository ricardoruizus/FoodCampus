using FoodCampus.src.Application.Repositories;
using FoodCampus.src.Entities;
using FoodCampus.src.Infrastructure.Models;
using FoodCampus.src.Application.Mappers;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FoodCampus.src.Infrastructure.Repositories;

public class RestauranteRepository : IRestauranteRepository
{
    private readonly string _connectionString;

    // In a real application, the connection string would be injected via configuration
    public RestauranteRepository(string connectionString = "Data Source=.;Initial Catalog=rruiz_UTM;Integrated Security=True;TrustServerCertificate=True")
    {
        _connectionString = connectionString;
    }

    public async Task<Restaurante?> GetByIdAsync(int id)
    {
        var sql = "SELECT Id, Nombre, Especialidad, HorarioApertura, HorarioCierre FROM Restaurante WHERE Id = @Id";
        using (var connection = new SqlConnection(_connectionString))
        {
            var model = await connection.QueryFirstOrDefaultAsync<RestauranteModel>(sql, new { Id = id });
            return model?.ToDomain();
        }
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        var sql = "SELECT Id, Nombre, Especialidad, HorarioApertura, HorarioCierre FROM Restaurante";
        using (var connection = new SqlConnection(_connectionString))
        {
            var models = await connection.QueryAsync<RestauranteModel>(sql);
            return models.Select(m => m.ToDomain())!; // ToDomain can return null, but QueryAsync won't return null models here.
        }
    }

    public async Task<int> AddAsync(Restaurante restaurante)
    {
        var sql = @"
            INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre)
            VALUES (@Nombre, @Especialidad, @HorarioApertura, @HorarioCierre);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        using (var connection = new SqlConnection(_connectionString))
        {
            var id = await connection.ExecuteScalarAsync<int>(sql, new
            {
                restaurante.Nombre,
                restaurante.Especialidad,
                restaurante.HorarioApertura,
                restaurante.HorarioCierre
            });
            return id;
        }
    }

    public async Task UpdateAsync(Restaurante restaurante)
    {
        var sql = @"
            UPDATE Restaurante
            SET
                Nombre = @Nombre,
                Especialidad = @Especialidad,
                HorarioApertura = @HorarioApertura,
                HorarioCierre = @HorarioCierre
            WHERE Id = @Id;";
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.ExecuteAsync(sql, new
            {
                restaurante.Nombre,
                restaurante.Especialidad,
                restaurante.HorarioApertura,
                restaurante.HorarioCierre,
                restaurante.Id
            });
        }
    }

    public async Task DeleteAsync(int id)
    {
        var sql = "DELETE FROM Restaurante WHERE Id = @Id";
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
