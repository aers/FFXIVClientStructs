using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.System.Input;
using FFXIVClientStructs.FFXIV.Component.GUI;
using static FFXIVClientStructs.FFXIV.Common.Configuration.ConfigBase;

namespace FFXIVClientStructs.FFXIV.Client.UI.Agent;

// Client::UI::Agent::AgentHUD
//   Client::UI::Agent::AgentInterface
//     Component::GUI::AtkModuleInterface::AtkEventInterface
//   Common::Configuration::ConfigBase::ChangeEventInterface
[Agent(AgentId.Hud)]
[GenerateInterop]
[Inherits<AgentInterface>, Inherits<ChangeEventInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x4EC8)]
public unsafe partial struct AgentHUD {
    [FieldOffset(0x60)] public HudStatus* Status;

    [FieldOffset(0x110), FixedSizeArray] internal FixedSizeArray20<int> _systemMenuCommandIds;

    [FieldOffset(0x164)] public int SystemMenuEntryCount;
    [FieldOffset(0x168)] public uint SystemMenuAddonId;

    [FieldOffset(0x3D0), FixedSizeArray] internal FixedSizeArray20<Utf8String> _systemMenuStrings;
    [FieldOffset(0xBF0)] public uint CastBarAddonId;

    [FieldOffset(0xC10)] public GameObjectId CurrentTargetId;
    [FieldOffset(0xC18)] public int TargetCounter;
    [FieldOffset(0xC20)] public GameObjectId TargetPartyMemberId;
    [FieldOffset(0xC28)] public int TargetSwitchToSelfCounter;
    [FieldOffset(0xC2C)] public uint CurrentBattleCharaTargetLevel;

    [FieldOffset(0xE04)] public int CompanionSummonTimer;

    /// <remarks> The local player is always first in the Span, their actual position in the UI can be retrieved using Index </remarks>
    [FieldOffset(0xE10), FixedSizeArray] internal FixedSizeArray10<HudPartyMember> _partyMembers;

    [FieldOffset(0x145C)] public short PartyMemberCount;
    [FieldOffset(0x1464)] public uint PartyTitleAddonId;
    [FieldOffset(0x1468), FixedSizeArray] internal FixedSizeArray40<uint> _raidMemberIds;
    [FieldOffset(0x1508)] public int RaidGroupSize;

    [FieldOffset(0x151C), FixedSizeArray] internal FixedSizeArray10<HudPartyMemberEnmity> _hudPartyMemberEnmity;
    [FieldOffset(0x1598), FixedSizeArray] internal FixedSizeArray10<Pointer<HudPartyMemberEnmity>> _hudPartyMemberEnmityPtrs;

    [FieldOffset(0x3490), FixedSizeArray] internal FixedSizeArray30<HudTargetInfoBuffTimeRemainingCacheEntry> _targetInfoBuffTimeRemainingCache;

    [FieldOffset(0x3620)] public uint ExpCurrentExperience;
    [FieldOffset(0x3624)] public uint ExpNeededExperience;
    [FieldOffset(0x3628)] public uint ExpRestedExperience;
    [FieldOffset(0x362C)] public uint CharacterClassJobId;

    [FieldOffset(0x363C)] public uint ExpClassJobId;
    [FieldOffset(0x3640)] public ushort ExpLevel;
    [FieldOffset(0x3642)] public ushort ExpContentLevel; // level in eureka and bozja for example
    [FieldOffset(0x3644)] public AgentHudExpFlag ExpFlags;

    [FieldOffset(0x3650), FixedSizeArray] internal FixedSizeArray16<HudQueuedBattleTalk> _queuedBattleTalks;

    [FieldOffset(0x4B30)] public StdVector<MapMarkerData> MapMarkers;
    [FieldOffset(0x4B48)] public StdVector<Pointer<MapMarkerData>> MapMarkerPtrs;

    [MemberFunction("48 8B 81 ?? ?? ?? ?? 44 8B C2 83 E2 1F")]
    public partial bool IsMainCommandEnabled(uint mainCommandId);

