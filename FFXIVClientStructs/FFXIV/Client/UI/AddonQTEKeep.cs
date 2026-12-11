using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

[Addon("_QTEKeep")]
[GenerateInterop(true)]
[Inherits<AddonQTEInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x278)]
public unsafe partial struct AddonQTEKeep {
    [FieldOffset(0x240)] public AtkComponentButton* Button;
    [FieldOffset(0x248)] public AtkTextNode* ProgressText;
    [FieldOffset(0x250)] public AtkComponentTextNineGrid* NineGrid;
    [FieldOffset(0x258)] public AtkComponentGaugeBar* Bar;

    /// <summary>Half of the addon's scaled width, used to position the gauge fill.</summary>
    [FieldOffset(0x260)] public ushort BarWidth;
    /// <summary>Setup-derived divisor from QTE sheet Unknown8 * 0.1; 3.0 in both the Will of Defiance and Pool of Tribute QTEs.</summary>
    [FieldOffset(0x264)] public float ProgressScale;
    /// <summary>0-100 keep-up gauge; drains over time and is replenished by input. Keep it above 0 until the timer ends.</summary>
    [FieldOffset(0x268)] public float Progress;
    /// <summary>Setup-derived multiplier from QTE sheet Unknown9 * 0.1; 0.30 in both observed QTEs.</summary>
    [FieldOffset(0x26C)] public float ProgressRate;
    /// <summary>Set to 30.0 when the type-3 result/timed state begins (State 3, TimelineVariant 1) and counts down; observed 29.92 in The Pool of Tribute. Not the main QTE timer.</summary>
    [FieldOffset(0x270)] public float AuxiliaryTimer;
    /// <summary>3 = <c>_QTEKeep</c>, 5 = <c>_QTEKeepTime</c>; passed back in the result callback.</summary>
    [FieldOffset(0x274)] public int Mode;
}

// The constructor sets AddonQTEKeep.Mode to 5; its vfunc 81 adds to
// AddonQTEKeep.Progress using ProgressRate and ProgressScale.
[Addon("_QTEKeepTime")]
[GenerateInterop]
[Inherits<AddonQTEKeep>]
[StructLayout(LayoutKind.Explicit, Size = 0x278)]
public partial struct AddonQTEKeepTime;
