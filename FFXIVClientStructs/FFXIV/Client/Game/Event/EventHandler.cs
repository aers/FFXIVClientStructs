using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.UI.Arrays;
using FFXIVClientStructs.FFXIV.Common.Component.Excel;
using FFXIVClientStructs.FFXIV.Common.Lua;
using FFXIVClientStructs.FFXIV.Component.Text;

namespace FFXIVClientStructs.FFXIV.Client.Game.Event;

// Client::Game::Event::EventHandler
[GenerateInterop(isInherited: true)]
[VirtualTable("48 8D 05 ?? ?? ?? ?? ?? ?? ?? 8B DA 48 8B F9", 3, 275)]
[StructLayout(LayoutKind.Explicit, Size = 0x1B8)]
public unsafe partial struct EventHandler {
    [FieldOffset(0x08)] public StdSet<Pointer<GameObject>> EventObjects;
    [FieldOffset(0x18)] public EventSceneModule* EventSceneModule;
    [FieldOffset(0x20)] public EventHandlerInfo Info;
    [FieldOffset(0x5C)] public uint IconId;

    [FieldOffset(0x64)] public EventType EventType;
    [FieldOffset(0x68)] public uint EventParam;
    [FieldOffset(0x6C)] private byte EventUnk20; // EventState.Unk20
    [FieldOffset(0x70)] public GameObject* EventGameObject;
    [FieldOffset(0x78)] public short Scene; // OnScene%05u
    [FieldOffset(0x80)] public GameObject* SceneGameObject;
    [FieldOffset(0x88)] public SceneFlag SceneFlags;

    [FieldOffset(0x94)] public LuaStatus LuaStatus;
    [FieldOffset(0x98)] private ExcelSheetWaiter* UnkExcelSheetWaiter1;
    [FieldOffset(0xA0)] private ExcelSheet* UnkExcelSheet1;
    [FieldOffset(0xA8)] private ExcelSheetWaiter* UnkExcelSheetWaiter2;
    [FieldOffset(0xB0)] private ExcelSheet* UnkExcelSheet2;
    [FieldOffset(0xB8)] public ExcelSheetWaiter* CustomDefineSheetWaiter;
    [FieldOffset(0xC0)] public ExcelSheet* CustomDefineSheet;
    [FieldOffset(0xC8)] public Utf8String CustomDefineSheetName; // for example: warp/WarpInnGridania

    [FieldOffset(0x148)] public uint CustomDefineSheetRowCount;

    [FieldOffset(0x158)] private ExcelSheetWaiter* UnkExcelSheetWaiter4;
    [FieldOffset(0x160)] private ExcelSheet* UnkExcelSheet4; // TripleTriadCard, XBMBattleDetailAction

    [VirtualFunction(0)]
    public partial EventHandler* Dtor(byte freeFlags);

    [VirtualFunction(8)]
    public partial void ResetState(GameObject* sceneGameObject);

    [VirtualFunction(20)]
    public partial void ProcessEnterTerritory(ushort territoryTypeId);

    [VirtualFunction(25)]
    public partial void ProcessUIEvent(UIEventType type);

    [VirtualFunction(28)]
    public partial void EnterEvent(GameObject* sceneGameObject, byte eventState);

    [VirtualFunction(40)]
    public partial void ProcessYield(short scene, byte yieldId, int* intParams, byte intParamCount);

    /// <summary>
    /// Called when the client recieves a BattleTalk packet
    /// </summary>
    /// <param name="name">The speaker's name</param>
    /// <param name="textId">ID passed to GetInstanceContextText</param>
    /// <param name="duration">Number of milliseconds before the message disappears</param>
    /// <param name="style">Style of the message box</param>
    /// <param name="icon">Icon to display</param>
    /// <param name="intParams">Parameters for the text</param>
    /// <param name="intParamCount">Number of parameters</param>
    [VirtualFunction(43)]
    public partial void ProcessBattleTalk(Utf8String* name, uint textId, uint duration, uint style, uint icon, int* intParams, byte intParamCount);

