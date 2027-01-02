using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace FFXIVClientStructs.FFXIV.Client.Game.Network;

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x290)]
public partial struct SpawnNpcPacket {
    [FieldOffset(0x00)] public uint GimmickId;
    /// <remarks> Instance ID of an Event NPC. Seen for Event NPCs that turn into Battle NPCs (during quests, for example.) </remarks>
    [FieldOffset(0x04)] public uint EventNpcInstanceId; // CharacterData.EventNpcInstanceId
    [FieldOffset(0x08)] public byte CharacterDataFlags; // CharacterData.Flags
    /// <remarks> Sets CharacterData.Icon. This is usually the same value as BNpcBase.Rank - but not always. </remarks>
    [FieldOffset(0x09)] public byte CharacterDataIcon;
    /// <remarks> If true, other Npcs that don't ForceLink will link (in one-direction) to this one. This only forms if the party is too powerful. </remarks>
    [FieldOffset(0x0A)] public bool ForceLink; // flag to toggle 2 on Character+0x48
    /// <remarks> How many other BNpcs can be linked in this family. </remarks>
    [FieldOffset(0x0B)] public byte MaxLinks;
    /// <remarks> Arbitrary value that links BNpcs together based on party level. </remarks>
    [FieldOffset(0x0C)] public byte LinkGroup;
    /// <remarks> How far the link members can be apart. </remarks>
    [FieldOffset(0x0D)] public byte LinkRange;
    /// <remarks> Arbitrary value that links BNpcs together regardless of party level. </remarks>
    [FieldOffset(0x0E)] public byte LinkFamily;
    /// <remarks> If true, this is the parent in its LinkFamily. </remarks>
    [FieldOffset(0x0F)] public bool LinkParent;
    [FieldOffset(0x10)] public CommonSpawnData Common;
    /// <remarks> If this is a BNpcPart, only the first element is used. It controls the scale column the client uses from the BNpcParts Excel sheet. </remarks>
    [FieldOffset(0x288), FixedSizeArray] internal FixedSizeArray6<byte> _partStatesOrScale;
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x298)]
public partial struct SpawnPlayerPacket {
    [FieldOffset(0x00)] public ulong AccountId;
    [FieldOffset(0x08)] public ulong ContentId;
    [FieldOffset(0x10)] public ushort TitleId;
    [FieldOffset(0x12)] public ushort TimelineBaseOverride;
    [FieldOffset(0x14)] public ushort CurrentWorldId;
    [FieldOffset(0x16)] public ushort HomeWorldId;
    [FieldOffset(0x18)] public byte GMRank;
    [FieldOffset(0x19)] private ushort Unk19; // Character+0x1CE0
    [FieldOffset(0x1B)] private byte OnlineStatus;
    [FieldOffset(0x1C)] private byte Pose; // 4 bits PoseType, 4 bits CPoseState
    [FieldOffset(0x1D)] private ushort Unk1D; // GameObject+0x32
    [FieldOffset(0x1F)] private byte Unk1F; // padding!?
    [FieldOffset(0x20)] public CommonSpawnData Common;
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x278)]
public partial struct CommonSpawnData {
    [FieldOffset(0x00)] public GameObjectId TargetId;
    [FieldOffset(0x08)] public CrestData FreeCompanyCrestData;
    [FieldOffset(0x10)] public WeaponModelId MainhandWeaponModel;
    [FieldOffset(0x18)] public WeaponModelId OffhandWeaponModel;
    [FieldOffset(0x20)] public WeaponModelId CraftToolModel;
    [FieldOffset(0x28)] public GameObjectId CombatTaggerId;
    [FieldOffset(0x30)] public uint BaseId;
    [FieldOffset(0x34)] public uint NameId;
    [FieldOffset(0x38)] public uint LayoutId;
    [FieldOffset(0x3C)] public uint ObjectType; // depends on ObjectKind? can be CompanionOwnerId, can also be FurnitureMemory index
    [FieldOffset(0x40)] public uint EventId; // TODO: Change to EventId
    [FieldOffset(0x44)] public uint OwnerId;
    [FieldOffset(0x48)] public uint TetherTargetId;
    [FieldOffset(0x4C)] public uint MaxHealthPoints;
    [FieldOffset(0x50)] public uint HealthPoints;
    [FieldOffset(0x54)] public uint DisplayFlags;
    [FieldOffset(0x58)] public ushort FateId;
    [FieldOffset(0x5A)] public ushort MaxResourcePoints; // MP/GP/CP
    [FieldOffset(0x5C)] public ushort ResourcePoints;
    [FieldOffset(0x5E)] public ushort Behavior;
    [FieldOffset(0x60)] public ushort ModelChara;
    [FieldOffset(0x62)] public ushort Rotation;
    [FieldOffset(0x64)] public ushort MountId;
    [FieldOffset(0x66)] public ushort CompanionId;
    [FieldOffset(0x68)] public ushort FollowMountId;
    [FieldOffset(0x6A)] public ushort OrnamentId;
    [FieldOffset(0x6C)] public ushort TetherId;
    [FieldOffset(0x6E)] public byte SpawnIndex;
    [FieldOffset(0x6F)] public CharacterModes CharacterMode;
    [FieldOffset(0x70)] public byte ModeParam;
    [FieldOffset(0x71)] public ObjectKind ObjectKind;
    [FieldOffset(0x72)] public byte SubKind; // TODO: Change to BattleNpcSubKind
    [FieldOffset(0x73)] public byte VoiceId;
    [FieldOffset(0x74)] public byte FreeCompanyCrestBitfield;
    [FieldOffset(0x75)] public byte Battalion;
    [FieldOffset(0x76)] public byte Level;
    [FieldOffset(0x77)] public byte ClassJobId;
    [FieldOffset(0x78)] public byte EventState;
    [FieldOffset(0x79)] public bool IsHidden;
    [FieldOffset(0x7A)] public byte CombatTagType;
    [FieldOffset(0x7B)] public byte BuddyEquipHead;
    [FieldOffset(0x7C)] public byte BuddyEquipChest;
    [FieldOffset(0x7D)] public byte BuddyEquipFeet;
    [FieldOffset(0x7E)] public byte BuddyStain;
    [FieldOffset(0x7F)] public byte StatusLoopVfxId;
    [FieldOffset(0x80)] public byte ForayRank;
    [FieldOffset(0x81)] public byte ForayElement;
    [FieldOffset(0x82)] public byte ModelScaleId; // ModelContainer.ModelScaleId
    [FieldOffset(0x83)] public byte ModelState; // Timeline.ModelState
    [FieldOffset(0x84)] public byte ModelAttributeFlags; // ModelContainer.ModelAttributeFlags
    [FieldOffset(0x85)] public byte AnimationState; // Timeline.AnimationState, 4 bits each

