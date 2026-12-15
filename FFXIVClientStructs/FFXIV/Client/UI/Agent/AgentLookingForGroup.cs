using FFXIVClientStructs.FFXIV.Client.Game.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Info;
using FFXIVClientStructs.FFXIV.Component.Text;

namespace FFXIVClientStructs.FFXIV.Client.UI.Agent;

// Client::UI::Agent::AgentLookingForGroup
//   Client::UI::Agent::AgentInterface
//     Component::GUI::AtkModuleInterface::AtkEventInterface
//   Component::Text::TextChecker::ExecNonMacroFunc
[Agent(AgentId.LookingForGroup)]
[GenerateInterop]
[Inherits<AgentInterface>, Inherits<TextChecker.ExecNonMacroFunc>]
[StructLayout(LayoutKind.Explicit, Size = 0x36D8)]
public unsafe partial struct AgentLookingForGroup {
    [FieldOffset(0x38)] public ContentRoulette ContentRoulette;
    [FieldOffset(0x48)] public PartyContent PartyContent;
    [FieldOffset(0x60)] public InstanceContent.ContentUI ContentUI;
    [FieldOffset(0xE0)] public InfoProxyCrossRealm* InfoProxyCrossRealm;

    [FieldOffset(0x1098)] public ListingsSub Listings;
    [FieldOffset(0x13B8)] public GroupsSub Groups;

    [FieldOffset(0x14E4)] public ushort AvgItemLv;
    [FieldOffset(0x14E6)] public byte AvgItemLvEnabled;

    [FieldOffset(0x14F0), FixedSizeArray] internal FixedSizeArray32<TreasureMapDetail> _treasureMaps;

    [FieldOffset(0x2828)] public RecruitmentSub StoredRecruitmentInfo; // Holds infos for LookingForGroupCondition
    [FieldOffset(0x2CA0)] public Detailed LastViewedListing; // Holds infos about the last viewed LookingForGroupDetailed

    [FieldOffset(0x3118)] public Utf8String LastLeader;
    [FieldOffset(0x3180)] public Utf8String LastComment;
    [FieldOffset(0x31F8)] private Utf8String UnkString;

    [FieldOffset(0x35F0)] public uint OwnListingId;

    [FieldOffset(0x3620)] public ulong ListingContentId; // Only populated while a Detailed listing is opened
    [FieldOffset(0x3628), Obsolete("Use ListingAccountIdUInt64", true)] public uint ListingAccountId;
    [FieldOffset(0x3628)] public ulong ListingAccountIdUInt64; // Only populated while a Detailed listing is opened // TODO: rename back to ListingAccountId...

    [FieldOffset(0x3638)] public uint JoinConfirmAddonId; // SelectYesno

    [FieldOffset(0x36B2)] public byte NumberOfListingsDisplayed;

    [FieldOffset(0x36B9)] public byte SearchAreaTab; // 0 Data Center, 1 World, 2 Private
    [FieldOffset(0x36BB)] public byte CategoryTab; // 0 All - 16 Other
    [FieldOffset(0x36BC)] public byte GroupTypeTab; // Normal, Alliance, Custom Match

    [MemberFunction("48 89 5C 24 ?? 57 48 83 EC ?? 48 8B FA 48 8B D9 E8 ?? ?? ?? ?? 48 8B 8B ?? ?? ?? ?? 48 85 C9")]
    public partial bool OpenListing(ulong listingId);

    [MemberFunction("40 53 48 83 EC 20 48 8B D9 E8 ?? ?? ?? ?? 84 C0 74 07 C6 83 ?? ?? ?? ?? ?? 48 83 C4 20 5B C3 CC CC CC CC CC CC CC CC CC CC CC CC CC CC CC CC CC 40 53")]
    public partial bool OpenListingByContentId(ulong contentId); // Actual call inlined

    [MemberFunction("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 0F 10 81 ?? ?? ?? ?? 8B 99")]
    public partial bool RequestCategoryListings(byte category);

    [MemberFunction("E8 ?? ?? ?? ?? 8B 8B ?? ?? ?? ?? 85 C9 75 12")]
    public partial bool RequestListingsUpdate();

