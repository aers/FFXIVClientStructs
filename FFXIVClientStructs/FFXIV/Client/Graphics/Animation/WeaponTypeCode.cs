namespace FFXIVClientStructs.FFXIV.Client.Graphics.Animation;

/// <summary>
/// A weapon type for the purpose of identifying animations.
/// </summary>
/// <remarks>
/// Each weapon type code is 3 ASCII letters, determined by the <c>chara/xls/weapontype/motion.wtd</c> resource.
/// </remarks>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public struct WeaponTypeCode(uint value) {
    [FieldOffset(0)] public uint Value = value;

    /// <summary>
    /// The weapon type code for no weapon ('emp').
    /// </summary>
    public static readonly WeaponTypeCode Empty = 0x656D70u; // 'emp'

    /// <summary>
    /// Returns the string representation of this weapon type code.
    /// </summary>
    public override string ToString() => $"{(char)(byte)(Value >> 16)}{(char)(byte)(Value >> 8)}{(char)(byte)Value}";

    public static implicit operator WeaponTypeCode(uint value) => new(value);
    public static implicit operator uint(WeaponTypeCode weaponTypeCode) => weaponTypeCode.Value;
}
