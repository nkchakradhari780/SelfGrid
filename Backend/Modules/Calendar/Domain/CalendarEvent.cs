using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Calendar.Domain;

public sealed class CalendarEvent : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "productivity";
    public DateTimeOffset StartsAtUtc { get; set; }
    public DateTimeOffset EndsAtUtc { get; set; }
    public bool IsAllDay { get; set; }
    public string? LinkedModule { get; set; }
    public Guid? LinkedEntityId { get; set; }
}