    [MemberFunction("40 55 53 41 54 41 57 48 8D AC 24 ?? ?? ?? ?? B8")]
    public partial void PopulateListingData(Detailed* listingData);

    [MemberFunction("40 53 48 83 EC 20 8B 81 ?? ?? ?? ?? 48 8B D9 80 A1 ?? ?? ?? ?? EF C1 E8 04 A8 01")]
    public partial void EndRecruitment();

    /// <summary>
    /// Populates the UI fields for AddonLookingForGroupCondition with data from <see cref="StoredRecruitmentInfo"/>.
    /// </summary>
    /// <remarks>
    /// Doesn't seem to respect the role flags, but seems to respect everything else.
    /// </remarks>
    [MemberFunction("48 89 5C 24 ?? 48 89 74 24 ?? 48 89 7C 24 ?? 55 41 54 41 55 41 56 41 57 48 8D AC 24 ?? ?? ?? ?? B8 ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 2B E0 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 ?? ?? ?? ?? 8B 99")]
    public partial void PopulateRecruitmentCriteriaPopup(bool a2, bool a3);

    /// <summary>
    /// Gets the duty text shown for a listing.
    /// </summary>
    /// <param name="categoryIndex">Bit index of <see cref="DutyCategory"/></param>
    /// <param name="dutyId"><see cref="ContentsId"/> or index + 1 into agent's list for fates/treasure dungeons</param>
    /// <param name="checkUnlocked">Whether to check if the duty is unlocked and return Addon#11090 (Locked Duty) if you haven't.</param>
    [MemberFunction("48 89 5C 24 ?? 55 56 57 48 81 EC ?? ?? ?? ?? 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 84 24 ?? ?? ?? ?? 41 8B D8 41 0F B6 E9 48 8B F9 83 FA 0F")]
    public partial CStringPointer GetDutyName(int categoryIndex, uint dutyId, bool checkUnlocked);

