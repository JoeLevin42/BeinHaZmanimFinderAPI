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


}
