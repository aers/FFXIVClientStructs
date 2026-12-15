using FFXIVClientStructs.FFXIV.Component.GUI;

namespace FFXIVClientStructs.FFXIV.Client.UI;

// Client::UI::AddonWorldTravelSelect
//   Component::GUI::AtkUnitBase
//     Component::GUI::AtkEventListener
[Addon("WorldTravelSelect")]
[GenerateInterop]
[Inherits<AtkUnitBase>]
[StructLayout(LayoutKind.Explicit, Size = 0x3A0)]
public unsafe partial struct AddonWorldTravelSelect {
    [FieldOffset(0x288)] public int TabCount;
    [FieldOffset(0x28C)] public int TabIndex;

    [FieldOffset(0x240)] private AtkComponentTreeList* UnkTreeList;
    
    [FieldOffset(0x2B0)] public AtkComponentDropDownList* DCSelectDropDown;
    [FieldOffset(0x2B8)] public AtkComponentButton* DCSelectPrevButton;
    [FieldOffset(0x2C0)] public AtkComponentButton* DCSelectNextButton;

    [FieldOffset(0x2E0)] public AtkComponentList* DCSelectList;
    [FieldOffset(0x2E8)] public AtkComponentList* WorldSelectList;

    [FieldOffset(0x308)] public AtkComponentScrollBar* HelpTextScrollBar;
    [FieldOffset(0x310)] public AtkResNode* HelpTextGroupNode;
    [FieldOffset(0x318)] public AtkCollisionNode* HelpTextCollisionNode;
    [FieldOffset(0x320)] public AtkTextNode* HelpTextNode;

    [MemberFunction("E8 ?? ?? ?? ?? 0F B6 C8 0F B6 C1")]
    public partial bool SetTab(int tab);
}
