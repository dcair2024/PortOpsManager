using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortOpsManager.Web.Services.Interfaces;
using PortOpsManager.Web.Models;

namespace PortOpsManager.Web.Controllers;

[Authorize]
public class VesselsController : Controller
{
    private readonly IVesselService _vesselService;

    public VesselsController(IVesselService vesselService)
    {
        _vesselService = vesselService;
    }

    public async Task<IActionResult> Index()
    {
        var vessels = await _vesselService.GetAllAsync();
        return View(vessels);
    }
          

    public IActionResult Create()
{
    return View();
}


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Vessel vessel)
{
    if (!ModelState.IsValid)
        return View(vessel);

    await _vesselService.CreateAsync(vessel);

    return RedirectToAction(nameof(Index));
}
    
}