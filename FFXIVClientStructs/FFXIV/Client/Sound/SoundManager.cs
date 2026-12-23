using FFXIVClientStructs.FFXIV.Client.System.Resource;
using FFXIVClientStructs.FFXIV.Client.System.Resource.Handle;
using Thread = FFXIVClientStructs.FFXIV.Client.System.Threading.Thread;

namespace FFXIVClientStructs.FFXIV.Client.Sound;

// Client::Sound::SoundManager
//   Client::System::Resource::ResourceEventListener
//   Client::System::Threading::Thread
/// <summary>
/// This class is the low level handler for sound related functions and abstracts from the operating system.
/// The functions in this class are not intended by SE to be used directly and do not have proper checks for correct values.
/// </summary>
[GenerateInterop]
[Inherits<ResourceEventListener>, Inherits<Thread>]
[StructLayout(LayoutKind.Explicit, Size = 0x1D10)]
public unsafe partial struct SoundManager {
    [StaticAddress("48 89 35 ?? ?? ?? ?? 48 83 C4 20", 3, isPointer: true)]
    public static partial SoundManager* Instance();

    [FieldOffset(0x31)] public bool Disabled;
    [FieldOffset(0x34)] public float MasterVolume;
    /// <summary> 1.0f, set to 0.6675f by <see cref="Initialize"/> unless <see cref="Disabled"/>. Multiplied into the master volume. </summary>
    [FieldOffset(0x38)] public float ActiveVolume;
    /// <summary> The volume of each bus, indexed by <see cref="SoundBus"/>. It is the user's volume slider divided by 100. </summary>
    /// <remarks> <see cref="GetEffectiveVolume"/> multiplies this array with the four below, the mute flag of the bus and the window inactive state. </remarks>
    [FieldOffset(0x3C), FixedSizeArray] internal FixedSizeArray21<float> _volume;
    /// <summary> 1.0f. A sound command of a cutscene changes the volume of a bus with a fade, the <c>CutSceneController</c> restores the saved values when it ends. </summary>
    [FieldOffset(0x90), FixedSizeArray] internal FixedSizeArray21<float> _cutsceneVolume;
    [FieldOffset(0xE4), FixedSizeArray] internal FixedSizeArray21<float> _unkVolume3; // All are 1.0f, only written by the constructor
    [FieldOffset(0x138), FixedSizeArray] internal FixedSizeArray21<float> _unkVolume4; // All are 1.0f, only written by the constructor
    /// <summary> 1.0f. Set to 0 or 1 by <see cref="Game.ContentsReplayManager"/> during the playback of a recording, for SE, Voice, BG, Foot, PlacedNPC, TimeStretchBGM, Zingle, CommonVFX, BGEnv, Walla and Instruments. </summary>
    [FieldOffset(0x18C), FixedSizeArray] internal FixedSizeArray21<float> _replayVolume;
    [FieldOffset(0x1E0), FixedSizeArray] internal FixedSizeArray21<bool> _busMuted;
    [FieldOffset(0x1F5), FixedSizeArray, Obsolete("Renamed to BusMuteWhenWindowInactive")] internal FixedSizeArray21<bool> _busAlwaysOn;
    /// <summary>
    /// Controlled by the individual options under System Configuration -&gt; Sound -&gt; Play sounds when window is not active.<br/>
    /// Only used when <see cref="MuteSoundsWhenWindowInactive"/> is <see langword="false"/>.
    /// </summary>
    /// <remarks> Index is <see cref="SoundBus"/>. </remarks>
    [FieldOffset(0x1F5), FixedSizeArray] internal FixedSizeArray21<bool> _busMuteWhenWindowInactive;

    [FieldOffset(0x220)] public SoundDataMemory* SoundDataPool; // This points to +8 bytes into the allocated memory.
    [FieldOffset(0x228)] public SoundData* InactiveSoundDataListHead;
    [FieldOffset(0x230)] public SoundData* ActiveSoundDataListHead;

    [FieldOffset(0x24A), Obsolete("Renamed to MuteSoundsWhenWindowInactive.")] public bool PlaySoundsWhenWindowInactive;
    /// <summary> Controlled by System Configuration -&gt; Sound -&gt; Play sounds when window is not active. </summary>
    /// <remarks> Inverted value of config option <c>IsSoundAlways</c>. </remarks>
    [FieldOffset(0x24A)] public bool MuteSoundsWhenWindowInactive;
    /// <summary> Controlled by System Configuration -&gt; Sound -&gt; Volume Settings -&gt; Master Volume (the mute toggle). </summary>
    /// <remarks> Value of config option <c>IsSndMaster</c>. </remarks>
    [FieldOffset(0x24B)] public bool IsSndMaster;
    [FieldOffset(0x24C)] public bool WindowInactive;

