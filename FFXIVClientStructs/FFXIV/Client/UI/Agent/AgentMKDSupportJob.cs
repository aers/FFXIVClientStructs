namespace FFXIVClientStructs.FFXIV.Client.UI.Agent;

// Client::UI::Agent::AgentMKDSupportJob
//   Client::UI::Agent::AgentInterface
//     Component::GUI::AtkModuleInterface::AtkEventInterface
[Agent(AgentId.MKDSupportJob)]
[GenerateInterop]
[Inherits<AgentInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public unsafe partial struct AgentMKDSupportJob {
    [FieldOffset(0x28)] private uint SelectedAction;
    [FieldOffset(0x2C)] private uint SelectedActionIcon;
    [FieldOffset(0x30)] public MKDSupportJob CurrentJob;
    [FieldOffset(0x31)] public byte DefaultAction;
    [FieldOffset(0x32)] public byte ActionHiddenFlags;

    [MemberFunction("48 89 5C 24 ?? 48 89 6C 24 ?? 56 48 83 EC ?? 0F B6 D9")]
    public static partial void UpdateJobSettings(MKDSupportJob job, byte defaultAction, byte actionHiddenFlags);

    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 75 3F 48 8B 4F 08")]
    public static partial bool GetJobSettings(MKDSupportJob job, byte* outDefaultAction, byte* outActionHiddenFlags);
}

public enum MKDSupportJob : byte {
    Freelancer = 0,
    Knight = 1,
    Berserker = 2,
    Monk = 3,
    Ranger = 4,
    Samurai = 5,
    Bard = 6,
    Geomancer = 7,
    TimeMage = 8,
    Cannoneer = 9,
    Chemist = 10,
    Oracle = 11,
    Thief = 12,
    MysticKnight = 13,
    Gladiator = 14,
    Dancer = 15,
    Ninja = 16,
    WhiteMage = 17,
    BlackMage = 18,
    Dragoon = 19,
    Summoner = 20,
    BlueMage = 21,
    RedMage = 22,
    Necromancer = 23
}
