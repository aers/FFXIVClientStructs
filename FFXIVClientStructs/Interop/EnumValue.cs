using System.Numerics;
using System.Runtime.CompilerServices;

namespace FFXIVClientStructs.Interop;

public static class EnumValue {
    public static EnumValue<TEnum, TBackingType> FromValue<TEnum, TBackingType>(TBackingType value)
        where TEnum : unmanaged, Enum
        where TBackingType : unmanaged, IBinaryInteger<TBackingType>, IEquatable<TBackingType>
        => new(value);

    public static EnumValue<TEnum, TBackingType> FromEnum<TEnum, TBackingType>(TEnum enumValue)
        where TEnum : unmanaged, Enum
        where TBackingType : unmanaged, IBinaryInteger<TBackingType>, IEquatable<TBackingType>
        => new(enumValue);
}

public readonly struct EnumValue<TEnum, TBackingType> : IEquatable<EnumValue<TEnum, TBackingType>>
    where TEnum : unmanaged, Enum
    where TBackingType : unmanaged, IBinaryInteger<TBackingType>, IEquatable<TBackingType> {
    private static readonly TypeCode UnderlyingTypeCode = Type.GetTypeCode(Enum.GetUnderlyingType(typeof(TEnum)));
    private static readonly TypeCode BackingTypeCode = Type.GetTypeCode(typeof(TBackingType));
    private static readonly bool CanDirectBitCast = UnderlyingTypeCode == BackingTypeCode && Unsafe.SizeOf<TEnum>() == Unsafe.SizeOf<TBackingType>();

    public readonly TBackingType Value;

    public EnumValue(TBackingType value) => Value = value;

    public EnumValue(TEnum enumValue) => Value = ConvertFromEnum(enumValue);

    public TEnum ToEnum() => ConvertToEnum(Value);

    public static implicit operator EnumValue<TEnum, TBackingType>(TEnum enumValue) => new(enumValue);
    public static explicit operator TEnum(EnumValue<TEnum, TBackingType> wrapper) => wrapper.ToEnum();
    public static explicit operator TBackingType(EnumValue<TEnum, TBackingType> wrapper) => wrapper.Value;
    public static explicit operator EnumValue<TEnum, TBackingType>(TBackingType value) => new(value);

    public static TBackingType ConvertFromEnum(TEnum enumValue) {
        if (CanDirectBitCast) {
            return Unsafe.BitCast<TEnum, TBackingType>(enumValue);
        }

        return UnderlyingTypeCode switch {
            TypeCode.SByte => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, sbyte>(enumValue)),
            TypeCode.Int16 => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, short>(enumValue)),
            TypeCode.Int32 => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, int>(enumValue)),
            TypeCode.Int64 => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, long>(enumValue)),
            TypeCode.Byte => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, byte>(enumValue)),
            TypeCode.UInt16 => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, ushort>(enumValue)),
            TypeCode.UInt32 => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, uint>(enumValue)),
            TypeCode.UInt64 => TBackingType.CreateChecked(Unsafe.BitCast<TEnum, ulong>(enumValue)),
            _ => throw new NotSupportedException($"Unsupported enum underlying type: {UnderlyingTypeCode}.")
        };
    }

    public static TEnum ConvertToEnum(TBackingType value) {
        if (CanDirectBitCast) {
            return Unsafe.BitCast<TBackingType, TEnum>(value);
        }

        return UnderlyingTypeCode switch {
            TypeCode.SByte => Unsafe.BitCast<sbyte, TEnum>(sbyte.CreateChecked(value)),
            TypeCode.Int16 => Unsafe.BitCast<short, TEnum>(short.CreateChecked(value)),
            TypeCode.Int32 => Unsafe.BitCast<int, TEnum>(int.CreateChecked(value)),
            TypeCode.Int64 => Unsafe.BitCast<long, TEnum>(long.CreateChecked(value)),
            TypeCode.Byte => Unsafe.BitCast<byte, TEnum>(byte.CreateChecked(value)),
            TypeCode.UInt16 => Unsafe.BitCast<ushort, TEnum>(ushort.CreateChecked(value)),
            TypeCode.UInt32 => Unsafe.BitCast<uint, TEnum>(uint.CreateChecked(value)),
            TypeCode.UInt64 => Unsafe.BitCast<ulong, TEnum>(ulong.CreateChecked(value)),
            _ => throw new NotSupportedException($"Unsupported enum underlying type: {UnderlyingTypeCode}.")
        };
    }

    public bool Equals(EnumValue<TEnum, TBackingType> other) => Value.Equals(other.Value);
    public override bool Equals(object? obj) => obj is EnumValue<TEnum, TBackingType> other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => ToEnum().ToString();

    public static bool operator ==(EnumValue<TEnum, TBackingType> left, EnumValue<TEnum, TBackingType> right) => left.Equals(right);
    public static bool operator !=(EnumValue<TEnum, TBackingType> left, EnumValue<TEnum, TBackingType> right) => !left.Equals(right);
}
