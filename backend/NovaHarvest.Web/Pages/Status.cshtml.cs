using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class StatusModel : PageModel
{
    private readonly SiteStats _siteStats;

    public int VisitCount { get; private set; }

    public DateTime ServerTime { get; private set; }

    public string ContainerId { get; private set; } = "";

    public StatusModel(SiteStats siteStats)
    {
        _siteStats = siteStats;
    }

    public void OnGet()
    {
        VisitCount = _siteStats.RegisterVisit();
        ServerTime = DateTime.Now;
        ContainerId = Environment.MachineName;
    }
}