using System.Diagnostics.CodeAnalysis;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Common.Math;

namespace FFXIVClientStructs.FFXIV.Client.Game.GoldSaucer;

// Client::Game::GoldSaucer::VerminionDirector
//   Client::Game::Event::GoldSaucerDirector
//     Client::Game::Event::Director
//       Client::Game::Event::LuaEventHandler
//         Client::Game::Event::EventHandler
[GenerateInterop]
[Inherits<GoldSaucerDirector>]
[StructLayout(LayoutKind.Explicit, Size = 0x1370)]
public unsafe partial struct VerminionDirector {
    [FieldOffset(0x628)] public VerminionPhase Phase;
    [FieldOffset(0x62D)] private byte MinionStageId;
    [FieldOffset(0x62E)] public byte MinionRulesId;
    [FieldOffset(0x62F)] private bool IsLayoutReady;
    [FieldOffset(0x630)] private bool StructuresInitialized;
    /// <remarks> 0 or 1. Also written to <see cref="Character.CharacterData.Battalion"/>. </remarks>
    [FieldOffset(0x631)] public byte Side;

    [FieldOffset(0x65C)] private float SummonCooldown;

    [FieldOffset(0x664), FixedSizeArray] internal FixedSizeArray10<SummonQueueEntry> _summonQueue;
    [FieldOffset(0x6B4)] public byte SummonQueueCount;
    [FieldOffset(0x6B5)] private byte AffordableQueueCount; // how many of the queued type fit within cost cap
    [FieldOffset(0x6B6)] private byte NextQueueSequence;
    [FieldOffset(0x6B7)] public bool SummonPending;
    [FieldOffset(0x6B9)] public byte CostUsed; // 60 during pre-match, 240 during battle
    /// <remarks> For new summons. Runs opposite to the gate <see cref="Structures"/> (gate N is structure 2 - N). </remarks>
    [FieldOffset(0x6BA)] public byte SelectedGate;

    /// <remarks>
    /// 8 per side, indexed by <c>index + 8 * side</c>: 0-2 gates, 3-5 Arcana Stones, 6-7 Shield/Search Eye.<br/>
    /// </remarks>
    [FieldOffset(0x7F0), FixedSizeArray] internal FixedSizeArray16<Structure> _structures;

    [FieldOffset(0x1364)] private byte TutorialStep;

    [UnscopedRef] public ref Structure GetStructure(int side, int index) => ref Structures[index + 8 * side];

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x08)]
    public partial struct SummonQueueEntry {
        [FieldOffset(0x00)] private byte Sequence;
        [FieldOffset(0x01)] private byte Gate;
        [FieldOffset(0x04)] public uint CompanionId;
    }

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x30)]
    public partial struct Structure {
        [FieldOffset(0x00)] public bool IsAlive;
        [FieldOffset(0x04)] public uint EventObjLayoutId;
        [FieldOffset(0x08)] private uint SharedGroupLayoutId;
        [FieldOffset(0x0C)] public int Health; // 5k for stones, 1k everything else
        [FieldOffset(0x10)] public Vector3 Position;
    }
}

public enum VerminionPhase {
    None = 0,
    Briefing = 3, // summons are queued instead of spawned
    Start = 4, // queued summons spawn
    Battle = 5,
    Result = 6,
}
