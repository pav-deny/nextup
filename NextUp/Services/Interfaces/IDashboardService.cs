using NextUp.ViewModels.Dashboard;

namespace NextUp.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetAsync(string userId, string displayName, DateTime? date);
    }
}
