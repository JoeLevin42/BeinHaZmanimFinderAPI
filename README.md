This is project that give inforamation about palce in Bein hazmanim

2 Conrollers:

AccommodationsController:

```

```

ActivityPlacesController:

```
   
```

Services interface:

## IAccommodationsService:

```
    Task<IEnumerable<ActivityPlace>> GetAllAsync();
    Task<ActivityPlace?> GetByIdAsync(int id);
    Task<ActivityPlace?> CreateAsync(ActivityPlace act);
    Task<bool> UpdateAsync(int id, ActivityPlace updatedAct);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<ActivityPlace>> SearchOptionalAsync(string? category, string? city,
                                                                             decimal? maxPrice, string? audience);
```

## IActivitiesService:

```

    Task<IEnumerable<Accommodation>> GetAllAsync();
    Task<Accommodation?> GetByIdAsync(int id);
    Task<Accommodation?> CreateAsync(Accommodation acc);
    Task<bool> UpdateAsync(int id, Accommodation acc);
    Task<bool> DeleteAsync(int d);
    Task<IEnumerable<Accommodation>> SearchOptionalAsync(string? city, decimal? maxPrice, bool? accessible);
    Task<IEnumerable<string>> GetAllAccTypesAsync();

```
