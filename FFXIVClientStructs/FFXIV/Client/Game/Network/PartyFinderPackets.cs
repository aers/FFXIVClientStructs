using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Client.UI.Info;

namespace FFXIVClientStructs.FFXIV.Client.Game.Network;

/// <summary>
/// Packet for Party Finder listings.
/// </summary>
/// <remarks>
/// Received by <see cref="InfoProxyCrossRealm.ReceiveListing"/>.<br/>
/// Entries passed to <see cref="AgentLookingForGroup"/>.
/// </remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x650)]
public partial struct CrossRealmListingSegmentPacket {
    /// <remarks> Id sent by <see cref="InfoProxyCrossRealm.SendListingsRequest"/>. </remarks>
    [FieldOffset(0x00)] public uint RequestId;
    /// <remarks> Index of the first listing on the previous page, -1 if none. Copied to <see cref="InfoProxyCrossRealm.PrevPageStart"/> </remarks>
    [FieldOffset(0x04)] public short PrevPageStart;
    /// <remarks> Index of the first listing on the next page, -1 if none. Copied to <see cref="InfoProxyCrossRealm.NextPageStart"/> </remarks>
    [FieldOffset(0x08)] public short NextPageStart;

    /// <remarks> Starts at 1, counts up, ends with 0 </remarks>
    [FieldOffset(0x0C)] public ushort SegmentIndex;

    [FieldOffset(0x10), FixedSizeArray] internal FixedSizeArray4<CrossRealmListing> _entries;

    /// <remarks> This struct differs slightly from AgentLookingForGroup.Detailed! </remarks>
    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x190)]
    public partial struct CrossRealmListing {
        [FieldOffset(0x00)] public ulong ListingId;
        [FieldOffset(0x08)] public ulong AccountId;
        [FieldOffset(0x10)] public ulong ContentId;

        [FieldOffset(0x1C)] public uint Category;
        /// <remarks> ContentFinderCondition RowId or LFGExtensionContent RowId (or ...?) depending on DutyType </remarks>
        [FieldOffset(0x20)] public ushort Duty;
        [FieldOffset(0x22)] public ushort DutyType;

        [FieldOffset(0x2E)] public ushort WorldId;

        [FieldOffset(0x38)] public byte Objective;
        [FieldOffset(0x39)] public byte BeginnersWelcome;
        [FieldOffset(0x3A)] public byte CompletionStatus;
        [FieldOffset(0x3B)] public byte DutyFinderSettings;
        [FieldOffset(0x3C)] public byte LootRule;

        [FieldOffset(0x40)] public int LastPatchHotfixTimestamp;
        [FieldOffset(0x44)] public ushort TimeLeft; // maybe uint?

        [FieldOffset(0x4C)] public ushort AvgItemLv;
        [FieldOffset(0x4E)] public ushort HomeWorldId;
        [FieldOffset(0x50)] public ushort CurrentWorldId;
        [FieldOffset(0x52)] public byte ClientLanguage;
        [FieldOffset(0x53)] public byte TotalSlots;
        [FieldOffset(0x54)] public byte SlotsFilled;

        [FieldOffset(0x56)] public byte JoinConditionFlags;
        [FieldOffset(0x57)] public bool IsAlliance;
        [FieldOffset(0x58)] public byte NumberOfParties;

        [FieldOffset(0x60), FixedSizeArray] internal FixedSizeArray8<ulong> _slotFlags;
        [FieldOffset(0xA0), FixedSizeArray] internal FixedSizeArray8<byte> _jobsPresent;
        [FieldOffset(0xA8), FixedSizeArray(isString: true)] internal FixedSizeArray32<byte> _name;
        [FieldOffset(0xC8), FixedSizeArray(isString: true)] internal FixedSizeArray192<byte> _description;
    }
}
