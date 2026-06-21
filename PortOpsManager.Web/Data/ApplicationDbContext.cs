using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortOpsManager.Web.Models;

namespace PortOpsManager.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    
    public DbSet<Vessel> Vessels => Set<Vessel>();
}
