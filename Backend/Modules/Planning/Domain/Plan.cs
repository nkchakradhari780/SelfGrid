using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Planning.Domain;

public sealed class Mission : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = "active";
}

public sealed class Plan : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? MissionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Horizon { get; set; } = "weekly"; // yearly, quarterly, monthly, weekly, daily
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int ActiveVersionNumber { get; set; } = 1;
}

public sealed class PlanVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid PlanId { get; set; }
    public int VersionNumber { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ScheduleBlock : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid PlanId { get; set; }
    public int PlanVersionNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "productivity";
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}

public sealed class TargetVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string LifeArea { get; set; } = string.Empty;
    public string MetricKey { get; set; } = string.Empty;
    public decimal TargetValue { get; set; }
    public string Unit { get; set; } = "minutes";
    public DateOnly EffectiveFrom { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