    [MemberFunction("E8 ?? ?? ?? ?? 40 32 FF 45 32 C0")]
    public partial bool SetMainCommandEnabledState(uint mainCommandId, bool enabled);

    [MemberFunction("48 85 D2 74 7F 48 89 5C 24")]
    public partial void OpenContextMenuFromTarget(GameObject* gameObject);

    [MemberFunction("48 89 5C 24 ?? 48 89 6C 24 ?? 57 48 83 EC 20 49 63 D8")]
    public partial void OpenContextMenuFromPartyAddon(int ownerAddonId, int hudPartyMemberIndex);

    [MemberFunction("E8 ?? ?? ?? ?? EB 08 48 8B CB E8 ?? ?? ?? ?? 48 8B 4C 24 ?? 45 85 F6")]
    public partial CStringPointer GetMainCommandString(uint commandId, bool includeKeybind = true, bool includeNewIndicator = false);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 48 8B CF 4C 89 B4 24")]
    public partial void OpenSystemMenu(AtkValue* atkValueArgs, uint menuSize);

    [MemberFunction("E8 ?? ?? ?? ?? 40 B5 ?? 41 B9")]
    public partial bool HandleMainCommandOperation(MainCommandOperation operation, uint param1, int param2 = -1, byte* param3 = null);

    [MemberFunction("E8 ?? ?? ?? ?? E8 ?? ?? ?? ?? 84 C0 75 ?? 80 BF")]
    public partial void UpdateExp(NumberArrayData* expNumberArray, StringArrayData* expStringArray, StringArrayData* characterStringArray);

    [MemberFunction("48 89 5C 24 ?? 48 89 6C 24 ?? 48 89 7C 24 ?? 41 56 48 83 EC 30 48 8B F9 48 8B 49 10")]
    public partial void UpdateTargetInfo();

    [MemberFunction("E8 ?? ?? ?? ?? 8B 44 24 64 48 8D 4D B0")]
    public partial void UpdateStatusDisplay(HudStatus.DisplayStatus* displayStatus, StringArrayData* stringArray, int stringArrayIndex, int iconId, int remainingTime, byte unkCrafterStatus, bool isPermanent);
}

[StructLayout(LayoutKind.Explicit, Size = 0x0C)]
public struct HudPartyMemberEnmity {
    [FieldOffset(0x00)] public uint EntityId;
    [FieldOffset(0x04)] public int Enmity;
    [FieldOffset(0x08)] public short Index;
}

[StructLayout(LayoutKind.Explicit, Size = 0x28)]
public unsafe struct HudPartyMember {
    [FieldOffset(0x0)] public BattleChara* Object;
    [FieldOffset(0x8)] public CStringPointer Name;
    [FieldOffset(0x10)] public ulong ContentId;
    [FieldOffset(0x18)] public uint EntityId;
    [FieldOffset(0x20)] public byte Index;
}

[StructLayout(LayoutKind.Explicit, Size = 8 + 4)]
public struct HudTargetInfoBuffTimeRemainingCacheEntry {
    [FieldOffset(0x00)] public uint Icon;
    [FieldOffset(0x04)] public uint TimeRemaining;
    [FieldOffset(0x08)] private byte Unk8;
    [FieldOffset(0x09)] public bool HasTimeRemaining;
    [FieldOffset(0x0A)] internal bool UnkA; // temporary value to reset TimeRemaining after setting it?!?
}

[StructLayout(LayoutKind.Explicit, Size = 0xE8)]
public unsafe struct HudQueuedBattleTalk {
    [FieldOffset(0x0)] public bool IsPending;
    //[FieldOffset(0x1)] private byte Unk1;
    [FieldOffset(0x2)] public byte Style;

    [FieldOffset(0x8)] public Utf8String Name;
    [FieldOffset(0x70)] public Utf8String Text;
    [FieldOffset(0xDC)] public uint Image;
    [FieldOffset(0xE0)] public int Sound;
    [FieldOffset(0xE4)] public uint EntityId;
}

