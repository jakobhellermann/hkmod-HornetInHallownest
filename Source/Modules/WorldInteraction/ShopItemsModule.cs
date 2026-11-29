extern alias Silksong;
using System;
using HornetInHallownest.Core;
using Modding;
using UnityEngine;
using SCollectableItem = Silksong::CollectableItem;
using SCollectableItemManager = Silksong::CollectableItemManager;
using SToolItem = Silksong::ToolItem;

namespace HornetInHallownest.Modules;

public sealed class ShopItemsModule : ModuleBase {
    private const string CharmBoolPrefix = "gotCharm_";
    private const int NotchSpecialType = 8;
    private const string ItemSprite = "Item Sprite";
    private const string TextKeyPrefix = "HornetInHallownest.Text:";

    public override string Id => "shop-items";

    public override void Initialize() {
        ModHooks.LanguageGetHook += OnLanguageGet;
        Detour(typeof(ShopMenuStock), nameof(ShopMenuStock.BuildItemList), OnBuildItemList);
        Detour(typeof(ShopMenuStock), nameof(ShopMenuStock.GetNameConvo), OnGetNameConvo);
        Detour(typeof(ShopMenuStock), nameof(ShopMenuStock.GetNotchCost), OnGetNotchCost);
    }

    protected override void OnDeinitialize() => ModHooks.LanguageGetHook -= OnLanguageGet;

    private static ScriptableObject? Reward(GameObject item) {
        if (!HeroSwitch.HornetActive) return null;

        var stats = item.GetComponent<ShopItemStats>();
        // Map A charm notches to Memory Lockets
        if (stats.specialType == NotchSpecialType) return SCollectableItemManager.GetItemByName(ProgressionModule.MemoryLocket);

        var pdBool = stats.playerDataBoolName;
        if (!pdBool.StartsWith(CharmBoolPrefix, StringComparison.Ordinal)) return null;
        return ProgressionModule.ToolForCharm(int.Parse(pdBool.Substring(CharmBoolPrefix.Length)));
    }

    private static Sprite Icon(ScriptableObject reward) => reward switch {
        SToolItem tool => tool.InventorySpriteBase,
        SCollectableItem item => item.GetIcon(SCollectableItem.ReadSource.Shop),
        _ => throw new ArgumentException(reward.name)
    };

    private static string DisplayName(ScriptableObject reward) => reward switch {
        SToolItem tool => tool.DisplayName,
        SCollectableItem item => item.GetDisplayName(SCollectableItem.ReadSource.Shop),
        _ => throw new ArgumentException(reward.name)
    };

    private static void OnBuildItemList(Action<ShopMenuStock> orig, ShopMenuStock self) {
        orig(self);

        foreach (var prefab in self.stock) {
            var item = self.spawnedStock[prefab];
            if (Reward(item) is { } reward) {
                SpriteOf(item).sprite = Icon(reward);
            }
            else {
                // Restores the charm sprite after a Hornet visit, since the shop reuses its items.
                SpriteOf(item).sprite = SpriteOf(prefab).sprite;
            }
        }
    }

    private static SpriteRenderer SpriteOf(GameObject stockItem) =>
        stockItem.transform.Find(ItemSprite).GetComponent<SpriteRenderer>();

    private static string OnGetNameConvo(Func<ShopMenuStock, int, string> orig, ShopMenuStock self, int itemNum) =>
        Reward(self.stockInv[itemNum]) is { } reward ? TextKeyPrefix + DisplayName(reward) : orig(self, itemNum);

    private static int OnGetNotchCost(Func<ShopMenuStock, int, int> orig, ShopMenuStock self, int itemNum) =>
        Reward(self.stockInv[itemNum]) is SToolItem ? 0 : orig(self, itemNum);

    private static string OnLanguageGet(string key, string sheet, string orig) =>
        key.StartsWith(TextKeyPrefix, StringComparison.Ordinal) ? key.Substring(TextKeyPrefix.Length) : orig;
}