    [FieldOffset(0x320)] public SoundData* WeatherSoundData;
    [FieldOffset(0x328), CExporterTypeForce("CRITICAL_SECTION", true)] public CriticalSection CriticalSection;
    // Red: System sounds
    // Green: Sound effects, ambient noises, voices, instruments
    // Blue: Music
    [FieldOffset(0x360), FixedSizeArray] internal FixedSizeArray256<float> _FFTRed1;
    [FieldOffset(0x760), FixedSizeArray] internal FixedSizeArray256<float> _FFTRed2;
    [FieldOffset(0xB60), FixedSizeArray] internal FixedSizeArray256<float> _FFTGreen1;
    [FieldOffset(0xF60), FixedSizeArray] internal FixedSizeArray256<float> _FFTGreen2;
    [FieldOffset(0x1360), FixedSizeArray] internal FixedSizeArray256<float> _FFTBlue1;
    [FieldOffset(0x1760), FixedSizeArray] internal FixedSizeArray256<float> _FFTBlue2;

    [FieldOffset(0x1BE8)] public float OrchestrionPosX;
    [FieldOffset(0x1BEC)] public float OrchestrionPosY;
    [FieldOffset(0x1BF0)] public float OrchestrionPosZ;
    [FieldOffset(0x1BF4), FixedSizeArray(isString: true)] internal FixedSizeArray260<byte> _orchestrionPath;

    /// <summary> Called once by <c>Framework.Setup</c> after the constructor. </summary>
    /// <param name="initializeDriver">Initializes the sound driver with <paramref name="driverConfig"/>.</param>
    /// <param name="driverConfig">The config text of the driver. When null, a default one is formatted with the track counts of the buses.</param>
    [MemberFunction("48 89 5C 24 10 55 56 57 41 56 41 57 48 8D AC 24 B0 FA FF FF")]
    public partial void Initialize(bool initializeDriver, CStringPointer driverConfig);

    /// <summary>
    /// Calculates effective volume: the five volume arrays multiplied for the bus. The result is 0 if the mute flag of the bus is set, or if
    /// <see cref="WindowInactive"/> is set and either <see cref="PlaySoundsWhenWindowInactive"/> or the entry of the bus in the array at 0x1F5 is set.
    /// The game sets the result as the volume of the <c>Bus</c> of the category.
    /// </summary>
    /// <param name="bus">The specific sound bus. This is different from the buses visible to the user</param>
    /// <returns>Volume in the ange 0-1</returns>
    [MemberFunction("F3 0F 10 0D ?? ?? ?? ?? 48 63 C2")]
    public partial float GetEffectiveVolume(SoundBus bus);

    /// <summary>
    /// Sets bus volume
    /// </summary>
    /// <param name="bus">The specific sound bus. This is different from the buses visible to the user</param>
    /// <param name="volume">Volume in the ange 0-1</param>
    /// <param name="p3">unknown</param>
    [MemberFunction("E8 ?? ?? ?? ?? FF C7 ?? ?? 75 ?? EB")]
    public partial void SetVolume(SoundBus bus, float volume, int p3 = 100);

    /// <summary> Sets the entry of <see cref="CutsceneVolume"/> for the bus and applies the volume of the bus. </summary>
    /// <param name="bus">The bus.</param>
    /// <param name="volume">A negative value keeps the current entry and only applies the volume.</param>
    /// <param name="fadeTicks">The duration of the fade to the new volume.</param>
    [MemberFunction("85 D2 0F 84 ?? ?? ?? ?? 4C 8B DC 49 89 5B 08 45 89 4B 20 F3 0F 11 54 24 18 57 48 81 EC 80 00 00 00 48 63 DA 48 8B F9 83 FB 15 0F 8D ?? ?? ?? ?? 0F 57 C0")]
    public partial void SetCutsceneVolume(SoundBus bus, float volume, int fadeTicks);

    /// <summary> Sets <see cref="ReplayVolume"/> for its buses and applies their volumes. </summary>
    [MemberFunction("48 8B C4 48 89 58 08 48 89 78 18 55 48 8D 68 A1 48 81 EC A0 00 00 00")]
    public partial void SetReplayVolume(float volume);

    [MemberFunction("48 89 5C 24 ?? 57 48 83 EC 20 80 79 31 00 0F B6 FA 48 8B D9 75 2B")]
    public partial void SetMasterEnabled(bool enabled);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 8B D6")] // someone should find a better sig for this
    public partial void SetBgmEnabled(bool enabled);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 8B D6")]
    public partial void SetSoundEffectsEnabled(bool enabled);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 8B D6")]
    public partial void SetVoiceEnabled(bool enabled);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 8B D6")]
    public partial void SetSystemEnabled(bool enabled);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 83 FE ?? 0F 94 C2 E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 8B D6")]
    public partial void SetEnvironmentEnabled(bool enabled);

    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? 49 8B 89 ?? ?? ?? ?? 8B D6")]
    public partial void SetPerfomEnabled(bool enabled);

