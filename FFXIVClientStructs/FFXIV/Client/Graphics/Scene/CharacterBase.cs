using System.Text;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Graphics.Animation;
using FFXIVClientStructs.FFXIV.Client.Graphics.Kernel;
using FFXIVClientStructs.FFXIV.Client.Graphics.Physics;
using FFXIVClientStructs.FFXIV.Client.Graphics.Render;
using FFXIVClientStructs.FFXIV.Client.Graphics.Vfx;
using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Client.System.Resource;
using FFXIVClientStructs.FFXIV.Client.System.Resource.Handle;
using FFXIVClientStructs.FFXIV.Common.Math;
using FFXIVClientStructs.STD.Helper;

namespace FFXIVClientStructs.FFXIV.Client.Graphics.Scene;

// Client::Graphics::Scene::CharacterBase
//   Client::Graphics::Scene::DrawObject
//     Client::Graphics::Scene::Object
// base class for graphics objects representing characters (human, demihuman, monster, and weapons)
[GenerateInterop(isInherited: true)]
[Inherits<DrawObject>]
[VirtualTable("48 8D 05 ?? ?? ?? ?? 89 AF ?? ?? ?? ?? ?? ?? ?? 48 8D 9F", 3)]
[StructLayout(LayoutKind.Explicit, Size = 0xA20)]
public unsafe partial struct CharacterBase {
    public const int PathBufferSize = 260;
    public const int MaterialsPerSlot = 10;

    [Flags]
    public enum ResidentAnimationTypeFlags : uint {
        Common = 1 << 0,
        WeaponDependent = 1 << 1,
        // Not sure if bit 2 is ever used, face animations use 0x3C8 instead
        Mount = 1 << 3,
        Ornament = 1 << 4,
    }

    [FieldOffset(0x90)] public StateFlag StateFlags;
    [FieldOffset(0x9C)] public int SlotCount; // model slots
    [FieldOffset(0xA0)] public Skeleton* Skeleton; // Client::Graphics::Render::Skeleton

    [FieldOffset(0xA8)] public Model** Models; // size = SlotCount
    [FieldOffset(0xB0)] public VfxResourceInstance** VfxResourceInstances; // size = SlotCount

    [FieldOffset(0xD8)] public Attach Attach;
    [FieldOffset(0x150)] public void* PostBoneDeformer; // Client::Graphics::Scene::PostBoneDeformer ptr

    [FieldOffset(0x158)] public BonePhysicsModule* BonePhysicsModule; // Client::Graphics::Physics::BonePhysicsModule ptr
    [FieldOffset(0x160)] public BoneKineDriverModule* BoneKineDriverModule;

    [FieldOffset(0x178)] public ModelRenderer.Callback RenderModelCallback;
    [FieldOffset(0x198)] public ModelRenderer.Callback RenderMaterialCallback;
    [FieldOffset(0x1B8)] private ModelRenderer.Callback UnkCallback3;

    [FieldOffset(0x224)] public float VfxScale;
    [FieldOffset(0x270)] public ConstantBuffer* CharacterDataCBuffer; // Size has been observed to be 0xB0, contents may be InstanceParameter
    [FieldOffset(0x278)] private ConstantBuffer* UnkCBuffer; // Size is also 0xB0

    [FieldOffset(0x288)] public Texture** ColorTableTextures; // each one corresponds to a material, size = SlotCount * MaterialsPerSlot

    [FieldOffset(0x290)] public Vector4 Tint;
    [FieldOffset(0x2A0)] private float GlobalScale; // maybe? see vf98
    [FieldOffset(0x2A4)] private float ModelScale; // maybe? see vf98
    [FieldOffset(0x2A8)] private float TransparencyDelta; // only set when changed?
    [FieldOffset(0x2AC)] public int TargetStatus;

    [FieldOffset(0x2E0)] public float WeatherWetness;  // Set to 1.0f when raining and not covered or umbrella'd
    [FieldOffset(0x2E4)] public float SwimmingWetness; // Set to 1.0f when in water
    [FieldOffset(0x2E8)] public float WetnessDepth;    // Set to ~character height in GPose and higher values when swimming or diving.
    [FieldOffset(0x2EC)] public float ForcedWetness;   // Set by vfunc 51 when using GPose, gets set to 0 in UpdateWetness every frame.

    [FieldOffset(0x2F0), Obsolete] public uint AnimationLoadInProgressBits;
    /// <summary>
    /// Which types of resident animation packs are still loading.
    /// </summary>
    /// <remarks>
    /// This is used to poll the animation packs in PopulateAnimationsFromStaging to see if they are done.
    /// </remarks>
    [FieldOffset(0x2F0)] public ResidentAnimationTypeFlags ResidentAnimationPacksLoadingBits;
    [FieldOffset(0x2F4), Obsolete] public uint AnimationLoadDoneBits;
    /// <summary>
    /// Which types of resident animation packs have finished any required loading.
    /// </summary>
    [FieldOffset(0x2F4)] public ResidentAnimationTypeFlags ResidentAnimationPacksDoneBits;
    // next few fields are used temporarily when loading the render object and cleared after load
    [FieldOffset(0x2F8)] public uint HasModelInSlotLoaded; // tracks which slots have loaded models into staging

