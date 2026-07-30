using BeinHaZmanimFinderAPI.Models;

namespace BeinHaZmanimFinderAPI.Repositories;

public class AccommodationsReposiotry : IAccommodationsReposiotry
{
    private readonly List<Accommodation> _accommodations;
    private int _nextId;

    public AccommodationsReposiotry()
    {
        _accommodations = new List<Accommodation> {
            new Accommodation
        {
            Id = 1,
            Name = "King David Suites",
            AccommodationType = "Hotel",
            City = "Jerusalem",
            Area = "City Center",
            KashrutAuthority = "Eida Charedit",
            PricePerNight = 950,
            MaximumGuests = 4,
            AvailableFrom = new DateTime(2026, 08, 01),
            IsAccessible = true,
            IsAbroad = false
        },
        new Accommodation {
            Id = 2,
            Name = "Ramat Shlomo Apartment",
            AccommodationType = "Vacation Apartment",
            City = "Jerusalem",
            Area = "Ramat Shlomo",
            KashrutAuthority = "Eida Charedit",
            PricePerNight = 520,
            MaximumGuests = 6,
            AvailableFrom = new DateTime(2026, 8, 2),
            IsAccessible = false,
            IsAbroad = false
        },
           new Accommodation {
             Id = 3,
            Name = "Ein Gedi Nature Trail",
            AccommodationType = "Nature Trail",
            City = "Ein Gedi",
            Area = "Dead Sea Basin",
            KashrutAuthority = "Families",
            PricePerNight = 45,
            MaximumGuests =  0,
            AvailableFrom = new DateTime(2026,8,3),
            IsAccessible = false,
            IsAbroad = false
            },

        };
        _nextId = _accommodations.Max(a => a.Id) + 1;
    }

    public async Task<IEnumerable<Accommodation>> GetAllAsync()
    {
        await Task.Delay(10);
        return _accommodations;
    }

    public async Task<Accommodation?> GetByIdAsync(int id)
    {
        await Task.Delay(10);
        var acc = _accommodations.FirstOrDefault(a => a.Id == id);

        return acc;
    }

    public async Task<Accommodation?> AddAsync(Accommodation acc)
    {
        await Task.Delay(10);
        acc.Id = _nextId++;
        _accommodations.Add(acc);
        return acc;
    }
    public async Task<bool> UpdateAsync(int id, Accommodation updatedAcc)
    {
        await Task.Delay(10);

        if (updatedAcc == null) //Not shure this is needed
        {
            return false;
        }
        var existsAcc = _accommodations.FirstOrDefault(a => a.Id == id);
        if (existsAcc == null)
        {
            return false;
        }
        existsAcc.Name = updatedAcc.Name;
        existsAcc.AccommodationType = updatedAcc.AccommodationType;
        existsAcc.City = updatedAcc.City;
        existsAcc.Area = updatedAcc.Area;
        existsAcc.KashrutAuthority = updatedAcc.KashrutAuthority;
        existsAcc.PricePerNight = updatedAcc.PricePerNight;
        existsAcc.MaximumGuests = updatedAcc.MaximumGuests;
        existsAcc.AvailableFrom = updatedAcc.AvailableFrom;
        existsAcc.IsAccessible = updatedAcc.IsAccessible;
        existsAcc.IsAbroad = updatedAcc.IsAbroad;


        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var theAcc = _accommodations.FirstOrDefault(a => a.Id == id);
        if (theAcc == null)
        {
            return false;
        }

        _accommodations.Remove(theAcc);
        return true;

    }



       
       
}









