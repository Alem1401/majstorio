namespace Majstorio.Model.Responses.Dashboard;

public class DashboardResponse
{
    public int ActiveUserCount { get; set; }
    public int TradespersonCount { get; set; }
    public int PendingTradespersonCount { get; set; }
    public int ActiveRequestCount { get; set; }
    public int CompletedServiceCount { get; set; }
    public List<NameCountResponse> RequestsByCategory { get; set; } = [];
    public List<NameCountResponse> RequestsByCity { get; set; } = [];
}

public class NameCountResponse
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}
