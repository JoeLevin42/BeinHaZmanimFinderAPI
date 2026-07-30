using BeinHaZmanimFinderAPI.Models;

namespace BeinHaZmanimFinderAPI.Repositories;


public interface IActivitiesRepository
{
    Task<IEnumerable<ActivityPlace>> GetAllAsync();
    Task<ActivityPlace?> GetByIdAsync(int id);
    Task<ActivityPlace?> AddAsync(ActivityPlace act);
    Task<bool> UpdateAsync(int id, ActivityPlace updatedAct);
    Task<bool> DeleteAsync(int id);
}