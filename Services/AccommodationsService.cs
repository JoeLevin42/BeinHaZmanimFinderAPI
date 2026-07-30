using BeinHaZmanimFinderAPI.Repositories;
using BeinHaZmanimFinderAPI.Models;


namespace BeinHaZmanimFinderAPI.Services;

public class AccommodationsService : IAccommodationsService
{
    private IAccommodationsReposiotry _accommodationsRepo; //myber need another repo???
    private IActivitiesRepository _activitiesRepo;

    public AccommodationsService(IAccommodationsReposiotry accommodationsRepo , IActivitiesRepository activitiesRepository)
    {
        _accommodationsRepo = accommodationsRepo;
        _activitiesRepo = activitiesRepository;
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

    //LINQ

    public async Task<IEnumerable<Accommodation>> SearchOptionalAsync (string? city, decimal? maxPrice , bool? accessible)
    {
        var allAcc = await _accommodationsRepo.GetAllAsync();
        var query = allAcc;

        if (city != null)
        {
            query = query.Where(a => a.City == city);
        }
        if (maxPrice != null)
        {
            query = query.Where(a => a.PricePerNight <= maxPrice);
        }

        if (accessible != null)
        {
            query = query.Where(a => a.IsAccessible == accessible);
        }
        var result = query.OrderBy(a => a.PricePerNight)
            .ThenBy(a => a.Name);

        return result;
    }

    public async Task<IEnumerable<string>> GetAllAccTypesAsync()
    {
        var allAcc = await _accommodationsRepo.GetAllAsync();
        List<string> result = new();
        List<string> query = allAcc.Select(a => a.AccommodationType).
                    Distinct()
                    .OrderBy(a => a)
                    .ToList();



        return query;
    }


}