namespace FFXIVClientStructs.Interop;

// CRITICAL_SECTION
[StructLayout(LayoutKind.Sequential)]
public struct CriticalSection {
    public nint DebugInfo;
    public int LockCount;
    public int RecursionCount;
    public nint OwningThread; // HANDLE
    public nint LockSemaphore; // HANDLE
    public nuint SpinCount;
}
