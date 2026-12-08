using NextUp.Areas.Admin.ViewModels;

namespace NextUp.Areas.Admin.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminStatsViewModel> GetStatsAsync();
    }
}
