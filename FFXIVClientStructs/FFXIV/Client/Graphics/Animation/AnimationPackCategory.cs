using System;
using System.Collections.Generic;
using System.Text;
using FFXIVClientStructs.FFXIV.Client.Graphics.Scene;
using FFXIVClientStructs.FFXIV.Client.System.Resource.Handle;

namespace FFXIVClientStructs.FFXIV.Client.Graphics.Animation;

/// <summary>
/// Used for determining how animation packs are located, among other things.
/// </summary>
public enum AnimationPackCategory : int {
    /// <summary>
    /// Animation packs that are loaded from the character's <c>bt_common</c> folder regardless of what weapons the character is using.
    /// </summary>
    /// <remarks>
    /// These are handled within <see cref="PapLoadTableResourceHandle.LoadAnimationPack(uint, int, WeaponTypeCode, WeaponTypeCode, AnimationPackCategory, CStringPointer, System.Resource.ResourceCategory)"/>.
    /// </remarks>
    Common = 0,
    /// <summary>
    /// Animation packs that are loaded from the character's <c>bt_XXX_XXX</c> folder where the <c>XXX</c> values correspond to the
    /// <see cref="WeaponTypeCode"/>s of the primary and secondary weapons.
    /// </summary>
    /// <remarks>
    /// These are handled within <see cref="PapLoadTableResourceHandle.LoadAnimationPack(uint, int, WeaponTypeCode, WeaponTypeCode, AnimationPackCategory, CStringPointer, System.Resource.ResourceCategory)"/>.
    /// </remarks>
    WeaponDependent = 1,
    /// <summary>
    /// Animation packs that are loaded from a full game path, skipping any PapLoadTable redirection.
    /// </summary>
    /// <remarks>
    /// These are handled within <see cref="PapLoadTableResourceHandle.LoadAnimationPack(uint, int, WeaponTypeCode, WeaponTypeCode, AnimationPackCategory, CStringPointer, System.Resource.ResourceCategory)"/>.
    /// </remarks>
    FullPath = 2,
    /// <summary>
    /// Animation packs that are loaded from the character's facial animation folder.
    /// </summary>
    /// <remarks>
    /// The final path is determined by prepending <c>nonresident/</c> and then calling <see cref="CharacterBase.ResolvePapPath(byte*, nuint, uint, byte*)"/>
    /// </remarks>
    Facial = 3,
    /// <summary>
    /// Animation packs that are loaded from the character's facial animation folder.
    /// </summary>
    /// <remarks>
    /// The final path is determined by prepending <c>nonresident/</c> and then calling <see cref="CharacterBase.ResolvePapPath(byte*, nuint, uint, byte*)"/>
    /// </remarks>
    Facial2 = 4,
    /// <summary>
    /// Animation packs that are loaded from a full game path, skipping any PapLoadTable redirection.
    /// </summary>
    /// <remarks>
    /// These are handled within <see cref="PapLoadTableResourceHandle.LoadAnimationPack(uint, int, WeaponTypeCode, WeaponTypeCode, AnimationPackCategory, CStringPointer, System.Resource.ResourceCategory)"/>.
    /// </remarks>
    FullPath2 = 5,
}
