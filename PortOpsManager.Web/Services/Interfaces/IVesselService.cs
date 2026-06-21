using PortOpsManager.Web.Models;

namespace PortOpsManager.Web.Services.Interfaces;

public interface IVesselService
{
    Task<List<Vessel>> GetAllAsync();

    Task<Vessel?> GetByIdAsync(int id);

    Task CreateAsync(Vessel vessel);

    Task UpdateAsync(Vessel vessel);

    Task DeleteAsync(int id);
}