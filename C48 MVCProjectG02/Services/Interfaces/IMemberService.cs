using C48_MVCProjectG02.ViewModels.Members;

namespace C48_MVCProjectG02.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool>RemoveMemberAsync(int memberId, CancellationToken ct = default);
    }
}

