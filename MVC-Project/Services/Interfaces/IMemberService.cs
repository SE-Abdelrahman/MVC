using MVC_Project.ViewModels.Members;

namespace MVC_Project.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel?> GetMemberByIdToUpdateAsync(int memberId, CancellationToken ct = default);

        Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);

        Task<string?> GetMemberPhotoFileNameAsync(int memberId, CancellationToken ct = default);
    }
}
