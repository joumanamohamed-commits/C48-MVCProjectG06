using AutoMapper;
using C48_MVCProjectG02.Entities;
using C48_MVCProjectG02.Repositories.Interfaces;
using C48_MVCProjectG02.Services.Interfaces;
using C48_MVCProjectG02.ViewModels.MemberShips;

namespace C48_MVCProjectG02.Services.Classess
{
    public class MembershipService:IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(IMembershipRepository membershipRepository,IMapper mapper,IPlanRepository planRepository,IMemberRepository memberRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct)
        {
            var now = DateTime.Now;

            var membership = await _membershipRepository.FirstOrDefaultAsync(
                m => m.Id == membershipId && m.EndDate > now,
                tracking: true,
                ct: ct);

            if (membership is null)
                return false;

            int affected;

            if (membership.StartDate > now) // UpComing
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);
            }
            else // Active
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync(ct);
            }

            return affected > 0;
        }

        async Task<bool> IMembershipService.CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
            if(plan is null || !plan.IsActive) return false;
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if (startDate.Date < now.Date)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value)
                startDate = latestEndDate.Value;

            var entity = new Membership
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = now,
                StartDate = startDate,
                EndDate=startDate.AddDays(plan.DurationDays),
            };
            return await _membershipRepository.AddAsync(entity, ct) > 0;

        }

        async Task<IEnumerable<MemberSelectListViewModel>> IMembershipService.GetMembersForDropDownAsync(CancellationToken ct)
        {
            var now = DateTime.Now;
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        async Task<IEnumerable<PlanSelectListViewModel>> IMembershipService.GetPlansForDropDownAsync(CancellationToken ct)
        {
            var plans= await _planRepository.GetAllAsync(plans=>plans.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
