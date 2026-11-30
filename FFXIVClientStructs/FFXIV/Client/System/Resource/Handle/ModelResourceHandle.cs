using FFXIVClientStructs.FFXIV.Common.Math;

namespace FFXIVClientStructs.FFXIV.Client.System.Resource.Handle;

// Client::System::Resource::Handle::ModelResourceHandle
//   Client::System::Resource::Handle::ResourceHandle
//     Client::System::Common::NonCopyable
// .mdl
[GenerateInterop]
[Inherits<ResourceHandle>]
[StructLayout(LayoutKind.Explicit, Size = 0x2A0)]
public unsafe partial struct ModelResourceHandle {

    [FieldOffset(0xC8)] public byte* ModelData; // StringTable, ModelHeader ...

    [FieldOffset(0x160)] public AxisAlignedBounds* AxisAlignedBounds;
    [FieldOffset(0x168)] public AxisAlignedBounds* TerrainBounds; // If null, AxisAlignedBounds is used instead
    [FieldOffset(0x170)] public AxisAlignedBounds* WaterBounds; // If null, AxisAlignedBounds is used instead
    [FieldOffset(0x178)] public AxisAlignedBounds* VerticalFogBounds;

    [FieldOffset(0x228)] public MaterialResourceHandle** MaterialResourceHandles;

    [FieldOffset(0x248)] public StdMap<CStringPointer, short> Attributes;
    [FieldOffset(0x268)] public StdMap<CStringPointer, short> Shapes;

    [MemberFunction("E8 ?? ?? ?? ?? 45 8B CE 48 89 44 24 ?? 41 B8 ?? ?? ?? ?? 48 8D 54 24")]
    public partial CStringPointer GetMaterialFileNameBySlot(uint slot);

    [MemberFunction("E8 ?? ?? ?? ?? F6 43 30 02")]
    public partial CStringPointer GetMaterialPathBySlot(uint slot);

    /// <summary>
    /// Synchronosly loads each of the materials and stores them in <see cref="MaterialResourceHandles"/>.
    /// </summary>
    /// <remarks>
    /// Not called when <see cref="Type"/> is <see cref="ResourceHandleType.HandleCategory.Chara"/>
    /// as character materials are loaded by the character itself.
    /// </remarks>
    /// <returns>Success or failure, with zero materials counting as a success.</returns>
    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 75 12 B0 F6")]
    public partial bool LoadMaterials();
}
