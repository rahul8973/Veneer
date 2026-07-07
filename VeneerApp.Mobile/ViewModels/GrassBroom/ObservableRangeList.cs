using System.Collections.ObjectModel;

namespace VeneerApp.Mobile.ViewModels.GrassBroom;

/// <summary>
/// A small <see cref="ObservableCollection{T}"/> extension that adds a bulk
/// <see cref="ReplaceAll"/> helper, used to populate picker sources (suppliers, buyers)
/// on the grass-broom edit forms without raising a change notification per item.
/// </summary>
public class ObservableRangeList<T> : ObservableCollection<T>
{
    public void ReplaceAll(IEnumerable<T> items)
    {
        Items.Clear();
        foreach (var item in items)
        {
            Items.Add(item);
        }

        OnCollectionChanged(new System.Collections.Specialized.NotifyCollectionChangedEventArgs(
            System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
    }
}
