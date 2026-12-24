using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

[Addon("QTE")]
[GenerateInterop]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x2D8)]
public partial struct AddonQTE {
    [FieldOffset(0x238)] public AtkAddonControl AddonControl;

    /// <summary>
    /// QTE entries indexed by type: 1 = <c>_QTEButton</c>, 2 = <c>_QTEMash</c>,
    /// 3 = <c>_QTEKeep</c>, 5 = <c>_QTEKeepTime</c>.
    /// Each entry's +0x8 points to the corresponding sub-addon.
    /// </summary>
    [FieldOffset(0x298), FixedSizeArray] internal FixedSizeArray6<nint> _qteEntries;
    /// <summary>Current QTE type/index; 0 = none. Uses the same values as the array slots.</summary>
    [FieldOffset(0x2C8)] public uint CurrentQteIndex;
    /// <summary>1 = starting, 2 = wind-up/pre-input, 3 = active/input, 4 = finished.</summary>
    [FieldOffset(0x2CC)] public int Phase;
    /// <summary>Duration in seconds; 0x10000 means no timer.</summary>
    [FieldOffset(0x2D0)] public int Duration;
    /// <summary>Normalized timer: 0 to 1 during the wind-up, then 100 down to 0 during the input phase; freezes on completion.</summary>
    [FieldOffset(0x2D4)] public float Timer;
}
