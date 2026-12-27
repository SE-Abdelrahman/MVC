using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Project.ViewModels.Sessions;

namespace MVC_Project.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        Task<SessionViewModel?> GetSessionDetailsByIdAsync(int id, CancellationToken ct = default);

        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);

        Task<IEnumerable<SelectListItem>> GetTrainerOptionsAsync(int? selectedTrainerId = null, CancellationToken ct = default);

        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);

        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
