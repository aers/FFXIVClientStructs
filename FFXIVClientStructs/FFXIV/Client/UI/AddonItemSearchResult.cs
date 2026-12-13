using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

// Client::UI::AddonItemSearchResult
//   Component::GUI::AtkUnitBase
//     Component::GUI::AtkEventListener
[Addon("ItemSearchResult")]
[GenerateInterop]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x3E8)]
public unsafe partial struct AddonItemSearchResult {
    [FieldOffset(0x240)] public AtkTextNode* ItemName;
    [FieldOffset(0x238)] public AtkComponentIcon* ItemIcon;
    [FieldOffset(0x260)] public AtkComponentButton* History;
    [FieldOffset(0x268)] public AtkComponentButton* AdvancedSearch;
    [FieldOffset(0x278)] public AtkComponentList* Results;
    [FieldOffset(0x280)] public AtkTextNode* HitsMessage;
    [FieldOffset(0x288)] public AtkTextNode* ErrorMessage;
    [FieldOffset(0x290)] public AtkTextNode* CurrentGil;
    [FieldOffset(0x298)] public ItemSearchResultItem* ListItems;
    [FieldOffset(0x2A0)] public uint ListItemCount;

    /// <summary>
    /// Contains data for the ListItemRenderer, most of the data is in string form.
    /// </summary>
    public Span<ItemSearchResultItem> ListItemsSpan => new(ListItems, (int) ListItemCount);
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public unsafe partial struct ItemSearchResultItem {
    [FieldOffset(0x04)] public uint CityStateIconId;
    [FieldOffset(0x08)] public CStringPointer Price;
    [FieldOffset(0x10)] public CStringPointer TotalPrice;
    [FieldOffset(0x18)] public CStringPointer TotalPriceWithFee;
    [FieldOffset(0x20)] public CStringPointer Quantity;
    [FieldOffset(0x28)] public CStringPointer Retainer;
    [FieldOffset(0x30)] private ulong UnkId; // Large id value, doesn't seem to match PlayerContentId
    [FieldOffset(0x38)] public byte MateriaCount;
    [FieldOffset(0x39)] public bool IsHq;
}
