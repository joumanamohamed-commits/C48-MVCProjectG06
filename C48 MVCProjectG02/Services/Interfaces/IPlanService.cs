using C48_MVCProjectG02.ViewModels;
using C48_MVCProjectG02.ViewModels.Plans;

namespace C48_MVCProjectG02.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdateViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planid, CancellationToken ct = default);
    }
}

