using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// List-row wrapper for a worker that carries the computed summary fields shown on the worker
/// list: this week's wage (day work + bundle work) and the outstanding advance. The two are
/// deliberately kept separate — the advance is never netted against the weekly wage.
/// </summary>
public class GbWorkerListItem
{
    public GbWorkerListItem(GbWorker worker, decimal thisWeekWage, int thisWeekBundles, decimal outstandingAdvance)
    {
        Worker = worker;
        ThisWeekWage = thisWeekWage;
        ThisWeekBundles = thisWeekBundles;
        OutstandingAdvance = outstandingAdvance;
    }

    public GbWorker Worker { get; }

    public Guid Id => Worker.Id;

    public string Name => Worker.Name;

    public string? Mobile => Worker.Mobile;

    public decimal DailyWage => Worker.DailyWage;

    public decimal BundleRate => Worker.BundleRate;

    public bool IsActive => Worker.IsActive;

    public string StatusText => Worker.IsActive ? "Active" : "Inactive";

    /// <summary>Total wage earned this week (attendance day wages + contract bundle work).</summary>
    public decimal ThisWeekWage { get; }

    /// <summary>Bundles bound this week (contract work summary).</summary>
    public int ThisWeekBundles { get; }

    /// <summary>Advance still owed by the worker, tracked entirely separately from wages.</summary>
    public decimal OutstandingAdvance { get; }
}
