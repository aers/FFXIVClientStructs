using FFXIVClientStructs.FFXIV.Client.Game.Network;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace FFXIVClientStructs.FFXIV.Client.UI.Info;

// Client::UI::Info::InfoProxyCrossRealm
//   Client::UI::Info::InfoProxyInterface
[InfoProxy(InfoProxyId.CrossRealmParty)]
[GenerateInterop]
[Inherits<InfoProxyInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x1A58)]
public unsafe partial struct InfoProxyCrossRealm {
    [FieldOffset(0x30)] private ushort ListingsReceived; // caps at 100
    /// <remarks> Index of the first listing on the next page, -1 if none </remarks>
    [FieldOffset(0x32)] private short NextPageStart;
    /// <remarks> Index of the first listing on the previous page, -1 if none </remarks>
    [FieldOffset(0x34)] private short PrevPageStart;
    /// <remarks> PrevPageStart from before the current request, restored if the response doesn't have one </remarks>
    [FieldOffset(0x36)] private short LastPrevPageStart;

    [FieldOffset(0x440)] public ListingFilter Filter;
    [FieldOffset(0x480)] public int PageSize; // 1 .. 100
    [FieldOffset(0x484)] public byte PageIndex;
    [FieldOffset(0x485)] public byte LocalPlayerGroupIndex;
    [FieldOffset(0x486)] public byte GroupCount;

    [FieldOffset(0x488)] public bool IsCrossRealm; //i guess?
    [FieldOffset(0x489)] public bool IsInAllianceRaid;
    [FieldOffset(0x48A)] public bool IsPartyLeader;
    [FieldOffset(0x48B)] public bool IsInCrossRealmParty;
    /// <remarks> <see cref="ReceiveListing"/> drops the next listings packet and clears this </remarks>
    [FieldOffset(0x48C)] public bool DiscardNextListingPacket;
    [FieldOffset(0x48D)] public bool WaitingForListings;
    [FieldOffset(0x48E)] private bool WaitingForNameSearch;

    [FieldOffset(0x498), FixedSizeArray] internal FixedSizeArray6<CrossRealmGroup> _crossRealmGroups;

    [FieldOffset(0x1A50)] private ushort RequestSequence;
    [FieldOffset(0x1A52)] private ushort LastRequestSequence;

    [MemberFunction("E8 ?? ?? ?? ?? F6 D8 1A C0")]
    public static partial bool IsCrossRealmParty();

    [MemberFunction("E8 ?? ?? ?? ?? 0F B6 5C 24 ?? 84 C0")]
    public static partial bool IsAllianceRaid();

    [MemberFunction("E8 ?? ?? ?? ?? 40 3A F8 0F 85")]
    public static partial byte GetGroupIndex(byte group);

    [MemberFunction("E8 ?? ?? ?? ?? 3C ?? 77 ?? C7 43")]
    public static partial byte GetPartyMemberCount();

    [MemberFunction("E8 ?? ?? ?? ?? 0F B6 C0 EB 08")]
    public static partial byte GetGroupMemberCount(int groupIndex);

    [MemberFunction("E8 ?? ?? ?? ?? 8B CB 89 5D")]
    public static partial CrossRealmMember* GetGroupMember(uint memberIndex, int groupIndex = -1);

    [MemberFunction("E8 ?? ?? ?? ?? 48 85 C0 74 0C 0F B6 40 2E")]
    public static partial CrossRealmMember* GetMemberByContentId(ulong contentId);

    [MemberFunction("48 89 5C 24 ?? 48 89 7C 24 ?? 4C 8B 15")]
    public static partial CrossRealmMember* GetMemberByEntityId(uint entityId);

    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 75 ?? ?? ?? ?? 48 8B CB FF 50 ?? 41 0F B7 4E")]
    public static partial bool IsContentIdInParty(ulong contentId);

    [MemberFunction("E8 ?? ?? ?? ?? 88 9F ?? ?? ?? ?? 0F B6 F0")]
    public static partial bool IsLocalPlayerInParty();

    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 75 3F 33 D2")]
    public static partial bool IsLocalPlayerPartyLeader();

    [MemberFunction("40 53 41 57 48 83 EC 28 48 8B D9 4C 8B FA 48 8B 0D")]
    public partial void ReceiveListing(ServerIpcSegment<CrossRealmListingSegmentPacket>* packet);

    [MemberFunction("0F B7 51 34 66 85 D2 78 ?? 0F B6 81 ?? ?? ?? ?? 84 C0 74 ?? FE C8")]
    public partial bool RequestPrevPage();

    /// <summary> Requests the page starting at listing <paramref name="start"/> using <see cref="Filter"/> and <see cref="PageSize"/>. </summary>
    [MemberFunction("48 89 5C 24 ?? 55 56 57 48 8D AC 24 ?? ?? ?? ?? 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 ?? ?? ?? ?? 48 8B D9 0F BF F2")]
    public partial bool SendListingsRequest(short start);

    [StructLayout(LayoutKind.Explicit, Size = 0x40)]
    public struct ListingFilter {
        /// <remarks> 0 for the All tab, otherwise 1 &lt;&lt; tab </remarks>
        [FieldOffset(0x04)] public AgentLookingForGroup.DutyCategory Category;

        // I only took a brief look at these
        [FieldOffset(0x10)] private ulong Jobs;
        [FieldOffset(0x18)] private ushort MinItemLevel;
        [FieldOffset(0x1A)] private byte Languages;
        [FieldOffset(0x1B)] private byte SearchArea;

        [FieldOffset(0x20)] private uint Duty1;
        [FieldOffset(0x28)] private uint Duty2;
        [FieldOffset(0x30)] private uint Duty3;
        [FieldOffset(0x38)] private uint Duty4;
    }
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x348)]
public unsafe partial struct CrossRealmGroup {
    [FieldOffset(0x00)] public byte GroupMemberCount;
    [FieldOffset(0x08), FixedSizeArray] internal FixedSizeArray8<CrossRealmMember> _groupMembers;
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x68)]
public unsafe partial struct CrossRealmMember {
    [FieldOffset(0x10)] public ulong ContentId;

    [FieldOffset(0x20)] public uint EntityId;

    [FieldOffset(0x28)] public byte Level;

    [FieldOffset(0x2A)] public short HomeWorld;
    [FieldOffset(0x2C)] public short CurrentWorld;
    [FieldOffset(0x2E)] public byte ClassJobId;

    [FieldOffset(0x33), FixedSizeArray(isString: true)] internal FixedSizeArray32<byte> _name;

    [FieldOffset(0x58)] public CStringPointer NameOverride;
    [FieldOffset(0x60)] public byte MemberIndex;
    [FieldOffset(0x61)] public byte GroupIndex;

    [FieldOffset(0x63)] public bool IsPartyLeader;
}
