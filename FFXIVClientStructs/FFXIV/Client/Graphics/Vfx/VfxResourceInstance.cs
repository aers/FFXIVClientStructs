namespace FFXIVClientStructs.FFXIV.Client.Graphics.Vfx;

// best guess at namespace, VfxResourceInstanceListenner is related and belongs in ::Graphics::Vfx
[StructLayout(LayoutKind.Explicit, Size = 0xD0)]
public unsafe struct VfxResourceInstance {
    [FieldOffset(0x08)] public VfxResourceObject* VfxResourceObject;

    /// <summary>
    /// The bitfield of all the triggers that are currently enabled.
    /// </summary>
    [FieldOffset(0x88)] public uint EnabledTriggerBits;

    /// <summary>
    /// The index of the trigger that was most recently enabled.
    /// </summary>
    [FieldOffset(0x8C)] public uint TriggerIndex;
}
