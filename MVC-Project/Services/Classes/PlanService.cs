using MVC_Project.Repositories.Interfaces;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels;
using MVC_Project.ViewModels.Plans;

using AutoMapper;
using MVC_Project.Entities.DetailsEntities;

namespace MVC_Project.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository, IMapper mapper)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            //var planViewModels = plans.Select(plan => new PlanViewModel
            //{
            //    Id = plan.Id,
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price,
            //    IsActive = plan.IsActive
            //});
            var planViewModels = _mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans);
            return planViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanByIdToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive)
            {
                return null;
            }
            if (await HasCurrentMembershipsAsync(planId, ct))
            {
                return null;
            }
            //var planViewModel = new UpdatePlanViewModel()
            //{
            //    PlanName = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price
            //};
            var planViewModel = _mapper.Map<UpdatePlanViewModel>(plan);
            return planViewModel;
        }

        private async Task<bool> HasCurrentMembershipsAsync(int planId, CancellationToken ct)
        {
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);
            return hasCurrentMembershipAsync;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
            if (await HasCurrentMembershipsAsync(id, ct))
            {
                return false;
            }
            //plan.Description = model.Description;
            //plan.Price = model.Price;
            //plan.DurationDays = model.DurationDays;
            _mapper.Map(model, plan);
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembershipsAsync(planId, ct)))
            {
                return false;
            }

            //Active ==> Inactive , Inactive ==> Active
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    }
}
