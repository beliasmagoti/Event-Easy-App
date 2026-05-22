namespace EventEase.Models;

/// <summary>
/// Represents an event in the EventEase application
/// </summary>
public class Event
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public int Capacity { get; set; }
    public int RegisteredAttendees { get; set; }
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Returns true if event has available slots
    /// </summary>
    public bool IsAvailable => RegisteredAttendees < Capacity;

    /// <summary>
    /// Returns available seats count
    /// </summary>
    public int AvailableSeats => Capacity - RegisteredAttendees;
}
