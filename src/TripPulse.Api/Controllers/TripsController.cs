using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPulse.Domain;
using TripPulse.Infrastructure;

namespace TripPulse.Api.Controllers;

[ApiController]
[Route("api/trips")]
public class TripsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<Trip>> Get() => db.Trips.ToListAsync();

    [HttpPost]
    public async Task<Trip> Create(Trip trip)
    {
        db.Trips.Add(trip);
        await db.SaveChangesAsync();
        return trip;
    }

    [HttpGet("check-db")]
    public Task<bool> CheckDb() => db.Database.CanConnectAsync();
}