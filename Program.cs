using BeinHaZmanimFinderAPI.Repositories;
using BeinHaZmanimFinderAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton<IAccommodationsReposiotry, AccommodationsReposiotry>();
builder.Services.AddSingleton<IActivitiesRepository, ActivitiesRepository>();

builder.Services.AddScoped<IAccommodationsService, AccommodationsService>();
builder.Services.AddScoped<IActivitiesService, ActivitiesService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
