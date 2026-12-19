using Gym.Entities;
using Gym.Repository.Classes;
using Gym.Repository.Interfaces;
using Gym.Servies.interfaces;
using Gym.ViewModel.Member;
using Gym.ViewModel.Members;

namespace Gym.Servies.Classes
{
    public class MemberServies : IMemberServies
    {
        private readonly IMemberRepository _MemberRepository;

        public MemberServies(IMemberRepository memberRepository)
        {
            _MemberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMembersViewModel createMembers, CancellationToken ct = default)
        {
            if (await _MemberRepository.AnyAsync(m => m.Email == createMembers.Email)) return false;
            if (await _MemberRepository.AnyAsync(m => m.Phone == createMembers.Phone)) return false;
            var member = new Member()
            {
                Name = createMembers.Name,
                Phone = createMembers.Phone,
                Email = createMembers.Email,
                DateOfBirth = createMembers.DateOfBirth,
                Gender = createMembers.Gender,
                adress = new Address() { BuilderNumber = createMembers.BuildingNumber, city = createMembers.City, street = createMembers.Street }

            };

            return await _MemberRepository.AddAsync(member) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
         var member = await _MemberRepository.GetAllAsync(ct);

            var membersViewModel = member.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Gender = M.Gender.ToString(),
                Email = M.Email,
                Phone = M.Phone,
            });

            return membersViewModel;
        }

        public async Task<MembersDetailsViewModel> GetMembersDetailsAsync(int id, CancellationToken ct = default)
        {
           var Members = await _MemberRepository.GetByIdAsync(id,ct);

            if (Members is null) return null;

            var MemberviewModel = new MembersDetailsViewModel()
            {
                Id = Members.Id,
                Phone = Members.Phone,
                Name = Members.Name,
                Email = Members.Email,
                Gender = Members.Gender.ToString(),
                DateOfBirth = Members.DateOfBirth.ToString(),
                Address = $"{Members.adress.BuilderNumber} - {Members.adress.street} - {Members.adress.city}"
            };

            return MemberviewModel;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _MemberRepository.FirstOrDefaultAsync(m => m.Id == id, ct : ct);

            if (member is null) return null;

            var UpdateMember = new UpdateMemberViewModel()
            {
                Email = member.Email,
                Phone = member.Phone,
                Name = member.Name,
                City = member.adress.city,
                BuildingNumber = member.adress.BuilderNumber,
                Street = member.adress.street,
            };

            return UpdateMember;
        }
    }
}