    [FieldOffset(0x88), FixedSizeArray] internal FixedSizeArray30<StatusEffect> _statusEffects;
    [FieldOffset(0x1F0)] public global::System.Numerics.Vector3 Position;
    [FieldOffset(0x1FC), FixedSizeArray] internal FixedSizeArray10<LegacyEquipmentModelId> _equipmentModelIds;
    [FieldOffset(0x224), FixedSizeArray] internal FixedSizeArray10<byte> _modelStain2Ids;
    [FieldOffset(0x22E), FixedSizeArray] internal FixedSizeArray2<ushort> _glassesIds;
    [FieldOffset(0x232), FixedSizeArray(isString: true)] internal FixedSizeArray32<byte> _name;
    [FieldOffset(0x252)] public CustomizeData CustomizeData;
    [FieldOffset(0x26C), FixedSizeArray(isString: true)] internal FixedSizeArray6<byte> _freeCompanyTag;

    [StructLayout(LayoutKind.Explicit, Size = 0x0C)]
    public struct StatusEffect {
        [FieldOffset(0x0)] public ushort StatusId;
        [FieldOffset(0x2)] public ushort Param;
        [FieldOffset(0x4)] public float RemainingTime;
        [FieldOffset(0x8)] public uint SourceObjectId;
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public struct SpawnObjectPacket {
    [FieldOffset(0x00)] public byte ObjectIndex;
    [FieldOffset(0x01)] public byte ObjectKind; // TODO: Use ObjectKind enum
    [FieldOffset(0x02), Obsolete("Use IsTargetable")] public byte TargetableStatus;
    [FieldOffset(0x02)] public bool IsTargetable;
    [FieldOffset(0x03), Obsolete("Use IsHidden")] public byte Visibility;
    [FieldOffset(0x03)] public bool IsHidden;
    /// <remarks> <see cref="HousingObjectId"/> when <see cref="ObjectKind.HousingEventObject"/>. </remarks>
    [FieldOffset(0x04)] public uint BaseId;
    [FieldOffset(0x08)] public uint EntityId;
    /// <remarks> Used for <see cref="ObjectKind.EventObj"/> or <see cref="ObjectKind.GatheringPoint"/>. </remarks>
    [FieldOffset(0x0C)] public uint LayoutId;
    /// <remarks> Used for <see cref="ObjectKind.EventObj"/>, or for <see cref="ObjectKind.HousingEventObject"/> as bool to decide whether it is a <see cref="HousingCombinedObject"/> (true) or a <see cref="HousingEventObject"/> (false). </remarks>
    [FieldOffset(0x10)] public EventId EventId;
    [FieldOffset(0x14)] public uint OwnerId;
    /// <remarks> Used for <see cref="ObjectKind.EventObj"/>. </remarks>
    [FieldOffset(0x18)] public uint GimmickId;
    [FieldOffset(0x1C)] public float Radius;
    [FieldOffset(0x22)] public ushort Rotation;
    /// <remarks> Used for <see cref="ObjectKind.EventObj"/>. </remarks>
    [FieldOffset(0x24)] public ushort FateId;
    /// <remarks> Used for <see cref="ObjectKind.EventObj"/>. </remarks>
    [FieldOffset(0x26)] public byte EventState;
    /// <remarks> Used by <see cref="ObjectKind.GatheringPoint"/>, <see cref="ObjectKind.EventObj"/>, <see cref="ObjectKind.AreaObject"/>. </remarks>
    [FieldOffset(0x2C)] public uint Arg1;
    /// <remarks> Used by <see cref="ObjectKind.GatheringPoint"/>, <see cref="ObjectKind.EventObj"/>, <see cref="ObjectKind.HousingEventObject"/>. </remarks>
    [FieldOffset(0x30)] public uint Arg2;
    [FieldOffset(0x34)] public float PositionX;
    [FieldOffset(0x38)] public float PositionY;
    [FieldOffset(0x3C)] public float PositionZ;
}

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x70)]
public partial struct SpawnTreasurePacket {
    [FieldOffset(0x00)] public uint BaseId;
    [FieldOffset(0x04)] public uint EntityId;
    [FieldOffset(0x08)] public uint LayoutId;
    [FieldOffset(0x0C)] public ushort Rotation;
    [FieldOffset(0x0E)] public byte ObjectIndex;
    [FieldOffset(0x0F)] public byte ItemCount;
    [FieldOffset(0x10)] public byte EventState;
    [FieldOffset(0x11)] public byte CofferKind; // TODO: Change to Treasure.TreasureKind
    [FieldOffset(0x12), Obsolete("Use IsHidden")] public byte Visibility;
    [FieldOffset(0x12)] public bool IsHidden;

    [FieldOffset(0x14)] public float CountdownTime;
    [FieldOffset(0x18)] public float CountdownStartTime;
    [FieldOffset(0x1C)] public float ClaimTime;
    [FieldOffset(0x20)] public EventId EventId;
    [FieldOffset(0x24)] public uint ExportedSGRowId;
    [FieldOffset(0x28), Obsolete("Use NotTargetable")] public byte TargetableStatus;
    [FieldOffset(0x28)] public bool NotTargetable;

    [FieldOffset(0x2A)] public ushort PositionX;
    [FieldOffset(0x2C)] public ushort PositionY;
    [FieldOffset(0x2E)] public ushort PositionZ;
    [FieldOffset(0x30), FixedSizeArray] internal FixedSizeArray16<uint> _lootableItemIds;
}
