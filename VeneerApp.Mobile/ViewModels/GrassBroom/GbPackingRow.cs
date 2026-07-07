using VeneerApp.Mobile.Data.GrassBroom;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// Observable row on the daily packing register (Module 4). Represents one packing worker on the
/// selected day: the number of bundles packed. Recomputes the earning and packed weight live as
/// the user edits, so the register footer can show running totals. Carries the existing entry id
/// (if any) so saving updates rather than duplicates.
/// </summary>
public class GbPackingRow : ObservableObject
{
    private int _bundlesPacked;

    public GbPackingRow(GbPackingWorker worker, GbPackingEntry? existing)
    {
        Worker = worker;
        EntryId = existing?.Id;
        _bundlesPacked = existing?.BundlesPacked ?? 0;
    }

    public GbPackingWorker Worker { get; }

    /// <summary>Id of the existing packing entry for this worker/day, or null when none exists yet.</summary>
    public Guid? EntryId { get; set; }

    public Guid WorkerId => Worker.Id;

    public string Name => Worker.Name;

    public decimal BundleRate => Worker.BundleRate;

    public int BundlesPacked
    {
        get => _bundlesPacked;
        set
        {
            if (SetProperty(ref _bundlesPacked, value))
            {
                OnPropertyChanged(nameof(TotalEarned));
                OnPropertyChanged(nameof(PackedWeightKg));
            }
        }
    }

    /// <summary>Packing earning: bundles packed × per-bundle rate.</summary>
    public decimal TotalEarned => GbPackingEntry.ComputeTotal(BundlesPacked, BundleRate);

    /// <summary>Packed weight represented by this row's bundles, in kilograms.</summary>
    public decimal PackedWeightKg => GbPackingEntry.ComputePackedWeight(BundlesPacked);
}
