using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

[Addon("_QTEMash")]
[GenerateInterop]
[Inherits<AddonQTEInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x268)]
public unsafe partial struct AddonQTEMash {
    [FieldOffset(0x240)] public AtkComponentButton* Button;
    [FieldOffset(0x248)] public AtkTextNode* TimerText;
    [FieldOffset(0x250)] public AtkComponentTextNineGrid* NineGrid;
    [FieldOffset(0x258)] public AtkComponentGaugeBar* ProgressBar;
    /// <summary>Half of the addon's scaled width, used to position the gauge fill.</summary>
    [FieldOffset(0x260)] public ushort BarWidth;
    /// <summary>Current mash count.</summary>
    [FieldOffset(0x262)] public ushort FillProgress;
    /// <summary>Required mash count; set from the QTE setup value at AtkValue+0x30.</summary>
    [FieldOffset(0x264)] public ushort FillMax;

    [MemberFunction("E8 ?? ?? ?? ?? 33 C9 E8 ?? ?? ?? ?? 33 D2 48 8B CF")]
    public partial void Complete();
}
