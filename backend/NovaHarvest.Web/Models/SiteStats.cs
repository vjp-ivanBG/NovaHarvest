namespace NovaHarvest.Web.Models;

public class SiteStats
{
    public int VisitCount { get; private set; }

    public int RegisterVisit()
    {
        VisitCount++;
        return VisitCount;
    }
}
