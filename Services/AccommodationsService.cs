using BeinHaZmanimFinderAPI.Repositories;
using BeinHaZmanimFinderAPI.Models;


namespace BeinHaZmanimFinderAPI.Services;

public class AccommodationsService : IAccommodationsService
{
    private IAccommodationsReposiotry _accommodationsRepo; //myber need another repo???

    public AccommodationsService(IAccommodationsReposiotry accommodationsRepo)
    {
        _accommodationsRepo = accommodationsRepo;
    }


    public async Task<IEnumerable<Accommodation>> GetAllAsync()
    {
        var allAcc = await _accommodationsRepo.GetAllAsync();
        return allAcc;
    }

    public async Task<Accommodation?> GetByIdAsync(int id)
    {
        var theAcc = await _accommodationsRepo.GetByIdAsync(id);
        if (theAcc == null)
        {
            return null;
        }
        return theAcc;
    }

    public async Task<Accommodation?> CreateAsync(Accommodation acc)
    {
        //Dont see right now what to validate just transfer him
        var createdAcc = await _accommodationsRepo.AddAsync(acc);
        if (createdAcc == null)
        {
            return null;
        }

        return createdAcc;
    }

    public async Task<bool> UpdateAsync(int id ,Accommodation updatedAcc)
    {
        //Something to validate????
        var isUpdated = await _accommodationsRepo.UpdateAsync(id, updatedAcc);

        return isUpdated;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        //
        var isDeleted = await _accommodationsRepo.DeleteAsync(id);
        return isDeleted;
    }
}