using EventEase.Models;

namespace EventEase.Services;

/// <summary>
/// Service for managing event data
/// </summary>
public class EventService
{
    private static List<Event> _events = new();

    public EventService()
    {
        InitializeMockData();
    }

    /// <summary>
    /// Initialize with mock event data
    /// </summary>
    private void InitializeMockData()
    {
        if (_events.Count == 0)
        {
            _events = new List<Event>
            {
                new Event
                {
                    Id = 1,
                    Name = "Annual Tech Conference 2024",
                    Description = "Join us for an inspiring day of technology talks, networking, and demos from industry leaders.",
                    EventDate = new DateTime(2024, 6, 15, 9, 0, 0),
                    Location = "San Francisco Convention Center, CA",
                    Category = "Technology",
                    Capacity = 500,
                    RegisteredAttendees = 450,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Tech+Conference"
                },
                new Event
                {
                    Id = 2,
                    Name = "Web Development Workshop",
                    Description = "Hands-on workshop covering modern web development practices and frameworks.",
                    EventDate = new DateTime(2024, 6, 22, 10, 0, 0),
                    Location = "New York Tech Hub, NY",
                    Category = "Workshop",
                    Capacity = 100,
                    RegisteredAttendees = 65,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Web+Dev"
                },
                new Event
                {
                    Id = 3,
                    Name = "Startup Networking Mixer",
                    Description = "Connect with fellow entrepreneurs and investors in a casual setting.",
                    EventDate = new DateTime(2024, 6, 20, 18, 0, 0),
                    Location = "Downtown Coffee Roasters, Boston, MA",
                    Category = "Networking",
                    Capacity = 200,
                    RegisteredAttendees = 180,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Networking"
                },
                new Event
                {
                    Id = 4,
                    Name = "Cloud Architecture Masterclass",
                    Description = "Learn best practices for designing scalable cloud solutions.",
                    EventDate = new DateTime(2024, 7, 10, 14, 0, 0),
                    Location = "Virtual Event",
                    Category = "Training",
                    Capacity = 300,
                    RegisteredAttendees = 120,
                    ImageUrl = "https://via.placeholder.com/300x200?text=Cloud"
                },
                new Event
                {
                    Id = 5,
                    Name = "AI and Machine Learning Summit",
                    Description = "Explore the latest advancements in artificial intelligence and machine learning technologies.",
                    EventDate = new DateTime(2024, 7, 25, 9, 0, 0),
                    Location = "Seattle Convention Center, WA",
                    Category = "Technology",
                    Capacity = 400,
                    RegisteredAttendees = 380,
                    ImageUrl = "https://via.placeholder.com/300x200?text=AI+Summit"
                }
            };
        }
    }

    /// <summary>
    /// Get all events
    /// </summary>
    public List<Event> GetAllEvents() => _events.OrderBy(e => e.EventDate).ToList();

    /// <summary>
    /// Get a specific event by ID
    /// </summary>
    public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

    /// <summary>
    /// Register an attendee for an event
    /// </summary>
    public bool RegisterAttendee(int eventId)
    {
        var evt = GetEventById(eventId);
        if (evt != null && evt.IsAvailable)
        {
            evt.RegisteredAttendees++;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Unregister an attendee from an event
    /// </summary>
    public bool UnregisterAttendee(int eventId)
    {
        var evt = GetEventById(eventId);
        if (evt != null && evt.RegisteredAttendees > 0)
        {
            evt.RegisteredAttendees--;
            return true;
        }
        return false;
    }
}
