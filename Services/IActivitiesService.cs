using BeinHaZmanimFinderAPI.Repositories;
using BeinHaZmanimFinderAPI.Models;

namespace BeinHaZmanimFinderAPI.Services;

public interface IActivitiesService

{
    Task<IEnumerable<ActivityPlace>> GetAllAsync();
    Task<ActivityPlace?> GetByIdAsync(int id);
    Task<ActivityPlace?> CreateAsync(ActivityPlace act);
    Task<bool> UpdateAsync(int id, ActivityPlace updatedAct);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ActivityPlace>> SearchOptionalAsync(string? category, string? city,
                                                                             decimal? maxPrice, string? audience);
}