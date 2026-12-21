using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

// Client::UI::AddonAOZContentResult
//   Component::GUI::AtkUnitBase
//     Component::GUI::AtkEventListener
[Addon("AOZContentResult")]
[GenerateInterop]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x2D0)]
public unsafe partial struct AddonAOZContentResult {
    [FieldOffset(0x238)] public AtkComponentList* BonusPointsList;
    [FieldOffset(0x240)] internal FixedSizeArray8<Pointer<AtkComponentBase>> _scoreDigits;
    [FieldOffset(0x2A8)] public AtkTextNode* TimeRemaining;
    [FieldOffset(0x2B0)] public AtkComponentButton* ExitButton;
}