    [StructLayout(LayoutKind.Explicit, Size = 0x78)]
    public unsafe partial struct TreasureMapDetail {
        [FieldOffset(0x00)] public Utf8String String;
        [FieldOffset(0x68)] public uint DisplayOrder;
        [FieldOffset(0x6C)] public uint EventItemId;
        [FieldOffset(0x70)] private byte TreasureHuntRank; // unk
    }

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x320)]
    public unsafe partial struct ListingsSub {
        [FieldOffset(0x00), FixedSizeArray] internal FixedSizeArray50<ulong> _listingIds;
    }

    [StructLayout(LayoutKind.Explicit, Size = 0x126)]
    public struct GroupsSub;

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x478)]
    public unsafe partial struct RecruitmentSub {
        [FieldOffset(0x0C)] public DutyCategory SelectedCategory;
        [FieldOffset(0x10)] public ushort SelectedDutyId;

        [FieldOffset(0x18)] public Objective Objective;
        [FieldOffset(0x19)] public byte BeginnerFriendly;
        [FieldOffset(0x1A)] public CompletionStatus CompletionStatus;
        [FieldOffset(0x1B)] public DutyFinderSetting DutyFinderSettingFlags;
        [FieldOffset(0x1C)] public LootRule LootRule;

        [FieldOffset(0x22)] public ushort Password; // Not enabled is 10000, no password set is 0

        [FieldOffset(0x24)] public Language LanguageFlags;

        [FieldOffset(0x25)] public byte NumberOfSlotsInMainParty;

        [FieldOffset(0x26)] public byte LimitRecruitingToWorld; // 0 is enabled, 1 is disabled

        [FieldOffset(0x27)] public byte OnePlayerPerJob;
        [FieldOffset(0x28)] public byte NumberOfGroups; // 1 Normal, 3 Alliances, 6 Field Operations

        [FieldOffset(0x30), FixedSizeArray] internal FixedSizeArray48<ulong> _memberContentIds;
        [FieldOffset(0x1B0), FixedSizeArray] internal FixedSizeArray48<ulong> _slotFlags;
        [FieldOffset(0x330), FixedSizeArray(isString: true)] internal FixedSizeArray192<byte> _comment;
    }

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x478)]
    public unsafe partial struct Detailed {
        [FieldOffset(0x00)] public ulong ListingId;
        [FieldOffset(0x08)] public ulong LeaderAccountId;
        [FieldOffset(0x10)] public ulong LeaderContentId;

        [FieldOffset(0x24)] public DutyCategory Category;
        [FieldOffset(0x28)] public ushort DutyId;
        [FieldOffset(0x32)] private uint Unk32; // Seems to be a uint, not unique to listing
        [FieldOffset(0x36)] public ushort World;
        [FieldOffset(0x38)] public Objective Objective;
        [FieldOffset(0x39)] public byte BeginnerFriendly;
        [FieldOffset(0x3A)] public CompletionStatus CompletionStatus;
        [FieldOffset(0x3B)] public DutyFinderSetting DutyFinderSettingFlags;
        [FieldOffset(0x3C)] public LootRule LootRule;

        [FieldOffset(0x40)] public uint LastPatchHotfixTimestamp;
        [FieldOffset(0x48)] public uint TimeLeft;

        [FieldOffset(0x50)] public ushort AvgItemLv;
        [FieldOffset(0x52)] public ushort HomeWorld;
        [FieldOffset(0x54)] public ushort CurrentWorld;
        [FieldOffset(0x56)] public Language LeaderClientLanguage;
        [FieldOffset(0x57)] public Language LanguageFlags;
        [FieldOffset(0x58)] public byte TotalSlots;
        [FieldOffset(0x59)] public byte SlotsFilled;

        [FieldOffset(0x5B)] public JoinCondition JoinConditionFlags;
        [FieldOffset(0x5D)] public bool IsAlliance;
        [FieldOffset(0x5E)] public byte NumberOfParties;

        [FieldOffset(0x60), FixedSizeArray] internal FixedSizeArray48<ulong> _memberContentIds;
        [FieldOffset(0x1E0), FixedSizeArray] internal FixedSizeArray48<ulong> _slotFlags;
        [FieldOffset(0x360), FixedSizeArray] internal FixedSizeArray48<byte> _jobs;

        [FieldOffset(0x390), FixedSizeArray(isString: true)] internal FixedSizeArray32<byte> _leader;
        [FieldOffset(0x3B0), FixedSizeArray(isString: true)] internal FixedSizeArray192<byte> _comment;
    }

    [Flags]
    public enum DutyCategory : uint {
        None = 0,
        Roulette = 1 << 1,
        Dungeons = 1 << 2,
        GuildQuests = 1 << 3,
        Trials = 1 << 4,
        Raids = 1 << 5,
        HighEndDuty = 1 << 6,
        PvP = 1 << 7,
        GoldSaucer = 1 << 8,
        FATEs = 1 << 9,
        TreasureHunts = 1 << 10,
        TheHunt = 1 << 11,
        GatheringForays = 1 << 12,
        DeepDungeons = 1 << 13,
        FieldOperations = 1 << 14,
        VCDungeonFinder = 1 << 15
    }

    [Flags]
    public enum Objective : byte {
        None = 1 << 0,
        DutyCompletion = 1 << 1,
        Practice = 1 << 2,
        Loot = 1 << 3,
    }

    [Flags]
    public enum CompletionStatus : byte {
        None = 1 << 0,
        DutyComplete = 1 << 1,
        DutyIncomplete = 1 << 2,
        DutyCompleteWeeklyUnclaimed = 1 << 3,
    }

    [Flags]
    public enum DutyFinderSetting : byte {
        None = 0,
        UnrestrictedParty = 1,
        MinimumIL = 2,
        SilenceEcho = 4,
    }

    public enum LootRule : byte {
        Normal = 0,
        GreedOnly = 1,
        Lootmaster = 2,
    }

    [Flags]
    public enum Language : byte {
        Japanese = 1,
        English = 2,
        German = 4,
        French = 8,
    }

    [Flags]
    public enum JoinCondition : byte {
        None = 0,
        DataCenter = 1 << 0,
        Private = 1 << 1,
        AllianceRaid = 1 << 2,
        World = 1 << 3,
        // Unknown 1 << 4
        OnePlayerPerJob = 1 << 5,
    }
}
