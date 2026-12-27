using AutoMapper;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Classes;
using MVC_Project.Repositories.Interfaces;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Members;

namespace MVC_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IMembershipRepository membershipRepository,
            IAttachmentService attachmentService,
            IMapper mapper)
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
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

            var (isPhotoValid, photoFileName) = await _attachmentService.UploadAsync(model.Photo, ct);
            if (!isPhotoValid)
                return false;

            var member = _mapper.Map<Member>(model);
            member.Photo = photoFileName;

            var result = await _memberRepository.AddAsync(member, ct);
            if (result <= 0 && photoFileName is not null)
                await _attachmentService.DeleteAsync(photoFileName, ct);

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

        public async Task<UpdateMemberViewModel?> GetMemberByIdToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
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

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
            if (member is null) return false;

            var now = DateTime.Now;
            if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;
            if (result && member.Photo is not null)
                await _attachmentService.DeleteAsync(member.Photo, ct);

            return result;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if (member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            string? newPhotoFileName = null;
            if (model.Photo is not null)
            {
                var (isPhotoValid, uploadedFileName) = await _attachmentService.UploadAsync(model.Photo, ct);
                if (!isPhotoValid)
                    return false;

                newPhotoFileName = uploadedFileName;
            }

            var oldPhotoFileName = member.Photo;

            // Map the new values from the vm into the existing member entity [Tracked entity]
            _mapper.Map<UpdateMemberViewModel, Member>(model, member);
            if (newPhotoFileName is not null)
                member.Photo = newPhotoFileName;

            var result = await _memberRepository.UpdateAsync(ct) > 0;
            if (!result && newPhotoFileName is not null)
                await _attachmentService.DeleteAsync(newPhotoFileName, ct);
            else if (result && newPhotoFileName is not null && oldPhotoFileName is not null)
                await _attachmentService.DeleteAsync(oldPhotoFileName, ct);

            return result;
        }

        public async Task<string?> GetMemberPhotoFileNameAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member?.Photo;
        }
    }
}
