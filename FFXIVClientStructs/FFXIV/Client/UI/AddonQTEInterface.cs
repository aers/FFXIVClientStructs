using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

[GenerateInterop(true)]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x240)]
public unsafe partial struct AddonQTEInterface {
    /// <summary>0 = idle, 1 = accepting inputs, 2 = success, 3 = result/timed state.</summary>
    [FieldOffset(0x238)] public uint State;
    /// <summary>Set from the QTE setup bool at AtkValue+0xD0; selects the normal or alternate timeline. Observed 1 in the type-3 result state.</summary>
    [FieldOffset(0x23C)] public byte TimelineVariant;
}
