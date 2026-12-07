using FFXIVClientStructs.FFXIV.Client.Game;

namespace FFXIVClientStructs.FFXIV.Client.UI.Agent;

// Client::UI::Agent::AgentGrandCompanySupply
//   Client::UI::Agent::AgentInterface
//     Component::GUI::AtkModuleInterface::AtkEventInterface
[Agent(AgentId.GrandCompanySupply)]
[GenerateInterop]
[Inherits<AgentInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x98)]
public unsafe partial struct AgentGrandCompanySupply {
    [FieldOffset(0x60)] public SupplyProvisioningData* SupplyProvisioningData;
    [FieldOffset(0x68)] public GrandCompanyItem* ItemArray;
    [FieldOffset(0x70)] public int* OrderedItemArrayIndexes;
    [FieldOffset(0x78)] public int NumItems;
    [FieldOffset(0x90)] public short SelectedTab;

    public Span<GrandCompanyItem> ItemArraySpan => new(ItemArray, NumItems);
    public Span<int> OrderedItemArrayIndexesSpan => new(OrderedItemArrayIndexes, NumItems);
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x790)]
public unsafe partial struct SupplyProvisioningData {
    [FieldOffset(0x40), FixedSizeArray] internal FixedSizeArray8<SupplyProvisioningItem> _supplyData;

    [FieldOffset(0x580), FixedSizeArray] internal FixedSizeArray3<SupplyProvisioningItem> _provisioningData;
}

[StructLayout(LayoutKind.Explicit, Size = 0xA8)]
public struct SupplyProvisioningItem {
    [FieldOffset(0x00)] public uint ItemId;
    [FieldOffset(0x04)] public int ExpReward;
    [FieldOffset(0x08)] public int SealReward;

    [FieldOffset(0x1A)] public byte NumRequested;
    [FieldOffset(0x28)] public Utf8String ItemName;

    [FieldOffset(0x90)] public uint ItemCategoryIconId; // eg, Bracelet IconId, Body IconId
}

/// <summary>
/// Positions 0-7 are supply items (CRP, BSM, ...)
/// Positions 8-10 are provisioning items (MIN, BTN, FSH)
/// Positions 11+ are expert delivery items
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 0xA0)]
public struct GrandCompanyItem {
    [FieldOffset(0x00)] public Utf8String ItemName;

    /// <summary>
    /// For supply and provisioning items: Always Inventory1 (even if you have none in your inventory).
    /// </summary>
    [FieldOffset(0x68)] public InventoryType Inventory;

    [FieldOffset(0x70)] public uint IconId;
    [FieldOffset(0x74)] public int ExpReward;
    [FieldOffset(0x78)] public int SealReward;
    [FieldOffset(0x80)] public int NumPossessed;
    [FieldOffset(0x84)] public uint ItemId;
    [FieldOffset(0x88)] public uint RequirementItemId;
    [FieldOffset(0x8C)] public int Position; // position within AgentGrandCompanySupply.ItemArray
    [FieldOffset(0x90), Obsolete("Type too big. Use NumRequestedShort for now.")] public int NumRequested;
    [FieldOffset(0x90)] public short NumRequestedShort;
    [FieldOffset(0x92)] public byte OrderMinor;
    [FieldOffset(0x93)] public byte OrderMajor;
    /// <summary>
    /// For supply and provisioning items: Level
    /// For expert delivery items: ItemLevel
    /// </summary>
    [FieldOffset(0x94)] public short ItemLevel;
    /// <summary>
    /// for supply and provisioning items: always 0.
    /// </summary>
    [FieldOffset(0x96)] public byte ItemUiCategory;
    [FieldOffset(0x97)] public byte Slot;
    /// <summary>
    /// For supply and provisioning items: the ClassJob the mission is for (8 CRP to 18 FSH).
    /// For expert delivery items: 0.
    /// </summary>
    [FieldOffset(0x98)] public byte ClassJobId;
    [FieldOffset(0x99)] public byte Tab;
    /// <summary>
    /// 0 = Elsewhere<br/>
    /// 1 = Inventory<br/>
    /// 2 = Armoury
    /// </summary>
    [FieldOffset(0x9A)] public byte ItemLocation;
    [FieldOffset(0x9B)] public byte TurnInAvailable; // TODO: bool, rename and remove property
    [FieldOffset(0x9C)] public byte Bonus; // TODO: bool, rename and remove property
    /// <summary>
    /// Set for an armoury chest copy that a gear set uses (what the "Hide Gear Set Items" filter hides).<br/>
    /// A gear set item in the inventory reads <see langword="false"/>.
    /// </summary>
    [FieldOffset(0x9D)] public bool IsArmouryGearsetItem;
    [FieldOffset(0x9E)] public bool IsHighQuality;

    public bool IsTurnInAvailable => TurnInAvailable == 0;
    public bool IsBonusReward => Bonus != 0;
}