    /// <summary>
    /// Plays a sound from an .scd file.
    /// </summary>
    /// <param name="path">The path to the scd file.</param>
    /// <param name="volume">The volume.</param>
    /// <param name="fadeInDuration">The fade in duration.</param>
    /// <param name="posX">X-Position of the source.</param>
    /// <param name="posY">Y-Position of the source.</param>
    /// <param name="posZ">Z-Position of the source.</param>
    /// <param name="speed">The playback speed.</param>
    /// <param name="a9"></param>
    /// <param name="soundNumber">The number of the sound in the scd.</param>
    /// <param name="autoRelease">If set to <see langword="true"/>, the SoundData entry will automatically be released after playback. Otherwise it stays active so it can be reused and has to be stopped manually.<br/>Note: There can only be up to 256 SoundData entries!</param>
    /// <param name="volumeCategory">The volume category. Depending on the category, ConfigOptions may influence the volume.</param>
    /// <param name="a13"></param>
    /// <param name="midiNote">The MIDI note that should be played.</param>
    /// <param name="a15"></param>
    /// <param name="defaultFadeOut">Whether to use the default fade out duration of 10 seconds.</param>
    /// <param name="isPositional">If the sound is coming from a position.</param>
    /// <param name="a18"></param>
    /// <returns>A pointer to the acquired SoundData.</returns>
    [MemberFunction("E8 ?? ?? ?? ?? 83 FB ?? 41 BF"), GenerateStringOverloads]
    public partial SoundData* PlaySound( // Actions, Movement, Instruments.. kinda everything
        CStringPointer path,
        float volume, // default: 1.0f
        uint fadeInDuration, // default: 0
        float posX, // default: 0.0f
        float posY, // default: 0.0f
        float posZ, // default: 0.0f
        float speed, // default: 1.0f
        int a9, // default: 0 - Priority?
        uint soundNumber, // default: 0
        bool autoRelease, // default: true
        SoundVolumeCategory volumeCategory, // default: SoundVolumeCategory.BypassVolumeRules
        bool a13, // default: false
        int midiNote, // default: -1
        bool a15, // default: false
        bool defaultFadeOut, // default: false, FadeOutDuration = 10.0
        bool isPositional, // default: true
        bool a18); // default: false

    [MemberFunction("E8 ?? ?? ?? ?? 48 85 C0 74 ?? 48 89 43 ?? 48 8B 4B ?? 48 85 C9 74 ?? ?? ?? ?? FF 50 ?? 84 C0 75"), GenerateStringOverloads]
    public partial SoundData* PlayClipSound( // Cutscene Vo (Preloading?!), VFX
        CStringPointer path,
        float volume,
        uint fadeInDuration,
        float posX,
        float posY,
        float posZ,
        float playbackSpeed,
        int a9, // Priority?
        uint soundNumber,
        bool autoRelease,
        bool a12);

    [MemberFunction("E8 ?? ?? ?? ?? 48 8B AC 24 ?? ?? ?? ?? 48 89 43")]
    public partial SoundData* PlayLayoutSound(SoundResourceHandle* resourceHandle, SoundLayoutOptions* options, ushort size); // Env

    [MemberFunction("E8 ?? ?? ?? ?? 48 89 43 ?? 48 8B C8 48 85 C0 74 ?? 80 7B ?? 00"), GenerateStringOverloads]
    public partial SoundData* PlayBGMSound(CStringPointer path); // BGM

    [MemberFunction("E8 ?? ?? ?? ?? 48 89 47 ?? 89 5F ?? 48 8B 9C 24"), GenerateStringOverloads]
    public partial SoundData* PlayGAYATitleSound(CStringPointer path, float volume, uint fadeInDuration); // GAYA, Title

    [MemberFunction("48 89 6C 24 ?? 56 48 83 EC ?? 80 79 ?? 00 48 8B EA"), GenerateStringOverloads]
    public partial SoundData* PlayOrchestrionSound(CStringPointer path, float posX, float posY, float posZ, bool enableFadeIn); // Orchestrion

    [MemberFunction("E8 ?? ?? ?? ?? 48 0F BE 46 ?? 41 B1"), GenerateStringOverloads]
    public partial SoundData* PlaySystemSound(CStringPointer path, float volume, uint soundNumber, uint fadeInDuration, bool autoRelease, SoundVolumeCategory volumeCategory); // UI

