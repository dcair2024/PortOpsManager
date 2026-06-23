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

public async Task<IActionResult> Edit(int id)
{
    var vessel = await _vesselService.GetByIdAsync(id);

    if (vessel == null)
        return NotFound();

    return View(vessel);
}

public async Task<IActionResult> Details(int id)
{
    var vessel = await _vesselService.GetByIdAsync(id);

    if (vessel == null)
        return NotFound();

    return View(vessel);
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

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(Vessel vessel)
{
    if (!ModelState.IsValid)
        return View(vessel);

    await _vesselService.UpdateAsync(vessel);

    return RedirectToAction(nameof(Index));
}
    
}