    [FieldOffset(0x2FC)] public uint HasModelFilesInSlotLoaded; // tracks which slots have loaded materials, etc into staging

    [FieldOffset(0x300)] public void* TempData; // struct with temporary data (size >= 0x88)

    [FieldOffset(0x308)] public SlotStagingArea* PerSlotStagingArea;

    [FieldOffset(0x350)] public MaterialResourceHandle** Materials; // size = SlotCount * MaterialsPerSlot

    [FieldOffset(0x358)] public void* EID; // Client::System::Resource::Handle::ElementIdResourceHandle - EID file for base skeleton

    [FieldOffset(0x360)] public void** IMCArray; // array of Client::System::Resource::Handle::ImageChangeDataResourceHandle ptrs size = SlotCount - IMC file for model in slot
    [FieldOffset(0x368), Obsolete] public StdVector<Pointer<PartialAnimationPackResourceHandle>> AnimationsToLoad;
    [FieldOffset(0x368)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> ResidentCommonAnimationsToLoad; // bt_common paps
    [FieldOffset(0x380)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> ResidentWeaponDependentAnimationsToLoad; // bt_XXX_XXX paps
    [FieldOffset(0x398)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> ResidentMountAnimationsToLoad; // mt_xXXXX paps
    [FieldOffset(0x3B0)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> ResidentOrnamentAnimationsToLoad; // ot_xXXXX paps
    [FieldOffset(0x3C8)] public int IsLoadingResidentFaceAnimations; // -1 if loading, 0 if not
    [FieldOffset(0x3D0)] public PartialAnimationPackResourceHandle* FacePapHandle; // located with ResolvePapPath(..., "resident/face") if the AnimationWorkTableResourceHandle's flags for this character type have the right bit.
    [FieldOffset(0x3D8), FixedSizeArray] internal FixedSizeArray5<SkeletonAnimationContainer> _skeletonAnimationContainers; // tentative name

    [FieldOffset(0x8D8)] public StdMap<TransientAnimationPack, Pointer<PartialAnimationPackResourceHandle>, MemoryPool> LoadedTransientAnimations;
    [FieldOffset(0x8E8)] public StdMap<TransientAnimationPack, Pointer<PartialAnimationPackResourceHandle>, MemoryPool> LoadingTransientAnimations;

    [FieldOffset(0x900)] public WeaponTypeCode PrimaryWeaponType; // The weapon types of the currently loaded set of resident weapon-dependent animation packs. Not meant to be changed without calling the corresponding function.
    [FieldOffset(0x904)] public WeaponTypeCode SecondaryWeaponType;

    [FieldOffset(0x920)] public uint MaterialAnimationLoadInProgressBits; // For each index in MaterialAnimationPacks (if non null), if the corresponding bit is set here, the animation pack will be put into place when loaded.

    [FieldOffset(0x940)] public SkeletonResourceHandle* MaterialAnimationSkeleton;

    [FieldOffset(0x948)] public ResourceHandle** MaterialAnimationPacks;

    [FieldOffset(0x950)] public ulong AnimationFlags; // Loaded from the AnimationWorkTableResourceHandle for the type of character (human/demi/monster/weapon). Can be used to load animations from the pap load table and/or the 'resident/extra.pap'.
    [FieldOffset(0x958)] public byte AnimationVariant; // the "a%04d" part in "%s/animation/a%04d/%s/%s.pap" in LoadAnimation

    [FieldOffset(0x9B0)] public float AgeGameSecondsLooping; // The age in seconds (scaled by GameSpeedMultiplier) of this character, looping back to 0 after 1000 seconds.

    public bool IsChangingVisor {
        get => StateFlags.HasFlag(StateFlag.VisorChanging);
        set => StateFlags = value ? StateFlags | StateFlag.VisorChanging : StateFlags & ~StateFlag.VisorChanging;
    }

    public bool VisorToggled {
        get => StateFlags.HasFlag(StateFlag.VisorToggled);
        set => StateFlags = value ? StateFlags | StateFlag.VisorToggled : StateFlags & ~StateFlag.VisorToggled;
    }

    public bool HasUmbrella {
        get => StateFlags.HasFlag(StateFlag.HasUmbrella);
        set => StateFlags = value ? StateFlags | StateFlag.HasUmbrella : StateFlags & ~StateFlag.HasUmbrella;
    }

    public bool HideVieraEars {
        get => StateFlags.HasFlag(StateFlag.VieraEarsHidden);
        set => StateFlags = value ? StateFlags | StateFlag.VieraEarsHidden : StateFlags & ~StateFlag.VieraEarsHidden;
    }

    public bool VieraEarsChanging {
        get => StateFlags.HasFlag(StateFlag.VieraEarsChanging);
        set => StateFlags = value ? StateFlags | StateFlag.VieraEarsChanging : StateFlags & ~StateFlag.VieraEarsChanging;
    }

    public Span<Pointer<Model>> ModelsSpan => new(Models, SlotCount);
    public Span<Pointer<VfxResourceInstance>> VfxResourceInstancesSpan => new(VfxResourceInstances, SlotCount);
    public Span<Pointer<Texture>> ColorTableTexturesSpan => new(ColorTableTextures, SlotCount * MaterialsPerSlot);
    public Span<Pointer<MaterialResourceHandle>> MaterialsSpan => new(Materials, SlotCount * MaterialsPerSlot);

    /// <summary>
    /// Creates a new character based on the given model ID, customization data, and equipment IDs.
    /// </summary>
    /// <param name="modelId">The model ID, corresponding to a row in the <c>ModelChara</c> Excel sheet.</param>
    /// <param name="customize">The customization data to use if the model is a <see cref="Human"/>.</param>
    /// <param name="equipData">The equipment models to use. <see cref="Human"/> characters use 10, <see cref="Demihuman"/> characters use 5,
    ///     and <see cref="Monster"/> characters don't use any.</param>
    /// <param name="characterUsage">0 for a normal character, 1 for a mount, and 2 for an ornament. Affects the animation sets loaded.</param>
    /// <returns>The newly created <see cref="Human"/>, <see cref="Demihuman"/>, or <see cref="Monster"/> based on the
    ///     <c>Type</c> of the <c>ModelChara</c> for this model ID.</returns>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B 4F 08 48 8B D0 4C 8B 01")]
    public static partial CharacterBase* Create(uint modelId, CustomizeData* customize, EquipmentModelId* equipData, byte characterUsage);

    [MemberFunction("E8 ?? ?? ?? ?? 40 F6 C7 01 74 3A 40 F6 C7 04 75 27 48 85 DB 74 2F 48 8B 05 ?? ?? ?? ?? 48 8B D3 48 8B 48 30")]
    public partial void Destroy();

    [MemberFunction("E8 ?? ?? ?? ?? 39 BB ?? ?? ?? ?? 75 08 48 8B CB")]
    public partial void PopulateAnimationsFromStaging();

    /// <summary>
    /// Sets up the given's slot <see cref="Models"/> and/or <see cref="Materials"/> from the resources newly loaded in <see cref="PerSlotStagingArea"/>.
    /// Can also perform other setup tasks on the slot, such as <see cref="ColorTableTextures"/>.
    /// </summary>
    /// <param name="slot">The slot to set up.</param>
    [MemberFunction("89 54 24 ?? 55 56 41 56 48 81 EC")]
    public partial nint SetupSlotModel(uint slot); // TODO: change return type to void

    /// <summary>
    /// Sets the weapon type codes used to determine what animations to load for this character, and then reloads the weapon-dependent resident animation packs.
    /// </summary>
    /// <param name="primaryWeaponType">The new primary weapon type.</param>
    /// <param name="secondaryWeaponType">The new secondary weapon type.</param>
    /// <returns>The number of equipment dependent resident animation packs that are now loading.</returns>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B 07 80 A0")]
    public partial long LoadEquipmentDependentResidentAnimationPacks(WeaponTypeCode primaryWeaponType, WeaponTypeCode secondaryWeaponType);

    /// <summary>
    /// Returns whether the given look-at group is currently enabled.
    /// </summary>
    /// <param name="groupIndex">The index of the group, in <see cref="LookAtIkModule.Groups"/>.</param>
    /// <returns>Whether the group is enabled.</returns>
    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 74 79 8B C7")]
    public partial bool IsLookAtEnabled(int groupIndex);

    /// <summary>
    /// Enables the given look-at group.
    /// </summary>
    /// <param name="groupIndex">The index of the look-at group to enable, in <see cref="LookAtIkModule.Groups"/>, or negative to enable all the groups.</param>
    [MemberFunction("E8 ?? ?? ?? ?? F6 44 24 ?? ?? 0F 84 ?? ?? ?? ?? F3 0F 10 84 3B")]
    public partial void EnableLookAt(int groupIndex);

    /// <summary>
    /// Disables the given look-at group.
    /// </summary>
    /// <param name="groupIndex">The index of the look-at group to disable, in <see cref="LookAtIkModule.Groups"/>, or negative to disable all the groups.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B CF E8 ?? ?? ?? ?? 0F BE 9F")]
    public partial void DisableLookAt(int groupIndex);

    /// <summary>
    /// Sets the position for the character to look towards, if its skeleton has a <see cref="LookAtIkModule"/>.
    /// </summary>
    /// <remarks>
    /// Generally this is called every frame in the <see cref="LookAtIkModule.PrepareGroupCallback"/>.
    /// </remarks>
    /// <param name="groupIndex">The index of the look-at group to set the position for, in <see cref="LookAtIkModule.Groups"/>, or negative to set the position for all groups.</param>
    /// <param name="position">The position for the group to look at.</param>
    [MemberFunction("48 8B 89 ?? ?? ?? ?? 49 8B C0")]
    public partial void SetLookAtTargetPosition(int groupIndex, Vector3* position);

    /// <summary>
    /// Gets the amount of influence a look-at group has.
    /// </summary>
    /// <remarks>
    /// The native version of this function has no xrefs (it's probably inlined) and it's too small to get a decent sig so it is copied here.
    /// </remarks>
    /// <param name="groupIndex">The index of the look-at group to get the influence of, in <see cref="LookAtIkModule.Groups"/>.</param>
    /// <returns>The influence of the look-at group.</returns>
    public float GetLookAtInfluence(int groupIndex) {
        var skeleton = Skeleton;
        if (skeleton != null) {
            var lookAtIkModule = skeleton->LookAtIkModule;
            if (lookAtIkModule != null) {
                return lookAtIkModule->Groups[groupIndex][0].Amount;
            } else {
                return 0.0f;
            }
        } else {
            return 0.0f;
        }
    }

    /// <summary>
    /// Sets the amount of influence a look-at group has.
    /// </summary>
    /// <param name="newInfluence">How much influence the group(s) will have.</param>
    /// <param name="groupIndex">The index of the look-at group to set the influence of, in <see cref="LookAtIkModule.Groups"/>, or negative to set the influence for all groups.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 44 38 A7 ?? ?? ?? ?? 75 19")]
    public partial void SetLookAtInfluence(float newInfluence, int groupIndex);

    /// <summary>
    /// Gets the number of look-at groups in this character's <see cref="LookAtIkModule"/>.
    /// </summary>
    [MemberFunction("E8 ?? ?? ?? ?? 41 89 86 ?? ?? ?? ?? 48 8D 3D")]
    public partial uint GetLookAtGroupCount();

    /// <summary>
    /// Gets the current transform of the last bone in a look-at group.
    /// </summary>
    /// <param name="outTransform">The matrix to store the transform in.</param>
    /// <param name="groupIndex">The index of the look-at group to get the transform of, in <see cref="LookAtIkModule.Groups"/>.</param>
    /// <returns><paramref name="outTransform"/></returns>
    [MemberFunction("E8 ?? ?? ?? ?? 0F 28 44 24 ?? 33 DB")]
    public partial Matrix4x4* GetLookAtGroupTransform(Matrix4x4* outTransform, uint groupIndex);

    /// <summary>
    /// Transforms the given matrix in model space to world space via the <see cref="LookAtIkModule"/>.
    /// </summary>
    /// <param name="outWorldSpaceTransform">The matrix to store the resulting transform in.</param>
    /// <param name="inModelSpaceTransform">The input transform relative to the model.</param>
    /// <returns><paramref name="outWorldSpaceTransform"/></returns>
    [MemberFunction("E8 ?? ?? ?? ?? 0F 28 45 C7")]
    public partial Matrix4x4* TransformLookAtModelSpaceToWorldSpace(Matrix4x4* outWorldSpaceTransform, Matrix4x4* inModelSpaceTransform);

    /// <summary>
    /// Searches the <see cref="LookAtIkModule"/> for a look-at group with the given ID.
    /// </summary>
    /// <param name="groupId">The ID to search for.</param>
    /// <returns>The index of the group, or -1 if none were found.</returns>
    [MemberFunction("E8 ?? ?? ?? ?? 89 03 48 8D 5B 04"), GenerateStringOverloads]
    public partial int FindLookAtGroup(CStringPointer groupId);

    /// <summary>
    /// Sets the callbacks to use when updating the <see cref="LookAtIkModule"/>.
    /// </summary>
    /// <param name="callbackParameter">An arbitrary parameter to be passed through to the callbacks.</param>
    /// <param name="prepareGroupCallback">A callback to run before a look-at group is solved. Invoked on any thread.</param>
    /// <param name="finishedCallback">A callback to run after all the look-at groups have been solved. Invoked on any thread.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 8B 83 ?? ?? ?? ?? 85 C0 0F 84 ?? ?? ?? ?? 83 E8 01 74 59")]
    public partial void SetupLookAtCallbacks(void* callbackParameter, void* prepareGroupCallback, void* finishedCallback);

    /// <summary>
    /// Begins loading a transient animation pack if it is not already loading or loaded on this character.
    /// </summary>
    /// <param name="outResult">The animation pack that was added or already loading/loaded.</param>
    /// <param name="animationPackCategory">The category of the animation pack to load.</param>
    /// <param name="papName">The name of the animation pack to load according to the <paramref name="animationPackCategory"/>.</param>
    /// <param name="primaryWeaponType">The weapon type code of the primary weapon the character has equipped, or <see cref="WeaponTypeCode.Empty"/> if they do not have any primary weapon equipped or the <paramref name="animationPackCategory"/> does not require it.</param>
    /// <param name="secondaryWeaponType">The weapon type code of the secondary weapon the character has equipped, or <see cref="WeaponTypeCode.Empty"/> if they do not have any secondary weapon equipped or the <paramref name="animationPackCategory"/> does not require it.</param>
    /// <param name="resourceCategory">The resource category of the animation pack to load.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 0F 10 00 0F 11 47 30"), GenerateStringOverloads]
    public partial TransientAnimationPack* LoadTransientAnimationPack(
        TransientAnimationPack* outResult,
        AnimationPackCategory animationPackCategory,
        CStringPointer papName,
        WeaponTypeCode primaryWeaponType,
        WeaponTypeCode secondaryWeaponType,
        ResourceCategory resourceCategory);

    /// <summary>
    /// Checks whether the given transient animation pack is successfully loaded on this character.
    /// </summary>
    /// <param name="transientAnimationPack">The transient animation pack to check for.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 40 0F B6 FF 41 0F 44 FF 48 83 C3 1C")]
    public partial bool IsTransientAnimationPackLoaded(TransientAnimationPack* transientAnimationPack);

    /// <summary>
    /// Checks whether the given transient animation pack is currently loading or is loaded on this character.
    /// </summary>
    /// <param name="transientAnimationPack">The transient animation pack to check for.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 74 15 48 8B D3")]
    public partial bool HasTransientAnimationPack(TransientAnimationPack* transientAnimationPack);

    /// <summary>
    /// Unloads the given transient animation pack, if it is loading or loaded on this character.
    /// </summary>
    /// <param name="transientAnimationPack">The transient animation pack to unload.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 48 83 C3 1C 48 83 EF 01")]
    public partial void UnloadTransientAnimationPack(TransientAnimationPack* transientAnimationPack);

    /// <summary>
    /// Unloads all the transient animation packs on this character.
    /// </summary>
    [MemberFunction("48 89 5C 24 ?? 57 41 56 41 57 48 83 EC 20 48 8B 91")]
    public partial void UnloadAllTransientAnimationPacks();

    /// <summary>
    /// Begins playing the specified animation, adding to the given animation controller handle or creating a new one as needed.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The animation must exist in a partial animation pack that this character has already finished loading.
    /// </para>
    /// <para>
    /// Animation packs beyond the resident ones loaded at creation can be loaded using <see cref="LoadTransientAnimationPack(TransientAnimationPack*, AnimationPackCategory, CStringPointer, WeaponTypeCode, WeaponTypeCode, ResourceCategory)"/>.
    /// </para>
    /// <para>
    /// This does not stop any previous animation(s) that are already playing.
    /// </para>
    /// </remarks>
    /// <param name="animationName">The name of the animation to play, as specified in its <see cref="PartialAnimationPackResourceHandle"/>.</param>
    /// <param name="playParams">Configuration for playing the animation.</param>
    /// <param name="existingControllerHandle">The address of a pointer to the animation controller handle to add the new animation to, or of a null pointer that will point to the new animation controller handle.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B 44 24 ?? 48 85 C0 75 19"), GenerateStringOverloads]
    public partial void PlayAnimation(CStringPointer animationName, PlayAnimationParams* playParams, AnimationControllerHandle** existingControllerHandle);

    [VirtualFunction(50)]
    public partial ModelType GetModelType();

    [VirtualFunction(56)]
    public partial void LoadSlot(uint slot);

    [VirtualFunction(63)]
    public partial void OnRenderModel(Model* model);

    [VirtualFunction(64)]
    public partial void OnRenderMaterial(ModelRenderer.OnRenderMaterialParams* param);

    [VirtualFunction(69)]
    public partial bool SetEquipmentSlotModel(uint slot, EquipmentModelId* slotData);

    [VirtualFunction(70)]
    public partial bool SetGlassesSlotModel(uint glassesSlot, EquipmentModelId* slotData);

    [VirtualFunction(71)]
    public partial void GetEquipmentSlotModel(EquipmentModelId* outSlotData, uint slot);

    [VirtualFunction(72)]
    public partial void GetGlassesSlotModel(EquipmentModelId* outSlotData, uint slot);

    [VirtualFunction(75)]
    public partial CStringPointer ResolveRootPath(byte* pathBuffer, nuint pathBufferSize);

    [VirtualFunction(76)]
    public partial CStringPointer ResolveSklbPath(byte* pathBuffer, nuint pathBufferSize, uint partialSkeletonIndex);

    [VirtualFunction(77)]
    public partial CStringPointer ResolveMdlPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex);

    [VirtualFunction(78)]
    public partial CStringPointer ResolveSkpPath(byte* pathBuffer, nuint pathBufferSize, uint partialSkeletonIndex);

    [VirtualFunction(79)]
    public partial CStringPointer ResolvePhybPath(byte* pathBuffer, nuint pathBufferSize, uint partialSkeletonIndex);

    [VirtualFunction(80)]
    public partial CStringPointer ResolveKdbPath(byte* pathBuffer, nuint pathBufferSize, uint partialSkeletonIndex);

    [VirtualFunction(82)]
    public partial CStringPointer ResolveBnmBPath(byte* pathBuffer, nuint pathBufferSize, uint partialSkeletonIndex);

    [VirtualFunction(84)]
    public partial CStringPointer ResolvePapPath(byte* pathBuffer, nuint pathBufferSize, uint unkAnimationIndex, byte* animationName);

    [VirtualFunction(85)]
    public partial CStringPointer ResolveTmbPath(byte* pathBuffer, nuint pathBufferSize, byte* timelineName);

    [VirtualFunction(87)]
    public partial CStringPointer ResolveMaterialPapPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex, uint unkSId);

    [VirtualFunction(89)]
    public partial CStringPointer ResolveImcPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex);

    /// <remarks>
    /// Caveat: this method will dereference a null pointer if determining the MTRL file path involves an IMC lookup and it is not called at the "right" moment.
    /// </remarks>
    [VirtualFunction(90)]
    public partial CStringPointer ResolveMtrlPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex, byte* mtrlFileName);

