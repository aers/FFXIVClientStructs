namespace FFXIVClientStructs.FFXIV.Client.Game.Network;

public enum InviteType : byte {
    Party = 1,
    FriendRequest = 2,
    FreeCompanyPetition = 4,
    FreeCompany = 5,
    NoviceNetwork = 8,
    CrossRealmParty = 9,
    FriendRequestResponse = 12,
    InstanceParty = 14,
    PvPTeam = 15,
}

/// <remarks> Packet for <see cref="Client.Network.PacketDispatcher.HandleInviteResultPacket"/> </remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x30)]
public partial struct InviteResultPacket {
    [FieldOffset(0x00)] public ulong ContentId;
    [FieldOffset(0x08)] public uint LogMessageId; // only set on error
    [FieldOffset(0x0C)] public ushort HomeWorldId;
    [FieldOffset(0x0E)] public InviteType Type;
    [FieldOffset(0x0F)] private byte Flags;
    [FieldOffset(0x10), FixedSizeArray(isString: true)] internal FixedSizeArray32<byte> _name;
}