    [VirtualFunction(52)]
    public partial bool ProcessEventSceneTask(uint taskId);

    [VirtualFunction(58)]
    public partial void EndEvent(bool a2, uint a3, uint exitReason);

    [VirtualFunction(59)]
    public partial void ProcessFormatStringCallback(bool success, Utf8String* str, ulong callbackParam);

    [VirtualFunction(60)]
    public partial void ProcessActionTimelineCallback(Character.Character* character, ushort actionTimelineId, ulong callbackParam);

    /// <summary>
    /// Called to dispatch a director update (see EventFramework.ProcessDirectorUpdate).
    /// </summary>
    /// <param name="parameters">Pointer to seven uints (category, arg1, arg2, arg3, arg4, arg5, arg6).</param>    [VirtualFunction(61)]
    [VirtualFunction(61)]
    public partial void ProcessDirectorUpdate(uint* parameters);

    /// <summary>
    /// Implemented by certain EventHandlers (e.g. GoldSaucerArcadeMachineEventHandler) so they can handle the director update instead.
    /// </summary>
    [VirtualFunction(62)]
    public partial void ProcessEventSpecificDirectorUpdate(uint category, uint arg1, uint arg2, uint arg3, uint arg4);

    [VirtualFunction(70)]
    public partial void CancelByPlayerMovement(bool a2, bool a3);

    [VirtualFunction(89)]
    public partial void HandleStartOrEndCommand(uint command);

    [VirtualFunction(90)]
    public partial void HandleMenuResult(int selectedOption, int menuType);

    // [VirtualFunction(76)]
    // public partial void ProcessListenItemCallback(?);

    [VirtualFunction(159)]
    public partial void CancelInteraction();

    [VirtualFunction(205)]
    public partial void GetTitle(Utf8String* outTitle);

    [VirtualFunction(207)]
    public partial EventId GetEventId();

    [VirtualFunction(209)]
    public partial uint GetNameplateIconForObject(GameObject* gameObject);

    /// <summary> If the GameObject from the EventHandler's perspective should be active. For example, this can control whether GimmickRects are active. </summary>
    [VirtualFunction(213)]
    public partial bool IsActive(GameObject* gameObject);

    /// <summary> Sets the TargetableStatus update flag for every GameObject this EventHandler owns. </summary>
    [VirtualFunction(217)]
    public partial void UpdateTargetableStatus();

    [VirtualFunction(250)]
    public partial bool ShouldDismissOrnament();

    /// <summary>Changes the currently playing timelines based on the difference between oldSharedTimelineState and newSharedTimelineState.</summary>
    /// <param name="gameObject">The game object to update.</param>
    /// <param name="oldSharedTimelineState">The new SharedTimelineState value.</param>
    /// <param name="newSharedTimelineState">The old SharedTimelineState value.</param>
    /// <param name="timelineIndices">Seems to modify newSharedTimelineState in in some EventHandlers.</param>
    [VirtualFunction(253)]
    public partial void UpdateSharedTimelineState(GameObject* gameObject, ushort oldSharedTimelineState, ushort newSharedTimelineState, ulong timelineIndices);

    /// <summary>Changes the currently playing timelines based on a bitmask.</summary>
    /// <param name="gameObject">The game object to update.</param>
    /// <param name="sharedTimelineState">The new SharedTimelineState value.</param>
    /// <param name="bitmask">The new timeline bitmask.</param>
    /// <param name="unused">Unused and can be left empty.</param>
    [VirtualFunction(254)]
    public partial void UpdateTimelinesByBitmask(GameObject* gameObject, uint sharedTimelineState, uint bitmask, ulong unused);

    [VirtualFunction(258)]
    public partial void GetDescription(Utf8String* outDescription);

    [VirtualFunction(259)]
    public partial void GetReliefText(Utf8String* outReliefText);

    [VirtualFunction(260)]
    public partial int GetTimeRemaining(int currentTimestamp);

    [VirtualFunction(261)]
    public partial bool HasTimer();

    [VirtualFunction(263)]
    public partial uint GetEventItemId();

    [VirtualFunction(266)]
    public partial StdVector<DirectorTodo>* GetDirectorTodos();

