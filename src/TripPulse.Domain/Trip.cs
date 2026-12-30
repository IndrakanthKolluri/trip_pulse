namespace TripPulse.Domain;

public class Trip
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public DateOnly StartDate { get; set; }
}