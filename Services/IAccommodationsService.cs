using BeinHaZmanimFinderAPI.Repositories;
using BeinHaZmanimFinderAPI.Models;


namespace BeinHaZmanimFinderAPI.Services;

public interface IAccommodationsService
{

    Task<IEnumerable<Accommodation>> GetAllAsync();
    Task<Accommodation?> GetByIdAsync(int id);
    Task<Accommodation?> CreateAsync(Accommodation acc);
    Task<bool> UpdateAsync(int id, Accommodation acc);
    Task<bool> DeleteAsync(int d);
    Task<IEnumerable<Accommodation>> SearchOptionalAsync(string? city, decimal? maxPrice, bool? accessible);
    Task<IEnumerable<string>> GetAllAccTypesAsync();
}