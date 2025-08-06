using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public partial class TournamentStateService
{
    public event EventHandler<DataChangedEventArgs>? OnDataChanged;
    public event EventHandler<SlotChangedEventArgs>? OnSlotChanged;
    public event EventHandler<GameChangedEventArgs>? OnGameChanged;
    public event Action? OnAllDataChanged;
    public event Action? OnAllDataReset;
    public event Action? OnExternalDataChanged;

    /// <summary>
    /// Notifies subscribers about a change in the data state.
    /// </summary>
    /// <param name="e"></param>
    private void NotifyOnDataChanged(DataChangedEventArgs e)
    {
        OnDataChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Notifies subscribers that a slot has changed.
    /// </summary>
    /// <remarks>This method raises the <see cref="OnSlotChanged"/> event, if there are any
    /// subscribers.</remarks>
    /// <param name="e">The event data containing information about the slot change.</param>
    public void NotifyOnSlotChanged(SlotChangedEventArgs e)
    {
        OnSlotChanged?.Invoke(this, e);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="e"></param>
    public void NotifyOnGameChanged(GameChangedEventArgs e)
    {
        OnGameChanged?.Invoke(this, e);
    }

    public void NotifyOnAllDataStateChanged()
    {
        OnAllDataChanged?.Invoke();
    }

    public void NotifyOnAllDataStateReset()
    {
        OnAllDataReset?.Invoke();
    }


    public void NotifyOnExternalDataChanged()
    {
        OnExternalDataChanged?.Invoke();
    }
}