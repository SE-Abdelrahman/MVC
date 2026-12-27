using MVC_Project.ViewModels.Memberships;

namespace MVC_Project.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<CreateMembershipViewModel> GetCreateMembershipViewModelAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default);
    }
}
