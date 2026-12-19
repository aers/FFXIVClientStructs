using FFXIVClientStructs.FFXIV.Client.Graphics;
using FFXIVClientStructs.FFXIV.Client.LayoutEngine.Node;
using FFXIVClientStructs.FFXIV.Client.System.Resource;
using FFXIVClientStructs.FFXIV.Client.System.Resource.Handle;
using FFXIVClientStructs.FFXIV.Client.System.Scheduler.Instance;

namespace FFXIVClientStructs.FFXIV.Client.LayoutEngine.Group;

// Client::LayoutEngine::Group::SharedGroupLayoutInstance
//   Client::LayoutEngine::ILayoutInstance
//   Client::System::Resource::ResourceEventListener
/// <summary>
/// A set of instances used together. Can be nested up to 4 levels deep.
/// Each prefab is a scene, however it has some limitations (only single embedded layer group with a single layer is supported).
/// </summary>
[GenerateInterop]
[Inherits<ILayoutInstance>, Inherits<ResourceEventListener>]
[StructLayout(LayoutKind.Explicit, Size = 0x1A0)]
public unsafe partial struct SharedGroupLayoutInstance {
    /// <summary>
    /// The number of stains available for objects (housing items).
    /// </summary>
    public const byte ObjectStainCount = 0xC9;

    [FieldOffset(0x038)] public ResourceHandle* ResourceHandle; // TODO: use SharedGroupResourceHandle*
    [FieldOffset(0x040)] public LayoutSharedGroupObject* TimelineObject;
    [FieldOffset(0x050)] public Transform Transform;
    [FieldOffset(0x080)] public ChildNodeContainer Instances;
    // [FieldOffset(0x0A8)] public ChildNodeContainer uA8;

    [FieldOffset(0xD0)] public TimeLineContainer TimeLineContainer;

    /// <summary>
    /// Contains stain state, among other things, for supported shared group layouts.
    /// </summary>
    /// <remarks>
    /// Support for staining is based on a hardcoded path check like so:
    /// <code>strstr(path, "/hou/") || strstr(path, "/ind/") || strstr(path, "/mji/") || strstr(path, "/pvp_xx/") &amp;&amp; strstr(path, "cst")</code>
    /// </remarks>
    [FieldOffset(0xF8)] public SharedGroupStainInfo* StainInfo;

    // [FieldOffset(0x108)] public ILayoutInstance* ExtraTimelineInstance; // not sure of purpose
    [FieldOffset(0x110)] public SGActionController* ActionController1;
    [FieldOffset(0x118)] public SGActionController* ActionController2;

    [FieldOffset(0x120)] public uint PrefabFlags1; // 0x1 = load started; 0x3 = load failed or contents added; 0x4 = failed to add contents
    [FieldOffset(0x12C)] public uint PrefabFlags2; // 0x8 = colliders active

    /// <remarks>Used by EventObjAnimation ActorControl packet, it's some kind of simple lookup table.</remarks>
    [FieldOffset(0x154), FixedSizeArray] internal FixedSizeArray16<byte> _timelineIndices;

    /// <remarks> Set in PlayAnimation, it's an index into TimelineIndices.</remarks>
    [FieldOffset(0x16D)] public byte PlayingTimelineIndex;

    [MemberFunction("E8 ?? ?? ?? ?? 41 FF C7 4D 8D 76 ?? 44 3B 7B")]
    public partial bool InitAnimationHandlers(void* fileData);

    [MemberFunction("E8 ?? ?? ?? ?? 0F BE 8F ?? ?? ?? ?? 83 E9 01")]
    public partial void InitTimelines(void* fileData);

    /// <summary>
    /// Takes the stain selection in <see cref="StainInfo"/> and recursively applies it to the child layout instances.
    /// </summary>
    [MemberFunction("E8 ?? ?? ?? ?? 44 8B 46 0C 48 8B CE")]
    public partial void ReapplyStain();

    /// <summary>
    /// Looks up the sRGB color for the object stain choice at the given index.
    /// </summary>
    /// <remarks>
    /// Index zero is a sentinel representing leaving the default stain, and will return empty black.
    /// </remarks>
    /// <param name="stainIndex">The object stain index to look up the color of.</param>
    /// <returns>The sRGB color for the given object stain.</returns>
    [MemberFunction("33 C0 81 F9 ?? ?? ?? ?? 0F 42 C1")]
    public static partial ByteColor* GetObjectStainColorByIndex(byte stainIndex);

    /// <summary> Checks if this timeline is currently playing. </summary>
    /// <summary> Stops this timeline's playback. </summary>
    [MemberFunction("E8 ?? ?? ?? ?? 85 EF 74 ?? 84 C0")]
    public partial bool IsTimelinePlaying(uint index);

    /// <summary> Stops this timeline's playback. </summary>
    /// <param name="index">Index into TimelineIndices.</param>
    [MemberFunction("E8 ?? ?? ?? ?? EB ?? 41 80 F9")]
    public partial bool StopTimeline(uint index);

    /// <summary> Start playing this timeline. </summary>
    /// <param name="index">Index into TimelineIndices.</param>
    /// <param name="a1"></param>
    [MemberFunction("E8 ?? ?? ?? ?? 0F B6 B6")]
    public partial bool PlayTimeline(uint index, uint a1);

