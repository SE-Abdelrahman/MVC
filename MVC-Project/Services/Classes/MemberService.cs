using AutoMapper;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Members;

namespace MVC_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            var member = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(member, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

            //var membersViewModels = members.Select(member => new MemberViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString()
            //});
            var membersViewModels = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return membersViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var member = await _memberRepository.GetMemberByIdAsync(memberId, now, ct);
            if (member is null)
                return null;

            var memberDetailsViewModel = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
                memberDetailsViewModel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";
            //var MemberViewModel = new MemberDetailsViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
            //    PlanName = membership?.Plan.Name,
            //    MembershipStartDate = membership?.StartDate.ToShortDateString(),
            //    MembershipEndDate = membership?.EndDate.ToShortDateString(),
            //    MembershipStatus = membership is null ? null : membership?.StartDate <= now ? "Active" : "Upcoming"
            //};
            return memberDetailsViewModel;
        }
    }
}
