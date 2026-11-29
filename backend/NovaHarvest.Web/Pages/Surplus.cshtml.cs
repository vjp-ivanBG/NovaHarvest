
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class SurplusModel : PageModel
{
    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;
    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;

    public Surplus Surplus { get; set; } = new Surplus
    {
        Product = "Cereza Picota",
        Producer = "Huerta Los Castaños",
        Village = "Cabezuela del Valle",
        HarvestDate = DateTime.Today.AddDays(-2),
        AvailableKg = 343,
        ReservedKg = 120,
        PricePerKg = 3.20m,
        Note = "<b>Recoger antes de las 14:00</b>"
    };

    public int RemainingKg { get; private set; }
    public int FullBoxes { get; private set; }
    public int LooseKg { get; private set; }
    public decimal SurplusPrice { get; private set; }
    public decimal SurplusValue { get; private set; }
    public int DaysToConsume { get; private set; }
    public string StockStatus { get; private set; } = "";
    public string ProducerNote { get; private set; } = "";
    public bool IsUrgent { get; private set; }
    public bool IsSoldOut { get; private set; }

    public void OnGet()
    {
        RemainingKg = Math.Max(0, Surplus.AvailableKg - Surplus.ReservedKg);

        FullBoxes = RemainingKg / BoxKg;
        LooseKg = RemainingKg % BoxKg;

        SurplusPrice = Surplus.PricePerKg * (1 - SurplusDiscount);
        SurplusValue = RemainingKg * SurplusPrice;

        DaysToConsume = Math.Max(
            0,
            (Surplus.HarvestDate.AddDays(ShelfLifeDays) - DateTime.Today).Days
        );

        IsSoldOut = RemainingKg == 0;
        IsUrgent = DaysToConsume <= 2 && RemainingKg > 0;

        StockStatus = IsSoldOut
            ? "Agotado"
            : RemainingKg < LowStockKg
                ? "¡Últimos kilos!"
                : "Disponible";

        ProducerNote = Surplus.Note ?? "Sin observaciones";
    }
}