[StructLayout(LayoutKind.Explicit, Size = 0x200, Pack = 0x8)]
[GenerateInterop]
public unsafe partial struct HudStatus {
    [FieldOffset(0x0), FixedSizeArray] internal FixedSizeArray30<DisplayStatus> _DisplayedStatus;
    [FieldOffset(0x168), FixedSizeArray] internal FixedSizeArray30<uint> _StatusIds;
    [FieldOffset(0x1E0), FixedSizeArray] internal FixedSizeArray4<ushort> _StatusCustomAddonIds;
    [FieldOffset(0x1E8)] public UIModuleInterface* UiModuleInterface;
    [FieldOffset(0x1F0)] public AgentHUD* AgentHUD;
    [FieldOffset(0x1F8)] public ushort AddonId;

    [StructLayout(LayoutKind.Explicit, Size = 0x10, Pack = 0x8)]
    [GenerateInterop]
    public unsafe partial struct Status {
        [FieldOffset(0x0)] public uint StatusId;
        [FieldOffset(0x4)] public int RemainingTime;
        [FieldOffset(0x8)] public ushort Param;
        [FieldOffset(0xA)] public bool PartyListPriority;
        [FieldOffset(0xB)] public bool CanIncreaseRewards;
        [FieldOffset(0xC)] public bool IsOwnStatus;
        [FieldOffset(0xD)] public byte StatusIndex;

        [MemberFunction("E8 ?? ?? ?? ?? 6B DD 2B")]
        public partial uint ProcessStatuses(int maxIndex, int entityId1, int entityId2, StatusManager* statusManager, PlayerState* playerState, char unk1, char unk2, char unk3, nint unk4, int unk5); // TODO: use bool instead of char
    }

    [StructLayout(LayoutKind.Explicit, Size = 0xC, Pack = 0x4)]
    public unsafe struct DisplayStatus {
        [FieldOffset(0x0)] public uint IconId;
        [FieldOffset(0x4)] public int RemainingTime;
        [FieldOffset(0x8)] private byte UnkStatusFlag;
        [FieldOffset(0x9)] public bool IsUpdated;
        [FieldOffset(0xA)] public bool IsProcessedOnce;
    }

    [MemberFunction("E8 ?? ?? ?? ?? 4D 8B CF 4C 8B C5 49 8B D6 48 8B CF")]
    public partial void Update(NumberArrayData* numberArray, StringArrayData* stringArray);

    [MemberFunction("E8 ?? ?? ?? ?? 4C 8B 74 24 ?? 4C 8B 6C 24 ?? 48 8B 6C 24 ??")]
    public partial void UpdateCharacter(NumberArrayData* numberArray);

    [MemberFunction("E8 ?? ?? ?? ?? 44 8B 86 ?? ?? ?? ?? 33 D2 48 8B CB")]
    public partial void UpdateCharacterRecorded(NumberArrayData* numberArray, BattleChara* battleChara);

    [MemberFunction("E8 ?? ?? ?? ?? 40 0A F8 B9")]
    public partial bool UpdateWorldTravelToDo(NumberArrayData* numberArray, StringArrayData* stringArray, bool force);
}

[Flags]
public enum AgentHudExpFlag : byte {
    None = 0,
    Unk1 = 1 << 0,
    Synced = 1 << 1,
    ExpLocked = 1 << 2,
    MaxLevel = 1 << 3,
    InEureka = 1 << 4,
    InOccultCrescent = 1 << 5,
}

public enum MainCommandOperation {
    SetCategoryNames = 0,
    /// <remarks> param1: MainCommandId </remarks>
    ExecuteMainCommand = 1,
    /// <remarks> param1: MainCommandId | 0x10000 for enabled, otherwise just MainCommandId. </remarks>
    SetMainCommandEnabledState = 2,
    /// <remarks> Fired <see cref="InputId.MENU_SYSTEM"/> was pressed. </remarks>
    OpenSystemMenu = 4,
    /// <remarks> param1: 0 = Hide, 1 = Show </remarks>
    SetVisibility = 5,
    // Unk6 = 6,
    SetCategoryPatchMarks = 7,
}
