using System.Numerics;
using System.Runtime.CompilerServices;

namespace FFXIVClientStructs.Interop;

[StructLayout(LayoutKind.Sequential)]
public struct EnumCast<TEnum, TBacking>(TEnum e)
    where TEnum : unmanaged, Enum
    where TBacking : unmanaged, IBinaryInteger<TBacking> {
    private TBacking value = TBacking.CreateTruncating(Unsafe.BitCast<TEnum, TBacking>(e));

    public static implicit operator TEnum(EnumCast<TEnum, TBacking> p) => Unsafe.BitCast<TBacking, TEnum>(TBacking.CreateTruncating(p.value));
    public static implicit operator EnumCast<TEnum, TBacking>(TEnum p) => new(p);
}
