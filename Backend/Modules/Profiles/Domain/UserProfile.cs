using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Profiles.Domain;

public sealed class UserProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string TimezoneId { get; set; } = "Asia/Kolkata";
    public string CurrencyCode { get; set; } = "INR";
    public TimeOnly WorkStartTime { get; set; } = new(9, 30);
    public TimeOnly WorkEndTime { get; set; } = new(18, 30);
    public int CommuteMinutes { get; set; } = 30;
    public int SleepTargetMinutes { get; set; } = 450;
    public int DailyStudyMinutes { get; set; } = 180;
    public string LifeAreasJson { get; set; } = "[\"technical\",\"communication\",\"habits\",\"finance\",\"productivity\",\"discipline\",\"health\",\"reading\",\"projects\",\"reflection\"]";
    public bool OnboardingCompleted { get; set; }
}
