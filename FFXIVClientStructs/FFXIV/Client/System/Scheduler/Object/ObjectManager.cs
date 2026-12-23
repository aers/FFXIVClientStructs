namespace FFXIVClientStructs.FFXIV.Client.System.Scheduler.Object;

[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x98)]
public partial struct ObjectManager {
    [FieldOffset(0x40), CExporterTypeForce("CRITICAL_SECTION", true)] public CriticalSection CriticalSection1;
    [FieldOffset(0x68), CExporterTypeForce("CRITICAL_SECTION", true)] public CriticalSection CriticalSection2;
}