    [VirtualFunction(267)]
    public partial StdVector<MassivePcContentTodo>* GetMassivePcContentTodos(int setIndex);

    [VirtualFunction(270)]
    public partial int GetRecommendedLevel();

    [MemberFunction("48 89 5C 24 ?? 57 48 83 EC ?? 41 0F B6 C0 41 8B F9")]
    public partial void DispatchEvent(GameObject* gameObject, EventType eventType, uint eventParam);

    [MemberFunction("48 83 EC ?? 49 8B C1 4C 8D 49")]
    public partial bool QueueFormatStringCallback(Utf8String* str, StdDeque<TextParameter>* parameters, ulong callbackParam);

    [MemberFunction("E8 ?? ?? ?? ?? 8B 4D ?? 8B C1")]
    public partial bool QueueActionTimelineCallback(Character.Character* character, ushort actionTimelineId, ulong callbackParam);

    [MemberFunction("E8 ?? ?? ?? ?? 40 88 AB 83 20 00 00 EB")]
    public partial void SendEventCommand(int command, int param1 = 0, int param2 = 0);
}

[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public struct EventHandlerInfo {
    [FieldOffset(0x00)] public EventId EventId;
    [FieldOffset(0x04)] public byte Flags;
    [FieldOffset(0x08)] public FormatStringCallback FormatStringCallback; // FormatStringCallback<EventHandler>
    [FieldOffset(0x18)] public ActionTimelineCallback ActionTimelineCallback; // ActionTimelineCallback<EventHandler>
    [FieldOffset(0x28)] public ListenItemCallback ListenItemCallback; // ListenItemCallback<EventHandler>
}

[StructLayout(LayoutKind.Explicit, Size = 0x160)]
public struct DirectorTodo {
    [FieldOffset(0x00)] public bool Enabled;

    [FieldOffset(0x04)] public TodoType Type;
    [FieldOffset(0x08)] public Utf8String Text;
    [FieldOffset(0x70)] public bool Complete;
    [FieldOffset(0x71)] public bool CheckOnCompletion; // also grays out the line

    /// <remarks> Unix timestamp. </remarks>
    [FieldOffset(0x78), CExporterIgnore] public long StartTimestamp;
    [FieldOffset(0x78), CExporterIgnore] public TodoJoinButtonType JoinButtonType;
    [FieldOffset(0x78)] public int CurrentCount;
    [FieldOffset(0x78), CExporterIgnore] public int CurrentPercentage;
    [FieldOffset(0x78), CExporterIgnore] public int IconId;
    [FieldOffset(0x7C), CExporterIgnore] public TodoBarColor BarColor;
    [FieldOffset(0x7C)] public int NeededCount;
    [FieldOffset(0x7C), CExporterIgnore] public int NeededPercentage;
    /// <remarks> Unix timestamp. </remarks>
    [FieldOffset(0x80)] public long EndTimestamp;
    /// <remarks> In seconds. </remarks>
    [FieldOffset(0x88)] public long Duration;
    [FieldOffset(0x88), CExporterIgnore] public uint MapRowId; // unsure where this is used that way
}

[StructLayout(LayoutKind.Explicit, Size = 0x168)]
public struct MassivePcContentTodo {
    [FieldOffset(0x00)] public bool Enabled;

    [FieldOffset(0x04)] public TodoType Type;
    [FieldOffset(0x08)] public Utf8String Text;
    [FieldOffset(0x70)] public bool Complete;
    [FieldOffset(0x71)] public bool CheckOnCompletion; // also grays out the line

    /// <remarks> Unix timestamp. </remarks>
    [FieldOffset(0x78), CExporterIgnore] public long StartTimestamp;
    [FieldOffset(0x78), CExporterIgnore] public TodoJoinButtonType JoinButtonType;
    [FieldOffset(0x78)] public int CurrentCount;
    [FieldOffset(0x78), CExporterIgnore] public int CurrentPercentage;
    [FieldOffset(0x78), CExporterIgnore] public int IconId;
    [FieldOffset(0x7C), CExporterIgnore] public TodoBarColor BarColor;
    [FieldOffset(0x7C)] public int NeededCount;
    [FieldOffset(0x7C), CExporterIgnore] public int NeededPercentage;
    /// <remarks> Unix timestamp. </remarks>
    [FieldOffset(0x80)] public long EndTimestamp;
    /// <remarks> In seconds. </remarks>
    [FieldOffset(0x88)] public long Duration;

    [FieldOffset(0x160)] private ulong Unk160;
}

/// <remarks>
/// Director only supports types up to 11.<br/>
/// FateDirector only supports types 0-6 and 11.<br/>
/// MassivePcContentDirector supports all 16 types.<br/>
/// DynamicEvent supports types 1, 5, 6, 8.<br/>
/// QuestTodoList supports ??.<br/>
/// <br/>
/// See also <see cref="ToDoListNumberArray.ObjectiveType"/> (same thing, different values).
/// </remarks>
public enum TodoType {
    /// <summary>
    /// Text.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete
    /// </summary>
    Text = 0, // ObjectiveType 0

    /// <summary>
    /// Text with current/needed count and a progress bar.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete<br/>
    /// - CheckOnCompletion<br/>
    /// - CurrentCount<br/>
    /// - NeededCount<br/>
    /// <br/>
    /// Formatted with Addon#1146 (lnum1 = CurrentCount, lnum2 = NeededCount, lstr3 = Text).<br/>
    /// </summary>
    FractionBar = 1, // ObjectiveType 4, in Lua "TODO_TYPE_FRACTION_BAR"

    /// <summary>
    /// Text with count.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete<br/>
    /// - CurrentCount<br/>
    /// <br/>
    /// Formatted with Addon#1147 (lnum1 = CurrentCount, lnum2 = 0, lstr3 = Text).
    /// </summary>
    Number = 2, // ObjectiveType 1, in Lua "TODO_TYPE_NUMBER"

    /// <summary>
    /// Text and a progress bar.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete<br/>
    /// - CurrentPercentage
    /// </summary>
    Bar = 3, // ObjectiveType 3, in Lua "TODO_TYPE_BAR"

    /// <summary>
    /// Text and timer.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete<br/>
    /// - EndTimestamp<br/>
    /// <br/>
    /// Formatted with Addon#33 (via RaptureTextModule.FormatSecondsRemaining).
    /// </summary>
    TimeRemaining = 4, // ObjectiveType 5, in Lua "TODO_TYPE_TIME_REMAINING"

    /// <summary>
    /// Progress Bar.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - CurrentPercentage<br/>
    /// - NeededPercentage<br/>
    /// <br/>
    /// When current value &lt;= minimum value, then the progress bar is red, otherwise yellow.
    /// </summary>
    LargeBar = 5, // ObjectiveType 9, in Lua "TODO_TYPE_LARGE_BAR"

    /// <summary>
    /// Text with current/needed count.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete<br/>
    /// - CheckOnCompletion<br/>
    /// - CurrentCount<br/>
    /// - NeededCount<br/>
    /// <br/>
    /// Formatted with Addon#1146 (lnum1 = CurrentCount, lnum2 = NeededCount, lstr3 = Text).
    /// </summary>
    Fraction = 6, // ObjectiveType 2, in Lua "TODO_TYPE_FRACTION"

    /// <summary>
    /// Colorable Progress Bar.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - CurrentPercentage<br/>
    /// - BarColor<br/>
    /// </summary>
    ColorableBar = 7, // ObjectiveType 10

    /// <summary>
    /// Large gray text.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text
    /// </summary>
    LargeGrayText = 8, // ObjectiveType 6

    /// <summary>
    /// Large gray text with count.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - CurrentCount<br/>
    /// <br/>
    /// Formatted with Addon#1147 (lnum1 = CurrentCount, lnum2 = 0, lstr3 = Text).
    /// </summary>
    LargeGrayNumber = 9, // ObjectiveType 7

    /// <summary>
    /// Large gray text with current/needed count.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - CurrentCount<br/>
    /// - NeededCount<br/>
    /// <br/>
    /// Formatted with Addon#1146 (lnum1 = CurrentCount, lnum2 = NeededCount, lstr3 = Text).
    /// </summary>
    LargeGrayFraction = 10, // ObjectiveType 8

    /// <summary>
    /// Text with long progress bar.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - Complete<br/>
    /// - CurrentPercentage
    /// </summary>
    LongBar = 11, // ObjectiveType 15

    /// <summary>
    /// Quest title.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text<br/>
    /// - IconId
    /// </summary>
    QuestTitle = 12, // ObjectiveType 11

    /// <summary>
    /// Large timer.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text (not really. needs lots of spaces after if used)<br/>
    /// - EndTimestamp<br/>
    /// - Duration
    /// </summary>
    LargeTimeRemaining = 13, // ObjectiveType 13

    /// <summary>
    /// Large blue text.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - Text
    /// </summary>
    LargeBlueText = 14, // ObjectiveType 12

    /// <summary>
    /// Join button.<br/>
    /// <br/>
    /// Available settings:<br/>
    /// - JoinButtonType
    /// </summary>
    JoinButton = 15, // ObjectiveType 14
}

public enum TodoBarColor {
    Blue = 0,
    Red = 1,
    Yellow = 2,
    White = 3,
    Green = 4
}

public enum TodoJoinButtonType : byte {
    Joinable = 0,
    Joined = 1,
}

[StructLayout(LayoutKind.Explicit, Size = 0x04)]
public struct EventId : IEquatable<EventId>, IComparable<EventId> {
    [FieldOffset(0x00), CExporterIgnore] public uint Id;
    [FieldOffset(0x00)] public ushort EntryId;
    [FieldOffset(0x02)] public EventHandlerContent ContentId;
    public static implicit operator uint(EventId id) => id.Id;
    public static implicit operator EventId(uint id) => new() { Id = id };

    public bool Equals(EventId other) => Id == other.Id;
    public override bool Equals(object? obj) => obj is EventId other && Equals(other);
    public override int GetHashCode() => Id.GetHashCode();
    public static bool operator ==(EventId left, EventId right) => left.Id == right.Id;
    public static bool operator !=(EventId left, EventId right) => left.Id != right.Id;
    public int CompareTo(EventId other) => Id.CompareTo(other);
}

public enum EventHandlerContent : ushort {
    /// <remarks> See Quest sheet. </remarks>
    Quest = 0x0001,
    /// <remarks> See Warp sheet. </remarks>
    Warp = 0x0002,
    GatheringPoint = 0x0003,
    /// <remarks> See GilShop sheet. </remarks>
    Shop = 0x0004,
    Aetheryte = 0x0005,
    /// <remarks> See GuildleveAssignment sheet. </remarks>
    GuildLeveAssignment = 0x0006,
    /// <remarks> See DefaultTalk sheet. </remarks>
    DefaultTalk = 0x0009,
    Craft = 0x000A,
    /// <remarks> See CustomTalk sheet. </remarks>
    CustomTalk = 0x000B,
    CompanyLeveOfficer = 0x000C,
    /// <remarks> See ArrayEventHandler sheet. </remarks>
    Array = 0x000D,
    /// <remarks> See CraftLeve sheet. </remarks>
    CraftLeveClient = 0x000E,
    GimmickAccessor = 0x000F,
    GimmickBill = 0x0010,
    GimmickRect = 0x0011,
    /// <remarks> See ChocoboTaxiStand sheet. </remarks>
    ChocoboTaxiStand = 0x0012,
    /// <remarks> See Opening sheet. </remarks>
    Opening = 0x0013,
    ExitRange = 0x0014,
    Fishing = 0x0015,
    /// <remarks> See GCShop sheet. </remarks>
    GrandCompanyShop = 0x0016,
    /// <remarks> See GuildOrderGuide sheet. </remarks>
    GuildOrderGuide = 0x0017,
    /// <remarks> See GuildOrderOfficer sheet. </remarks>
    GuildOrderOfficer = 0x0018,
    /// <remarks> See ContentNpc sheet. </remarks>
    ContentNpc = 0x0019,
    /// <remarks> See Story sheet. </remarks>
    Story = 0x001A,
    /// <remarks> See SpecialShop sheet. </remarks>
    SpecialShop = 0x001B,
    DeepDungeon = 0x001C,
    /// <remarks> See InstanceContentGuide sheet. </remarks>
    InstanceContentGuide = 0x001D,
    /// <remarks> See HousingAethernet sheet. </remarks>
    HousingAethernet = 0x001E,
    /// <remarks> See SwitchTalk sheet. </remarks>
    SwitchTalk = 0x001F,
    MobHunt = 0x0020,
    /// <remarks> See Adventure sheet. </remarks>
    Adventure = 0x0021,
    DailyQuestSupply = 0x0022,
    /// <remarks> See TripleTriad sheet. </remarks>
    TripleTriad = 0x0023,
    /// <remarks> See GoldSaucerArcadeMachine sheet. </remarks>
    GoldSaucerArcadeMachine = 0x0024,
    /// <remarks> Used in Mini Cactpot. </remarks>
    LotteryDaily = 0x0025,
    /// <remarks> Used in Jumbo Cactpot. </remarks>
    LotteryWeekly = 0x0026,
    RaceChocoboRegistrar = 0x0027,
    /// <remarks> Q'nabyano (responding with GoldSaucerTalk#162) and Reymanaud (responding with GoldSaucerTalk#161) use this. </remarks>
    GoldSaucerTalk = 0x0029,
    /// <remarks> See FccShop sheet. </remarks>
    FreeCompanyCreditShop = 0x002A,
    /// <remarks> See AetherCurrent sheet. </remarks>
    AetherCurrent = 0x002B,
    /// <remarks> See ContentEntry sheet. </remarks>
    ContentEntry = 0x002C,
    /// <remarks> Used for Verminion Tables and Tournament Recordkeeper. </remarks>
    Verminion = 0x002D,
    SkyIslandEntrance = 0x002E,
    /// <remarks> Used for Stone, Sky, Sea. See DpsChallengeOfficer sheet. </remarks>
    DpsChallengeOfficer = 0x002F,
    BeginnerTrainingOfficer = 0x0030,
    RetainerBuyback = 0x0031,
    /// <remarks> See TopicSelect sheet. </remarks>
    TopicSelect = 0x0032,
    /// <remarks> See LotteryExchangeShop sheet. </remarks>
    LotteryExchangeShop = 0x0034,
    /// <remarks> See DisposalShop sheet. </remarks>
    DisposalShop = 0x0035,
    /// <remarks> Checks quest completion before handling something, for example opening the Scrip Exchange. See PreHandler sheet. </remarks>
    PreHandler = 0x0036,
    /// <remarks> See Description sheet. </remarks>
    Description = 0x0037,
    /// <remarks> Used for Ishgardian Restoration (Firmament / Heavensward Development?!) </remarks>
    HwdDev = 0x0038,
    /// <remarks> Used for Desynthesis (0x390000), Materia Extraction (0x390001), Aetherial Reduction (0x390002). </remarks>
    Materialize = 0x0039,
    /// <remarks> See InclusionShop sheet. </remarks>
    InclusionShop = 0x003A,
    /// <remarks> See CollectablesShop sheet. </remarks>
    CollectablesShop = 0x003B,
    /// <remarks> Used for Island Sanctuary Pasture. </remarks>
    MJIPasture = 0x003C,
    /// <remarks> Used for Argos in Mare Lamentorum. See EventPathMove sheet. </remarks>
    EventPathMove = 0x003D,
    /// <remarks> Used for Island Sanctuary Cropland. See ReactionEventObject sheet. </remarks>
    ReactionEvent = 0x003E,
    /// <remarks> Used for the teleporters in Solution None. See EventGimmickPathMove sheet. </remarks>
    EventGimmickPathMove = 0x0040,
    /// <remarks> See EventMountGimmickPathMove sheet. </remarks>
    EventMountGimmickPathMove = 0x0041,

    BattleLeveDirector = 0x8001,
    GatheringLeveDirector = 0x8002,
    InstanceContentDirector = 0x8003,
    PublicContentDirector = 0x8004,
    QuestBattleDirector = 0x8006,
    CompanyLeveDirector = 0x8007,
    TreasureHuntDirector = 0x8009,
    GoldSaucerDirector = 0x800A,
    CompanyCraftDirector = 0x800B,
    SkyIslandDirector = 0x800C, // used in early phases of the Diadem
    DpsChallengeDirector = 0x800D,
    MassivePcContentDirector = 0x800E,
    FateDirector = 0x801A
}

public enum MaterializeEntryId : ushort {
    Desynth = 0x0000,
    Retrieve = 0x0001, // Materia Retrieval
    Purify = 0x0002, // Aetherial Reduction
}

// Taken from EventHandler lua definitions
[Flags]
public enum SceneFlag : ulong {
    None = 0,

    NoDefaultCamera = 1UL << 0,
    FadeOut = 1UL << 1,
    InvisENpc = 1UL << 2,
    InvisEObj = 1UL << 3,
    InvisBnpc = 1UL << 4,
    InvisOtherPc = 1UL << 5,
    InvisPartyPc = 1UL << 6,
    InvisGatheringPoint = 1UL << 7,
    InvisAetheryte = 1UL << 8,
    InvisTreasure = 1UL << 9,
    ConditionCutscene = 1UL << 10,
    HideUi = 1UL << 11,
    AutoLocCamera = 1UL << 12,
    HideHotbar = 1UL << 13,
    Invincible = 1UL << 14,
    SilentEnterTerriEnv = 1UL << 15,
    SilentEnterTerriBgm = 1UL << 16,
    SilentEnterTerriSe = 1UL << 17,

    DisableSkip = 1UL << 19,

    HideFestival = 1UL << 21,
    DisableStealth = 1UL << 22,
    RollbackHideUi = 1UL << 23,
    LockHud = 1UL << 24,
    LockHotbar = 1UL << 25,
    DisableCancelEmote = 1UL << 26,
    InvisAoe = 1UL << 27,
    InvisPartyBuddy = 1UL << 28,
    InvisAlliancePc = 1UL << 29,
    InvisAllianceBuddy = 1UL << 30,
    InvisCompanion = 1UL << 31,
    InvisWeapon = 1UL << 32,
    FixStandObject = 1UL << 33,
    FadeOutAfterEmote = 1UL << 34,

    InvisHObj = 1UL << 36,

    SilentEnterTerriAll = SilentEnterTerriEnv | SilentEnterTerriBgm | SilentEnterTerriSe,

    // Does not contain InvisWeapon!
    InvisAll = InvisENpc
        | InvisEObj
        | InvisBnpc
        | InvisOtherPc
        | InvisPartyPc
        | InvisGatheringPoint
        | InvisAetheryte
        | InvisTreasure
        | InvisAoe
        | InvisPartyBuddy
        | InvisAlliancePc
        | InvisAllianceBuddy
        | InvisCompanion,

    SetBase = NoDefaultCamera
        | FadeOut
        | InvisEObj
        | InvisBnpc
        | InvisOtherPc
        | InvisPartyPc
        | InvisGatheringPoint
        | InvisTreasure
        | ConditionCutscene
        | HideUi
        | DisableStealth
        | InvisAoe
        | InvisPartyBuddy
        | InvisAlliancePc
        | InvisAllianceBuddy
        | InvisCompanion,

    SetEObjBase = SetBase & ~InvisEObj,
    SetInvisBase = SetBase | InvisAll,
}

public enum EventType : byte {
    EnterTerritory = 15, // EventParam: TerritoryType Id
    UIEvent = 21, // EventParam: UIEventType
}

public enum UIEventType {
    TitleDeedHouseShop = 1, // UI_EVENT_TITLE_DEED_HOUSE_SHOP
    GroupPose = 2, // UI_EVENT_GROUP_POSE
    IdleCamera = 3, // UI_EVENT_IDLE_CAMERA
}
