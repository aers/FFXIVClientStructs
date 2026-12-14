using System;
using System.Collections.Generic;
using System.Text;

namespace FFXIVClientStructs.FFXIV.Client.Graphics.Animation;

/// <summary>
/// A weapon type for the purpose of identifying animations.
/// </summary>
/// <remarks>
/// Each weapon type code is 3 ASCII letters, determined by the <c>chara/xls/weapontype/motion.wtd</c> resource.
/// </remarks>
public struct WeaponTypeCode(uint Value) {
    /// <summary>
    /// The weapon type code for no weapon ('emp').
    /// </summary>
    public static readonly WeaponTypeCode Empty = new(0x656D70u); // 'emp'

    /// <summary>
    /// Returns the string representation of this weapon type code.
    /// </summary>
    public override string ToString() {
        return $"{(char)(byte)(Value >> 16)}{(char)(byte)(Value >> 8)}{(char)(byte)Value}";
    }
}
