using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class CommandMenuButton : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    Button button;
    Image fill, stripe;
    Image top, bottom, right;
    Image upper, lower;
    TextMeshProUGUI label;
    MenuPalette theme;
    Color accent;

    public void Bind(Button target, MenuPalette palette, bool war)
    {
        button = target;
        theme = palette;
        accent = war ? theme.unknown : theme.cyan;
        button.transition = Selectable.Transition.None;
        // Keep the scene's original click target separate from its legacy tint.
        button.image.color = Color.clear;
        fill = MenuConsole.Box(transform,"Fill",0,0,440,62,theme.panel);
        fill.transform.SetAsFirstSibling();
        label = button.GetComponentInChildren<TextMeshProUGUI>();
        top = MenuConsole.Box(transform,"Top",0,0,440,1,theme.line);
        bottom = MenuConsole.Box(transform,"Bottom",0,61,440,1,theme.line);
        right = MenuConsole.Box(transform,"Right",439,0,1,62,theme.line);
        upper = MenuConsole.Box(transform,"Chevron upper",400,24,11,2,accent);
        lower = MenuConsole.Box(transform,"Chevron lower",399,39,11,2,accent);
        upper.rectTransform.localRotation = Quaternion.Euler(0,0,-42);
        lower.rectTransform.localRotation = Quaternion.Euler(0,0,42);
        stripe = transform.Find("Divider").GetComponent<Image>();
        stripe.rectTransform.anchoredPosition = Vector2.zero;
        stripe.rectTransform.sizeDelta = new Vector2(3, 62);
        Paint(false);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (button.IsInteractable()) button.Select();
    }

    public void OnSelect(BaseEventData e) => Paint(true);
    public void OnDeselect(BaseEventData e) => Paint(false);

    void Paint(bool active)
    {
        top.color = bottom.color = right.color = active ? accent : theme.line;
        upper.enabled = lower.enabled = active;
        stripe.color = active ? accent : theme.human;
        label.color = active ? theme.neutral : theme.text;
        fill.color = active ? Color.Lerp(theme.panel, accent, theme.selectionTint) : theme.panel;
        fill.color = new Color(fill.color.r, fill.color.g, fill.color.b, theme.buttonOpacity);
    }
}
