namespace AspNetApiProject.DTO
{
    public class ActiveUserResponse
    {
        public Guid UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime LoginTime { get; set; }
        public DateTime LastActivity { get; set; }
        public string? DeviceInfo { get; set; }
        public int MinutesActive { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class UserSessionResponse
    {
        public Guid SessionId { get; set; }
        public DateTime LoginTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public DateTime LastActivity { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? DeviceInfo { get; set; }
        public string? IpAddress { get; set; }
        public int DurationMinutes { get; set; }
    }

    public class ActiveUsersListResponse
    {
        public List<ActiveUserResponse> ActiveUsers { get; set; } = new();
        public int TotalActiveUsers { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class HeartbeatRequest
    {
        public string Status { get; set; } = "Active"; // Active, Idle, Busy
    }

    public class UserActivityStats
    {
        public int TotalActiveUsers { get; set; }
        public int AdminsOnline { get; set; }
        public int DispatchersOnline { get; set; }
        public int EmsOperatorsOnline { get; set; }
        public int DriversOnline { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}