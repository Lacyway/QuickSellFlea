using EFT.InventoryLogic;
using EFT.UI.Ragfair;

namespace QuickSellFlea.Utils;

internal static class ItemUtils
{
    public static bool CanSell(this Item item)
    {
        if (!item.CanSellOnRagfair)
        {
            return false;
        }

        if (item.PinLockState != EItemPinLockState.Free)
        {
            return false;
        }

        if (item.IsNotEmpty())
        {
            return false;
        }

        if (RagFair.Settings.isOnlyFoundInRaidAllowed && !item.CanSellOnRagfairRaidRelated)
        {
#if DEBUG
            CSF_Plugin.CSF_Logger.LogWarning("Flea only allows FiR, but item is not FiR, skipping");
#endif
            return false;
        }

        var parentItems = item.GetAllParentItems();
        return !parentItems.AsManaged().Any(i => i.TryCast<InventoryEquipment>() != null);
    }
}
