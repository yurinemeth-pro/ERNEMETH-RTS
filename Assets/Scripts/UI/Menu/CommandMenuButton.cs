using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommandMenuButton : Button
{
    private TextMeshProUGUI label;
    private bool primary;

    public void SetLabel(TextMeshProUGUI value, bool isPrimary)
    {
        label = value;
        primary = isPrimary;
        UpdateLabel(currentSelectionState);
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);
        UpdateLabel(state);
    }

    void UpdateLabel(SelectionState state)
    {
        if (label == null) return;
        label.color = primary || state == SelectionState.Pressed ? GameUITheme.Ink : GameUITheme.Foreground;
    }
}