    [VirtualFunction(91)]
    public partial CStringPointer ResolveSkinMtrlPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex);

    [VirtualFunction(92)]
    public partial CStringPointer ResolveDecalPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex);

    [VirtualFunction(93)]
    public partial CStringPointer ResolveVfxPath(byte* pathBuffer, nuint pathBufferSize, uint slotIndex, uint* unkOutParam);

    [VirtualFunction(94)]
    public partial CStringPointer ResolveEidPath(byte* pathBuffer, nuint pathBufferSize);

    #region Resolve*Path(Span<byte>) overloads
    public ReadOnlySpan<byte> ResolveRootPath(Span<byte> pathBuffer) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveRootPath(pBuffer, (nuint)pathBuffer.Length).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveSklbPath(Span<byte> pathBuffer, uint partialSkeletonIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveSklbPath(pBuffer, (nuint)pathBuffer.Length, partialSkeletonIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveMdlPath(Span<byte> pathBuffer, uint slotIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveMdlPath(pBuffer, (nuint)pathBuffer.Length, slotIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveSkpPath(Span<byte> pathBuffer, uint partialSkeletonIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveSkpPath(pBuffer, (nuint)pathBuffer.Length, partialSkeletonIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolvePhybPath(Span<byte> pathBuffer, uint partialSkeletonIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolvePhybPath(pBuffer, (nuint)pathBuffer.Length, partialSkeletonIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveKdbPath(Span<byte> pathBuffer, uint partialSkeletonIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveKdbPath(pBuffer, (nuint)pathBuffer.Length, partialSkeletonIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveBnmBPath(Span<byte> pathBuffer, uint partialSkeletonIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveBnmBPath(pBuffer, (nuint)pathBuffer.Length, partialSkeletonIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolvePapPath(Span<byte> pathBuffer, uint unkAnimationIndex, ReadOnlySpan<byte> animationName) {
        fixed (byte* pAnimationName = animationName)
        fixed (byte* pBuffer = pathBuffer)
            return ResolvePapPath(pBuffer, (nuint)pathBuffer.Length, unkAnimationIndex, pAnimationName).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveTmbPath(Span<byte> pathBuffer, ReadOnlySpan<byte> timelineName) {
        fixed (byte* pTimelineName = timelineName)
        fixed (byte* pBuffer = pathBuffer)
            return ResolveTmbPath(pBuffer, (nuint)pathBuffer.Length, pTimelineName).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveMaterialPapPath(Span<byte> pathBuffer, uint slotIndex, uint unkSId) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveMaterialPapPath(pBuffer, (nuint)pathBuffer.Length, slotIndex, unkSId).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveImcPath(Span<byte> pathBuffer, uint slotIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveImcPath(pBuffer, (nuint)pathBuffer.Length, slotIndex).AsSpan();
    }

    /// <remarks>
    /// Caveat: this method will dereference a null pointer if determining the MTRL file path involves an IMC lookup and it is not called at the "right" moment.
    /// </remarks>
    public ReadOnlySpan<byte> ResolveMtrlPath(Span<byte> pathBuffer, uint slotIndex, ReadOnlySpan<byte> mtrlFileName) {
        fixed (byte* pMtrlFileName = mtrlFileName)
        fixed (byte* pBuffer = pathBuffer)
            return ResolveMtrlPath(pBuffer, (nuint)pathBuffer.Length, slotIndex, pMtrlFileName).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveSkinMtrlPath(Span<byte> pathBuffer, uint slotIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveSkinMtrlPath(pBuffer, (nuint)pathBuffer.Length, slotIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveDecalPath(Span<byte> pathBuffer, uint slotIndex) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveDecalPath(pBuffer, (nuint)pathBuffer.Length, slotIndex).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveVfxPath(Span<byte> pathBuffer, uint slotIndex, out uint unkOutParam) {
        fixed (uint* pUnkOutParam = &unkOutParam)
        fixed (byte* pBuffer = pathBuffer)
            return ResolveVfxPath(pBuffer, (nuint)pathBuffer.Length, slotIndex, pUnkOutParam).AsSpan();
    }

    public ReadOnlySpan<byte> ResolveEidPath(Span<byte> pathBuffer) {
        fixed (byte* pBuffer = pathBuffer)
            return ResolveEidPath(pBuffer, (nuint)pathBuffer.Length).AsSpan();
    }
    #endregion

    #region Resolve*Path(string) overloads
    public string ResolveRootPath() {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveRootPath(pathBuffer));
    }

    public string ResolveSklbPath(uint partialSkeletonIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveSklbPath(pathBuffer, partialSkeletonIndex));
    }

    public string ResolveMdlPath(uint slotIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveMdlPath(pathBuffer, slotIndex));
    }

    public string ResolveSkpPath(uint partialSkeletonIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveSkpPath(pathBuffer, partialSkeletonIndex));
    }

    public string ResolvePhybPath(uint partialSkeletonIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolvePhybPath(pathBuffer, partialSkeletonIndex));
    }

    public string ResolveKdbPath(uint partialSkeletonIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveKdbPath(pathBuffer, partialSkeletonIndex));
    }

    public string ResolveBnmBPath(uint partialSkeletonIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveBnmBPath(pathBuffer, partialSkeletonIndex));
    }

    public string ResolvePapPath(uint unkAnimationIndex, string animationName) {
        var animationNameByteCount = Encoding.UTF8.GetByteCount(animationName);
        Span<byte> animationNameBytes = animationNameByteCount <= 511 ? stackalloc byte[512] : new byte[animationNameByteCount + 1];
        Encoding.UTF8.GetBytes(animationName, animationNameBytes);
        animationNameBytes[animationNameByteCount] = 0;

        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolvePapPath(pathBuffer, unkAnimationIndex, animationNameBytes));
    }

    public string ResolveTmbPath(string timelineName) {
        var timelineNameByteCount = Encoding.UTF8.GetByteCount(timelineName);
        Span<byte> timelineNameBytes = timelineNameByteCount <= 511 ? stackalloc byte[512] : new byte[timelineNameByteCount + 1];
        Encoding.UTF8.GetBytes(timelineName, timelineNameBytes);
        timelineNameBytes[timelineNameByteCount] = 0;

        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveTmbPath(pathBuffer, timelineNameBytes));
    }

    public string ResolveMaterialPapPath(uint slotIndex, uint unkSId) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveMaterialPapPath(pathBuffer, slotIndex, unkSId));
    }

    public string ResolveImcPath(uint slotIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveImcPath(pathBuffer, slotIndex));
    }

    /// <remarks>
    /// Caveat: this method will dereference a null pointer if determining the MTRL file path involves an IMC lookup and it is not called at the "right" moment.
    /// </remarks>
    public string ResolveMtrlPath(uint slotIndex, string mtrlFileName) {
        var mtrlFileNameByteCount = Encoding.UTF8.GetByteCount(mtrlFileName);
        Span<byte> mtrlFileNameBytes = mtrlFileNameByteCount <= 511 ? stackalloc byte[512] : new byte[mtrlFileNameByteCount + 1];
        Encoding.UTF8.GetBytes(mtrlFileName, mtrlFileNameBytes);
        mtrlFileNameBytes[mtrlFileNameByteCount] = 0;

        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveMtrlPath(pathBuffer, slotIndex, mtrlFileNameBytes));
    }

    public string ResolveSkinMtrlPath(uint slotIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveSkinMtrlPath(pathBuffer, slotIndex));
    }

    public string ResolveDecalPath(uint slotIndex) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveDecalPath(pathBuffer, slotIndex));
    }

    public string ResolveVfxPath(uint slotIndex, out uint unkOutParam) {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveVfxPath(pathBuffer, slotIndex, out unkOutParam));
    }

    public string ResolveEidPath() {
        Span<byte> pathBuffer = stackalloc byte[PathBufferSize];
        return Encoding.UTF8.GetString(ResolveEidPath(pathBuffer));
    }
    #endregion

    [VirtualFunction(95)]
    public partial byte GetDyeForSlot(uint slotIndex, uint dyeIndex);

    // Returns a deformer pointer. The deformer struct hasn't been mapped yet.
    [VirtualFunction(101)]
    public partial nint CreateDeformer(uint slotIndex);

    [VirtualFunction(102)]
    public partial Model* CreateRenderModel(ModelResourceHandle* modelResourceHandle, nint deformer /* return value of CreateDeformer */);

    [VirtualFunction(108)]
    public partial bool IsFreeCompanyCrestVisibleOnSlot(byte slot);

    [VirtualFunction(109)]
    public partial void SetFreeCompanyCrestVisibleOnSlot(byte slot, bool isVisible);

    [VirtualFunction(110)]
    public partial void SetFreeCompanyCrest(Texture* freeCompanyCrest);

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0x100)]
    public partial struct SkeletonAnimationContainer { // tentative name
        [FieldOffset(0)] public SkeletonResourceHandle* PartialSkeleton;
        [FieldOffset(0x8), Obsolete("Use LayerAnimationContainers instead.")] public StdVector<Pointer<ResourceHandle>> PapVector1; // not well-understood yet
        [FieldOffset(0x20), Obsolete("Use LayerAnimationContainers instead.")] public StdVector<Pointer<ResourceHandle>> PapVector2;
        [FieldOffset(0x38), Obsolete("Use LayerAnimationContainers instead.")] public StdVector<Pointer<ResourceHandle>> PapVector3;
        // One layer for the main skeleton, one layer for the face
        [FieldOffset(0x8), FixedSizeArray] internal FixedSizeArray2<SkeletonLayerAnimationContainer> _layerAnimationContainers;
        [FieldOffset(0xF8)] public ResourceHandle* AnimationExchangeTable;
    }

    [StructLayout(LayoutKind.Explicit, Size = 0x78)]
    public partial struct SkeletonLayerAnimationContainer {
        [FieldOffset(0x00)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> CommonAnimationPacks;
        [FieldOffset(0x18)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> WeaponDependentAnimationPacks;
        [FieldOffset(0x30)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> TransientAnimationPacks;
        [FieldOffset(0x48)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> MountAnimationPacks;
        [FieldOffset(0x60)] public StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool> OrnamentAnimationPacks;

        public Span<StdVector<Pointer<PartialAnimationPackResourceHandle>, MemoryPool>> AllAnimationPackVectors => MemoryMarshal.CreateSpan(ref CommonAnimationPacks, 5);
    }

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 0xE0)]
    public partial struct SlotStagingArea {
        [FieldOffset(0x08)] public ModelResourceHandle* ModelResourceHandle;
        [FieldOffset(0x18), FixedSizeArray] internal FixedSizeArray10<Pointer<MaterialResourceHandle>> _materialResourceHandles;
        [FieldOffset(0x68)] public MaterialResourceHandle* SkinMaterialResourceHandle;
        [FieldOffset(0xD0)] public StagingAreaFlags Flags;
    }

    /// <summary>
    /// An animation pack that can be arbitrarily loaded and unloaded at any time.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 0x20)]
    public struct TransientAnimationPack {
        [FieldOffset(0x00)] public uint SelfHash;
        [FieldOffset(0x04)] public uint PapNameHash;
        [FieldOffset(0x08)] public uint AnimationModelId;
        [FieldOffset(0x0C)] public uint AnimationVariant;
        [FieldOffset(0x10)] public WeaponTypeCode PrimaryWeaponType;
        [FieldOffset(0x14)] public WeaponTypeCode SecondaryWeaponType;
        [FieldOffset(0x18)] public AnimationPackCategory AnimationPackCategory;
    }

    [Flags]
    public enum StateFlag : ulong {
        Stealth = 1UL << 4,
        VisorToggled = 1UL << 6,
        VisorChanging = 1UL << 7,
        ShadowsDisabled = 1UL << 12,
        HasUmbrella = 1UL << 16,
        ReaperEyes = 1UL << 24,
        VieraEarsHidden = 1UL << 31,
        VieraEarsChanging = 1UL << 32
    }

    public enum ModelType : byte {
        Human = 1,
        DemiHuman = 2,
        Monster = 3,
        Weapon = 4,
    }

    [Flags]
    public enum StagingAreaFlags : uint {
        HasModel = 1u << 1,
        HasMaterials = 1u << 3,
    }
}
