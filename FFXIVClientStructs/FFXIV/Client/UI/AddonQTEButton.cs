using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

// Likely Client::UI::AddonQTEButton
//   Client::UI::AddonQTEInterface
//     Component::GUI::AtkUnitBase
// Vtable at 0x14225D290. The addon name is "_QTEButton"; its vtable and
// functions are not yet named in data.yml.
[Addon("_QTEButton")]
[GenerateInterop]
[Inherits<AddonQTEInterface>]
[StructLayout(LayoutKind.Explicit, Size = 0x268)]
public unsafe partial struct AddonQTEButton {
    [FieldOffset(0x240)] public AtkComponentButton* Button;
    [FieldOffset(0x248)] public AtkTextNode* Text;
}
