using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

// Client::UI::AddonBait
//   Component::GUI::AtkUnitBase
//     Component::GUI::AtkEventListener
[Addon("Bait")]
[GenerateInterop]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x418)]
public partial struct AddonBait {
    [FieldOffset(0x358)] public TabController TabController;
}
