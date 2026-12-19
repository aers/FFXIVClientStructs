using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.LayoutEngine.Group;
using FFXIVClientStructs.FFXIV.Common.Math;

namespace FFXIVClientStructs.FFXIV.Client.LayoutEngine.Housing;

// Client::LayoutEngine::Housing::HousingLayoutController
/// <summary>
/// Manager for all things related to Layout Editing mode in housing.
/// </summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x240)]
public unsafe partial struct HousingLayoutController {
    [FieldOffset(0x0)] public LayoutMode LayoutMode;
    [FieldOffset(0x4)] public LayoutMode PreviousMode;
    [FieldOffset(0x8)] public FurnitureState FurnitureState;
    
    [FieldOffset(0x10)] public SharedGroupLayoutInstance* HoveredInstance;
    [FieldOffset(0x18)] public SharedGroupLayoutInstance* SelectedInstance;
    
    [FieldOffset(0x90)] private HousingLayoutController* Self;
    
    [FieldOffset(0xB0)] private Vector3 UnkB0;
    [FieldOffset(0xD0)] private Vector3 UnkD0;
    [FieldOffset(0xE0)] private Vector3 UnkE0;
    
    [FieldOffset(0x0F0)] private Transform Unk0F0;
    [FieldOffset(0x120)] public Transform SavedTransform;
    
    [FieldOffset(0x18A)] public bool UpdatePending;
    
    [FieldOffset(0x1A0)] public Vector2 MouseScreenPos; // Only updated while LayoutMode != None
    [FieldOffset(0x1B0)] private Vector2 Unk1B0;
    [FieldOffset(0x1C0)] private Vector2 Unk1C0;
    
    [FieldOffset(0x1E8)] public StdMap<Pointer<SharedGroupLayoutInstance>, Pointer<HousingObject>> FurnitureMap;

    [MemberFunction("E9 ?? ?? ?? ?? 48 83 C4 ?? 41 5C C3")]
    public partial void SnapFurniture(bool onlySnapDirtyFurniture);
}

public enum LayoutMode {
    None = 0,
    Moving = 1,
    Rotating = 2,
    Storing = 3,
    Placing = 4,
    Staining = 5,
    Removing = 6
}

public enum FurnitureState {
    None = 0,
    Hovered = 1,
    SoftSelected = 2,
    Active = 3
}
