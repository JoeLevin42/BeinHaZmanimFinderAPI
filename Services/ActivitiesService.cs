using BeinHaZmanimFinderAPI.Repositories;
using BeinHaZmanimFinderAPI.Models;


namespace BeinHaZmanimFinderAPI.Services;
public class ActivitiesService : IActivitiesService
{
    private IActivitiesRepository _activitiesRepo;
    public ActivitiesService(IActivitiesRepository activitiesRepository)
    {
        _activitiesRepo = activitiesRepository;
    }

    public async Task<IEnumerable<ActivityPlace>> GetAllAsync()
    {
        var allAct = await _activitiesRepo.GetAllAsync();
        return allAct;
    }

    public async Task<ActivityPlace?> GetByIdAsync(int id)
    {
        var theAct = await _activitiesRepo.GetByIdAsync(id);
        if (theAct == null)
        {
            return null;
        }
        return theAct;
    }

    public async Task<ActivityPlace?> CreateAsync(ActivityPlace act)
    {
        //Dont see right now what to validate just transfer him
        var createdAct = await _activitiesRepo.AddAsync(act);
        if (createdAct == null)
        {
            return null;
        }

        return createdAct;
    }

    public async Task<bool> UpdateAsync(int id, ActivityPlace updatedAct)
    {
        //Something to validate????
        var isUpdated = await _activitiesRepo.UpdateAsync(id, updatedAct);

        return isUpdated;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        //
        var isDeleted = await _activitiesRepo.DeleteAsync(id);
        return isDeleted;
    }

    //LINQ

    public async Task<IEnumerable<ActivityPlace>> SearchOptionalAsync(string? category , string? city,
                                                                             decimal? maxPrice, string? audience)
    {
        var allAct = await _activitiesRepo.GetAllAsync();
        var query = allAct;
        if (category != null)
        {
            query = query.Where(a => a.Category == category);
        }
        if (city != null)
            {
                query = query.Where(a => a.City == city);
            }
        if (maxPrice != null)
        {
            query = query.Where(a => a.PricePerPerson <= maxPrice);
        }
        if (audience != null)
        {
            query = query.Where(a => a.TargetAudience == audience);
        }
        
        var result = query.OrderBy(a => a.PricePerPerson).
                ThenBy(a => a.Name).ToList();

        return result;
    }
}
