namespace FFXIVClientStructs.FFXIV.Client.UI.Agent;

// Client::UI::Agent::AgentWorldTravel
//   Client::UI::Agent::AgentInterface
//     Component::GUI::AtkModuleInterface::AtkEventInterface
[Agent(AgentId.WorldTravel)]
[GenerateInterop]
[Inherits<AgentInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x170)]
public unsafe partial struct AgentWorldTravel {
    [FieldOffset(0x30)] private uint YesNo2Id;
    [FieldOffset(0x34)] private uint StatusAddonId; // WorldTravelFinderStatus
    [FieldOffset(0x38)] private uint ReadyAddonId; // WorldTravelFinderReady
    [FieldOffset(0x40)] public ushort* HomeWorldId;
    [FieldOffset(0x48)] private uint QueueTimer1; // only active during waiting
    [FieldOffset(0x4C)] public ushort DestinationWorldId;
    [FieldOffset(0x50)] public Utf8String CurrentWorldName;
    [FieldOffset(0xB8)] public Utf8String DestinationWorldName;
    [FieldOffset(0x120)] public bool IsInQueue;
    [FieldOffset(0x121)] public bool IsReady;
    [FieldOffset(0x124)] public uint QueueStartTime; // server time
    [FieldOffset(0x128)] public uint QueueElapsedSeconds;
    [FieldOffset(0x12C)] public uint QueuePosition; // the real number, regardless of if it says 'more than 50' or whatever
    [FieldOffset(0x130)] public uint QueueEstimatedWait; // real minutes. display clamps it to 5-30
    [FieldOffset(0x138)] private byte BetweenAreas; // Roughly corresponds to the BetweenAreas condition

    [MemberFunction("48 89 5C 24 ?? 48 89 74 24 ?? 57 48 83 EC ?? 48 8B F9 41 0F B7 F0 48 8B 49")]
    public partial void SetupWorldTravelInfo(ushort currentWorld, ushort targetWorld);

    [MemberFunction("40 53 48 83 EC 20 85 D2 44 89 81 ?? ?? ?? ?? B8 01 00 00 00")]
    public partial void SetQueueStatus(uint position, uint estimatedWait);
}