    /// <summary> Checks if the timeline index is in range, and actually backed by something. </summary>
    /// <param name="index">Index into TimelineIndices.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 74 ?? 3B FD")]
    public partial bool IsTimelineIndexValid(uint index);

    /// <summary>
    /// Tries to apply a decoration, in this case being wallpapers, paintings, fish prints, or even plants.
    /// </summary>
    /// <param name="slot">The child slot to load the decoration, usually zero unless this is for farmland</param>
    /// <param name="key">The model key to load, this is found via VaseFlower (a bit of a misnomer), or GardeningSeed sheets</param>
    [MemberFunction("E8 ?? ?? ?? ?? 8B D7 45 33 C9")]
    public partial bool TryApplyDecoration(long slot, ushort key);

    /// <summary>
    /// Tries to apply a variant to a loaded decoration such as flowers or plants.
    /// </summary>
    /// <param name="slot">Child slot 0-8</param>
    /// <param name="growthStage">The stage of growth, from 1-4</param>
    /// <param name="variant">The variant to load, 0-8 for flower colors.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 41 0F B6 47 ?? 0F AB F8")]
    public partial bool TryApplyDecorationVariant(uint slot, ushort growthStage, ushort variant);

    /// <summary>
    /// Tries to load aquarium data
    /// </summary>
    /// <param name="slot">0 = Water Type (AquariumWater sheet), 1 = Accessory, 2-5 = Fish (AquariumFish sheet)</param>
    /// <param name="key">The model key to load</param>
    /// <param name="size">Typically the size of the aquarium, but for fish it seems to depend on their size.</param>
    [MemberFunction("E8 ?? ?? ?? ?? EB ?? E8 ?? ?? ?? ?? 8B D7")]
    public partial bool TryApplyAquariumDecoration(uint slot, ushort key, ushort size);

    /// <summary>
    /// Attempts to set the stain on the models in this group.
    /// </summary>
    /// <param name="stainIndex">
    /// The stain index into the table of object stains provided by
    /// <see cref="GetObjectStainColorByIndex(byte)"/>. Zero indicates that the default stain
    /// should be applied, if any.
    /// </param>
    /// <returns>
    /// True if the stain was applied, or false if the object does not support staining or
    /// the given index was out of range (see <see cref="ObjectStainCount"/>).
    /// </returns>
    public bool TryApplyStain(byte stainIndex) {
        if (StainInfo == null || stainIndex >= ObjectStainCount)
            return false;

        StainInfo->ChosenStainIndex = stainIndex;
        StainInfo->Flags |= SharedGroupStainFlags.StainModified;
        ReapplyStain();
        return true;
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0xE0)]
public partial struct SharedGroupStainInfo {
    /// <summary> Matches the column in HousingFurniture / HousingYardObject. Used by snapping functions to determine how to snap. </summary>
    [FieldOffset(0x00)] public HousingItemCategory HousingItemCategory;
    
    /// <summary>
    /// The stain to use if <see cref="ChosenStainIndex"/> is zero.
    /// </summary>
    [FieldOffset(0x01)] public byte DefaultStainIndex;

    [FieldOffset(0x03)] public SharedGroupSnapFlags SnapFlags;

    /// <summary>
    /// The stain that has been specified to be used for the group, or zero to use the <see cref="DefaultStainIndex"/>.
    /// </summary>
    /// <remarks>
    /// This will take effect the next time <see cref="SharedGroupLayoutInstance.ReapplyStain"/> is called when
    /// <see cref="Flags"/> has the <see cref="SharedGroupStainFlags.StainModified"/> flag set.
    /// </remarks>
    [FieldOffset(0x02)] public byte ChosenStainIndex;

    [FieldOffset(0x18)] public ChildNodeContainer ChildNodeContainer;

    [FieldOffset(0xC4)] public SharedGroupStainFlags Flags;
}

public enum HousingItemCategory : byte {
    None = 0,
    Chair = 12,
    Table = 13,
    Tabletop = 14,
    Wall = 15,
    Rug = 16,
    Yard = 17,
}

[Flags]
public enum SharedGroupSnapFlags : byte {
    None = 0,
    NeedsSnap = 1 << 3
}

[Flags]
public enum SharedGroupStainFlags {
    None = 0,

    /// <summary>
    /// If this bit is set, the next call to <see cref="SharedGroupLayoutInstance.ReapplyStain"/> will apply the stain color.
    /// </summary>
    StainModified = 1 << 0,
    
    /// <summary> This is set when the instance's collision gets disabled, when the player is far enough away this is removed. </summary>
    Phased = 1 << 6,
    
    /// <summary> <see cref="WallMount"/> items snap onto this </summary>
    WallSurface = 1 << 8,
    
    /// <summary> <see cref="Tabletop"/> items snap onto this </summary>
    TableSurface = 1 << 9,
    
    /// <summary> Snaps onto <see cref="TableSurface"/> items </summary>
    Tabletop = 1 << 10,
    
    /// <summary> Snaps onto <see cref="WallSurface"/> items </summary>
    WallMount = 1 << 11
}
