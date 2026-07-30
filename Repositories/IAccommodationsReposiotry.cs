using BeinHaZmanimFinderAPI.Models;

namespace BeinHaZmanimFinderAPI.Repositories;

public interface IAccommodationsReposiotry
{
    Task<IEnumerable<Accommodation>> GetAllAsync();
    Task<Accommodation?> GetByIdAsync(int id);

    Task<Accommodation?> AddAsync(Accommodation acc);
    Task<bool> UpdateAsync(int id, Accommodation updatedAcc);
    Task<bool> DeleteAsync(int id);
    }