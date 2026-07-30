using BeinHaZmanimFinderAPI.Models;

namespace BeinHaZmanimFinderAPI.Repositories;

public class ActivitiesRepository : IActivitiesRepository
{
    private readonly List<ActivityPlace> _activities;
    private int _nextId;

    public ActivitiesRepository()
    {
        _activities = new List<ActivityPlace>
        {
               new ActivityPlace {
                Id = 1,
                Name = "Cafe Rimon",
                Category =  "Restaurant",
                City =  "Jerusalem",
                Area = "City Center",
                TargetAudience = "Families",
                PricePerPerson = 90,
                MinimumAge = 0,
                AvailableDate = new DateTime(2026,8,1),
                IsAccessible = true,
                RequiresKashrut = true,
                KashrutAuthority =  "Eida Charedit"
                },
                new ActivityPlace {
                Id = 2,
                Name = "Meat Grill House",
                Category = "Restaurant",
                City = "Bnei Brak",
                Area = "Rabbi Akiva",
                TargetAudience = "Adults",
                PricePerPerson = 140,
                MinimumAge = 0,
                AvailableDate = new DateTime(2026,8,2),
                IsAccessible = false,
                RequiresKashrut = true,
                KashrutAuthority =  "Rav Landau"
                },
                 new ActivityPlace {
                 Id = 3,
                Name = "Ein Gedi Nature Trail",
                Category = "Nature Trail",
                City = "Ein Gedi",
                Area = "Dead Sea Basin",
               TargetAudience = "Families",
                PricePerPerson = 45,
                MinimumAge = 0,
                AvailableDate = new DateTime(2026,8,3),
                IsAccessible = false,
                RequiresKashrut = false
                },
        };
        _nextId = 4; // To be the the max wiht linw
    }

    public async Task<IEnumerable<ActivityPlace>> GetAllAsync()
    {
        await Task.Delay(10);

        return _activities;
    }

    public async Task<ActivityPlace?> GetByIdAsync(int id)
    {
        await Task.Delay(10);
        var acc = _activities.FirstOrDefault(a => a.Id == id);

        return acc;
    }
    public async Task<ActivityPlace?> AddAsync(ActivityPlace act)
    {
        await Task.Delay(10);
        act.Id = _nextId++;
        _activities.Add(act);
        return act;
    }

    public async Task<bool> UpdateAsync(int id, ActivityPlace updatedAct)
    {
        await Task.Delay(10);

        if (updatedAct == null) //Not shure this is needed
        {
            return false;
        }
        var existsAcc = _activities.FirstOrDefault(a => a.Id == id);
        if (existsAcc == null)
        {
            return false;
        }

        existsAcc.Name = updatedAct.Name;
        existsAcc.Category = updatedAct.Category;
        existsAcc.City = updatedAct.City;
        existsAcc.Area = updatedAct.Area;
        existsAcc.TargetAudience = updatedAct.TargetAudience;
        existsAcc.PricePerPerson = updatedAct.PricePerPerson;
        existsAcc.MinimumAge = updatedAct.MinimumAge;
        existsAcc.AvailableDate = updatedAct.AvailableDate;
        existsAcc.IsAccessible = updatedAct.IsAccessible;
        existsAcc.RequiresKashrut = updatedAct.RequiresKashrut;

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var theAct = _activities.FirstOrDefault(a => a.Id == id);
        if (theAct == null)
        {
            return false;
        }

        _activities.Remove(theAct);
        return true;


    }
}