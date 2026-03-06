using FoodCampus.src.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoodCampus.src.Application.Repositories;

public interface IRestauranteRepository
{
    Task<Restaurante?> GetByIdAsync(int id);
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<int> AddAsync(Restaurante restaurante);
    Task UpdateAsync(Restaurante restaurante);
    Task DeleteAsync(int id);
}
