using Gym.ViewModel.Member;
using Gym.ViewModel.Members;

namespace Gym.Servies.interfaces
{
    public interface IMemberServies
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MembersDetailsViewModel?> GetMembersDetailsAsync(int id ,CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMembersViewModel createMembers, CancellationToken ct = default);

        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
    }
}
