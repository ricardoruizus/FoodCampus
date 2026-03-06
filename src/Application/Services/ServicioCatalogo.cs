using FoodCampus.src.Application.Repositories;
using FoodCampus.src.Application.DTOs;
using FoodCampus.src.Application.Mappers;
using FoodCampus.src.Entities; // Added for Restaurante entity
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FoodCampus.src.Application.Services;

public class ServicioCatalogo
{
    private readonly IRestauranteRepository _restauranteRepository;

    public ServicioCatalogo(IRestauranteRepository restauranteRepository)
    {
        _restauranteRepository = restauranteRepository; // Corrected: Initialize the repository
    }

    public async Task<Restaurante?> GetRestauranteByIdAsync(int id)
    {
        return await _restauranteRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<RestauranteDto>> GetAllRestaurantesAsync()
    {
        var restaurantes = await _restauranteRepository.GetAllAsync();
        return restaurantes.Select(r => r.ToDto())!;
    }

    public async Task<int> AddAsync(Restaurante restaurante)
    {
        return await _restauranteRepository.AddAsync(restaurante);
    }
}
