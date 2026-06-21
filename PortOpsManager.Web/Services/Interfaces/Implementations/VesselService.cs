using Microsoft.EntityFrameworkCore;
using PortOpsManager.Web.Data;
using PortOpsManager.Web.Models;
using PortOpsManager.Web.Services.Interfaces;

namespace PortOpsManager.Web.Services.Implementations;

public class VesselService : IVesselService
{
    private readonly ApplicationDbContext _context;

    public VesselService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Vessel>> GetAllAsync()
    {
        return await _context.Vessels
            .OrderBy(v => v.Name)
            .ToListAsync();
    }

    public async Task<Vessel?> GetByIdAsync(int id)
    {
        return await _context.Vessels.FindAsync(id);
    }

    public async Task CreateAsync(Vessel vessel)
    {
        _context.Vessels.Add(vessel);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Vessel vessel)
    {
        _context.Vessels.Update(vessel);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var vessel = await _context.Vessels.FindAsync(id);

        if (vessel == null)
            return;

        _context.Vessels.Remove(vessel);

        await _context.SaveChangesAsync();
    }
}