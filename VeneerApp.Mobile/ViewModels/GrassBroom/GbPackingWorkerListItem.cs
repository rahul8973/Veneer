using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// List-row wrapper for a packing worker that carries the computed summary fields shown on the
/// packing worker list: this week's wage, bundles packed this week, and the outstanding advance.
/// The advance is deliberately kept separate — it is never netted against the weekly wage.
/// </summary>
public class GbPackingWorkerListItem
{
    public GbPackingWorkerListItem(GbPackingWorker worker, decimal thisWeekWage, int thisWeekBundles, decimal outstandingAdvance)
    {
        Worker = worker;
        ThisWeekWage = thisWeekWage;
        ThisWeekBundles = thisWeekBundles;
        OutstandingAdvance = outstandingAdvance;
    }

    public GbPackingWorker Worker { get; }

    public Guid Id => Worker.Id;

    public string Name => Worker.Name;

    public string? Mobile => Worker.Mobile;

    public decimal BundleRate => Worker.BundleRate;

    public bool IsActive => Worker.IsActive;

    public string StatusText => Worker.IsActive ? "Active" : "Inactive";

    /// <summary>Total wage earned this week (bundles packed × per-bundle rate).</summary>
    public decimal ThisWeekWage { get; }

    /// <summary>Bundles packed this week.</summary>
    public int ThisWeekBundles { get; }

    /// <summary>Advance still owed by the worker, tracked entirely separately from wages.</summary>
    public decimal OutstandingAdvance { get; }
}
