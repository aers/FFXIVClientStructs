using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

[GenerateInterop(true)]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x240)]
public unsafe partial struct AddonQTEInterface {
    [FieldOffset(0x238)] public uint State; // 0 = idle? 1 = accepting inputs, 2 = success
    //[FieldOffset(0x23C)] public byte Unk23C; // something about timelines
}
