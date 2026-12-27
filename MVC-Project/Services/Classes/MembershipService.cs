using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Memberships;

namespace MVC_Project.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMapper _mapper;

        public MembershipService(
            IMembershipRepository membershipRepository,
            IMemberRepository memberRepository,
            IPlanRepository planRepository,
            IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepository = planRepository;
            _mapper = mapper;
        }

        public async Task<CreateMembershipViewModel> GetCreateMembershipViewModelAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var plans = await _planRepository.GetAllAsync(ct);

            return new CreateMembershipViewModel
            {
                Members = members
                    .OrderBy(member => member.Name)
                    .Select(member => new SelectListItem(member.Name, member.Id.ToString())),
                Plans = plans
                    .Where(plan => plan.IsActive)
                    .OrderBy(plan => plan.Name)
                    .Select(plan => new SelectListItem(plan.Name, plan.Id.ToString()))
            };
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetByIdAsync(model.MemberId, ct);
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);

            if (member is null || plan is null || !plan.IsActive || plan.DurationDays <= 0)
                return false;

            var startDate = model.StartDate ?? now;
            if (startDate.Date < now.Date)
                return false;

            var latestCurrentMembership = await _membershipRepository.GetLatestCurrentMembershipAsync(model.MemberId, now, ct);
            if (latestCurrentMembership is not null && startDate < latestCurrentMembership.EndDate)
                startDate = latestCurrentMembership.EndDate;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<bool> CancelMembershipAsync(int id, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.GetByIdAsync(id, ct);

            if (membership is null || membership.EndDate <= now)
                return false;

            // Upcoming
            if (membership.StartDate > now)
            {
                return await _membershipRepository.DeleteAsync(membership, ct) > 0;
            }
            // Active
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                return await _membershipRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            //Get active and upcoming memberships only
            //var memberships = await _membershipRepository.GetAllMemberShipsWithMemberAndPlanAsync(m => m.EndDate >= now, ct);

            // Get all memberships [Expired - Active - Upcoming].
            var memberships = await _membershipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct: ct);
            var membershipViewModels = _mapper.Map<IEnumerable<MembershipViewModel>>(memberships).ToList();

            foreach (var membership in membershipViewModels)
            {
                membership.Status = membership.StartDate > now
                    ? "Upcoming"
                    : membership.EndDate > now
                        ? "Active"
                        : "Expired";
            }

            return membershipViewModels;
        }
    }
}
