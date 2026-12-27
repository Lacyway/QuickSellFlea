using Comfort.Common;
using EFT.UI;
using EFT.Utilities;
using UnityEngine;

namespace QuickSellFlea;

internal static class InteractionButtonsContainerHelper
{
    public static SimpleContextMenuButton CreateQuickOfferButton(this SimpleContextMenu contextMenu, Action onClick)
    {
        var container = contextMenu._interactionButtonsContainer;
        var simpleContextMenuButton = container.CreateContextButton("Fetching...", "Fetching...",
            container._buttonTemplate, container._buttonsContainer,
            ResourcesCache.Pop<Sprite>("Characteristics/Icons/AddOffer"), onClick, (Action)container.CloseSubMenu, false, true);
        simpleContextMenuButton.SetButtonInteraction(SuccessfulResult.New);
        container.BindButton(simpleContextMenuButton);

        return simpleContextMenuButton;
    }

    public static void SetText(this SimpleContextMenuButton button, string text)
    {
        button.Cast<ContextMenuButton>()._text.text = text;
    }
}