    [MemberFunction("E8 ?? ?? ?? ?? 48 89 43 ?? 48 8D 8D"), GenerateStringOverloads]
    public partial SoundData* PlayMovieSound(CStringPointer path, float volume, uint soundNumber, uint fadeInDuration, bool autoRelease); // Movies

    [MemberFunction("E8 ?? ?? ?? ?? 48 8B CB 48 8B F8 FF 15 ?? ?? ?? ?? EB"), GenerateStringOverloads]
    public partial SoundData* PlayCutsceneVoSound(CStringPointer path); // Cutscene Vo

    /// <remarks> Uses <see cref="WeatherSoundData"/> field. </remarks>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8D 5F ?? BE ?? ?? ?? ?? ?? ?? ?? 48 85 C9 74 ?? 4C 39 77"), GenerateStringOverloads]
    public partial void PlayWeatherSound(CStringPointer path, uint fadeDuration);

    /// <summary>
    /// Takes a <see cref="SoundData"/> instance from this manager's free list and moves it to the playing list.
    /// </summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B D8 48 85 C0 0F 84 ?? ?? ?? ?? 44 0F B6 74 24")]
    public partial SoundData* AcquireSoundData();

    /// <summary>
    /// Returns a <see cref="SoundData"/> instance to this manager's free list from the playing list.
    /// </summary>
    [MemberFunction("E8 ?? ?? ?? ?? 33 C0 EB 77")]
    public partial void ReleaseSoundData(SoundData* soundData);

    [GenerateInterop]
    [StructLayout(LayoutKind.Explicit, Size = 256 * 0xD0)]
    public partial struct SoundDataMemory {
        [FieldOffset(0), FixedSizeArray] internal FixedSizeArray256<SoundData> _entries;
    }
}

[StructLayout(LayoutKind.Explicit, Size = 0x30)]
public unsafe partial struct ClipSoundManager {
    [FieldOffset(0x00)] public SoundManager* SoundManager;
    [FieldOffset(0x08), CExporterTypeForce("CRITICAL_SECTION", true)] public CriticalSection CriticalSection;
}

/// <remarks> All busses use 44100 Hz sampling rate. </remarks>
public enum SoundBus {
    /// <remarks>  2 Tracks, 2D </remarks>
    Music = 1,
    /// <remarks> 20 Tracks, 3D </remarks>
    SE = 2,
    /// <remarks>  5 Tracks, 3D </remarks>
    Voice = 3,
    /// <remarks>  5 Tracks, 2D </remarks>
    System = 4,
    /// <remarks> 12 Tracks, 3D </remarks>
    BG = 5,
    /// <remarks> 15 Tracks, 3D </remarks>
    Foot = 6,
    /// <remarks>  5 Tracks, 3D </remarks>
    PlacedNPC = 7,
    /// <remarks>  2 Tracks, 2D </remarks>
    TimeStretchBGM = 8,
    /// <remarks>  2 Tracks, 2D </remarks>
    Zingle = 9,
    /// <remarks>  8 Tracks, 3D </remarks>
    CommonVFX = 10,
    /// <remarks>  4 Tracks, 3D </remarks>
    BGEnv = 11,
    /// <remarks>  2 Tracks, 3D </remarks>
    Walla = 12,
    /// <remarks>  2 Tracks, 2D </remarks>
    Movie = 13,
    /// <remarks> 28 Tracks, 3D </remarks>
    Unknown0 = 14,
    /// <remarks>  4 Tracks, 3D </remarks>
    Unknown1 = 15,
    /// <remarks>  2 Tracks, 3D </remarks>
    Orchestrion = 16,
    /// <remarks> 16 Tracks, 3D </remarks>
    Instruments = 17,
    /// <remarks>  4 Tracks, 2D </remarks>
    Vibration = 18,
    /// <remarks> 12 Tracks, 3D </remarks>
    Housing = 19,
    /// <remarks>  2 Tracks, 3D </remarks>
    RandomWind = 20,
}

public enum SoundVolumeCategory {
    /// <remarks> Modifies volume based on ConfigOption.SoundPlayer </remarks>
    Player = 0,
    /// <remarks> Modifies volume based on ConfigOption.SoundParty </remarks>
    Party = 1,
    /// <remarks> Modifies volume based on ConfigOption.SoundOther </remarks>
    Other = 2,
    Unk3 = 3, // Enemy?
    Unk4 = 4, // Enemy Player?
    /// <remarks> Won't load/play the sound at all. </remarks>
    NoPlay = 5,
    /// <remarks> Does not modify volume, always plays. For example, sounds in Cutscenes. </remarks>
    BypassVolumeRules = 6,
}
