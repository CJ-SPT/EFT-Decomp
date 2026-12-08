// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.AmbientSubsystem;
using Audio.RadioSystem;
using CommonAssets.Scripts.Cutscenes;
using EFT;
using EFT.Airdrop;
using EFT.BufferZone;
using EFT.Game.Spawning;
using EFT.GameTriggers;
using EFT.Hideout;
using EFT.Interactive;
using EFT.MovingPlatforms;
using EFT.Passcodes;
using EFT.Quests;
using EFT.SpeedTree;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

[Token(Token = "0x2000893")]
[ExecuteInEditMode]
public sealed class LocationScene : MonoBehaviour, IPreProcessHandler
{
    [Serializable]
    [Token(Token = "0x2000894")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40031FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40031FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<GameObject, bool> _003C_003E9__48_0;

        [Token(Token = "0x40031FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<GameObject, IEnumerable<ITriggerEntity>> _003C_003E9__48_1;

        [Token(Token = "0x40031FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<ITriggerEntity, bool> _003C_003E9__48_2;

        [Token(Token = "0x40031FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<MonoBehaviour, IEnumerable<IEventSoundContentChanger>> _003C_003E9__48_3;

        [Token(Token = "0x4003200")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<ITriggerEntity, bool> _003C_003E9__52_0;

        [Token(Token = "0x4003201")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<ITriggerEntity, GameObject> _003C_003E9__52_1;

        [Token(Token = "0x4003202")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<IEventSoundContentChanger, MonoBehaviour> _003C_003E9__52_2;

        [Token(Token = "0x6003CC7")]
        [Address(RVA = "0x1CF1110", Offset = "0x1CEFB10", VA = "0x181CF1110")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC7 token=0x6003CC7 RVA=0x1CF1110");
        }

        [Token(Token = "0x6003CC8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC8 token=0x6003CC8 RVA=0x6C2000");
        }

        [Token(Token = "0x6003CC9")]
        [Address(RVA = "0x1CF11B0", Offset = "0x1CEFBB0", VA = "0x181CF11B0")]
        internal bool _003CAwake_003Eb__48_0(GameObject te)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC9 token=0x6003CC9 RVA=0x1CF11B0");
        }

        [Token(Token = "0x6003CCA")]
        [Address(RVA = "0x1CF1280", Offset = "0x1CEFC80", VA = "0x181CF1280")]
        internal IEnumerable<ITriggerEntity> _003CAwake_003Eb__48_1(GameObject te)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CCA token=0x6003CCA RVA=0x1CF1280");
        }

        [Token(Token = "0x6003CCB")]
        [Address(RVA = "0x76A2A0", Offset = "0x768CA0", VA = "0x18076A2A0")]
        internal bool _003CAwake_003Eb__48_2(ITriggerEntity te)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CCB token=0x6003CCB RVA=0x76A2A0");
        }

        [Token(Token = "0x6003CCC")]
        [Address(RVA = "0x1CF12D0", Offset = "0x1CEFCD0", VA = "0x181CF12D0")]
        internal IEnumerable<IEventSoundContentChanger> _003CAwake_003Eb__48_3(MonoBehaviour cc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CCC token=0x6003CCC RVA=0x1CF12D0");
        }

        [Token(Token = "0x6003CCD")]
        [Address(RVA = "0x1CF1350", Offset = "0x1CEFD50", VA = "0x181CF1350")]
        internal bool _003CFillArraysFrom_003Eb__52_0(ITriggerEntity te)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CCD token=0x6003CCD RVA=0x1CF1350");
        }

        [Token(Token = "0x6003CCE")]
        [Address(RVA = "0x1CF13F0", Offset = "0x1CEFDF0", VA = "0x181CF13F0")]
        internal GameObject _003CFillArraysFrom_003Eb__52_1(ITriggerEntity te)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CCE token=0x6003CCE RVA=0x1CF13F0");
        }

        [Token(Token = "0x6003CCF")]
        [Address(RVA = "0x1CF1440", Offset = "0x1CEFE40", VA = "0x181CF1440")]
        internal MonoBehaviour _003CFillArraysFrom_003Eb__52_2(IEventSoundContentChanger cc)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CCF token=0x6003CCF RVA=0x1CF1440");
        }
    }

    [Serializable]
    [Token(Token = "0x2000895")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__44<T>
    {
        [Token(Token = "0x4003203")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__44<T> _003C_003E9;

        [Token(Token = "0x4003204")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<LocationScene, IEnumerable<T>> _003C_003E9__44_0;

        [Token(Token = "0x6003CD0")]
        static _003C_003Ec__44()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD0 token=0x6003CD0 RVA=unavailable");
        }

        [Token(Token = "0x6003CD1")]
        public _003C_003Ec__44()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD1 token=0x6003CD1 RVA=unavailable");
        }

        [Token(Token = "0x6003CD2")]
        internal IEnumerable<T> _003CGetAll_003Eb__44_0(LocationScene scene)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD2 token=0x6003CD2 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2000896")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__46<T>
    {
        [Token(Token = "0x4003205")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__46<T> _003C_003E9;

        [Token(Token = "0x4003206")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<LocationScene, IEnumerable<T>> _003C_003E9__46_0;

        [Token(Token = "0x6003CD3")]
        static _003C_003Ec__46()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD3 token=0x6003CD3 RVA=unavailable");
        }

        [Token(Token = "0x6003CD4")]
        public _003C_003Ec__46()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD4 token=0x6003CD4 RVA=unavailable");
        }

        [Token(Token = "0x6003CD5")]
        internal IEnumerable<T> _003CGetAllObjectsNoBehaviour_003Eb__46_0(LocationScene scene)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD5 token=0x6003CD5 RVA=unavailable");
        }
    }

    [Serializable]
    [Token(Token = "0x2000897")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__47<T>
        where T : Behaviour
    {
        [Token(Token = "0x4003207")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__47<T> _003C_003E9;

        [Token(Token = "0x4003208")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<LocationScene, IEnumerable<T>> _003C_003E9__47_0;

        [Token(Token = "0x6003CD6")]
        static _003C_003Ec__47()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD6 token=0x6003CD6 RVA=unavailable");
        }

        [Token(Token = "0x6003CD7")]
        public _003C_003Ec__47()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD7 token=0x6003CD7 RVA=unavailable");
        }

        [Token(Token = "0x6003CD8")]
        internal IEnumerable<T> _003CGetAllObjectsAndWhenISayAllIActuallyMeanIt_003Eb__47_0(LocationScene x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD8 token=0x6003CD8 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000898")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0<T>
        where T : Behaviour
    {
        [Token(Token = "0x4003209")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool withDisabled;

        [Token(Token = "0x400320A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<T, bool> _003C_003E9__1;

        [Token(Token = "0x6003CD9")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CD9 token=0x6003CD9 RVA=unavailable");
        }

        [Token(Token = "0x6003CDA")]
        internal IEnumerable<T> _003CGetAllObjects_003Eb__0(LocationScene scene)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CDA token=0x6003CDA RVA=unavailable");
        }

        [Token(Token = "0x6003CDB")]
        internal bool _003CGetAllObjects_003Eb__1(T obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CDB token=0x6003CDB RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000899")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass52_0
    {
        [Token(Token = "0x400320B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Scene scene;
    }

    [Token(Token = "0x200089A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass54_0
    {
        [Token(Token = "0x400320C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Scene scene;

        [Token(Token = "0x6003CDC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass54_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CDC token=0x6003CDC RVA=0x6C2000");
        }

        [Token(Token = "0x6003CDD")]
        [Address(RVA = "0x1CF14C0", Offset = "0x1CEFEC0", VA = "0x181CF14C0")]
        internal bool _003CFillTreeWinds_003Eb__0(TreeWind x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CDD token=0x6003CDD RVA=0x1CF14C0");
        }
    }

    [Token(Token = "0x200089B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_0<T>
    {
        [Token(Token = "0x400320D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public bool includeInactive;

        [Token(Token = "0x6003CDE")]
        public _003C_003Ec__DisplayClass55_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CDE token=0x6003CDE RVA=unavailable");
        }

        [Token(Token = "0x6003CDF")]
        internal IEnumerable<T> _003CFindAllObjectsOnScene_003Eb__0(GameObject x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CDF token=0x6003CDF RVA=unavailable");
        }
    }

    [Token(Token = "0x40031D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public StaticLoot[] StaticLoot;

    [Token(Token = "0x40031D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public LootableContainer[] LootableContainers;

    [Token(Token = "0x40031D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public WorldInteractiveObject[] WorldInteractiveObjects;

    [Token(Token = "0x40031D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public ISyncAble[] SyncAbles;

    [Token(Token = "0x40031D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public ControlledLampGroup[] ControlledLampGroups;

    [Token(Token = "0x40031D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public GameObject[] TriggerEntities;

    [Token(Token = "0x40031D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public NavMeshDoorLink[] NavMeshLinks;

    [Token(Token = "0x40031DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public SpawnPointMarker[] SpawnPointMarkers;

    [Token(Token = "0x40031DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public BotZone[] BotZones;

    [Token(Token = "0x40031DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public ExfiltrationPoint[] ExfiltrationPoints;

    [Token(Token = "0x40031DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public AIPlaceInfo[] AIPlaceInfos;

    [Token(Token = "0x40031DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public StationaryWeapon[] StationaryWeapons;

    [Token(Token = "0x40031DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public MovingPlatform[] MovingPlatforms;

    [Token(Token = "0x40031E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public BorderZone[] BorderZones;

    [Token(Token = "0x40031E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public BaseRestrictableZone[] RestrictableZones;

    [Token(Token = "0x40031E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public LampController[] Lamps;

    [Token(Token = "0x40031E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public WindowBreaker[] Windows;

    [Token(Token = "0x40031E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public SynchronizableObject[] SynchronizableObjects;

    [Token(Token = "0x40031E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public AirdropPoint[] AirdropPoints;

    [Token(Token = "0x40031E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public BufferZoneContainer[] BufferZoneContainers;

    [Token(Token = "0x40031E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public TransitPoint[] TransitPoints;

    [Token(Token = "0x40031E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public LocationOrigin[] LocationOrigins;

    [Token(Token = "0x40031E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public EventObject[] EventObjects;

    [Token(Token = "0x40031EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public FlameDamageTrigger[] FlameDamages;

    [Token(Token = "0x40031EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public EventEnvironment[] EventEnvironments;

    [Token(Token = "0x40031EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public SeasonEnvironment[] SeasonEnvironments;

    [Token(Token = "0x40031ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public QuestLocationObject[] QuestObjects;

    [Token(Token = "0x40031EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public PasscodeTerminal[] PasscodeTerminals;

    [Token(Token = "0x40031EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public HintGroup[] HintGroups;

    [Token(Token = "0x40031F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public CutsceneObjects[] CutsceneObjects;

    [Token(Token = "0x40031F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public HideoutController[] AreasControllers;

    [Token(Token = "0x40031F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public AudioSource[] AudioSources;

    [Token(Token = "0x40031F3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public ClientBroadcastPlayer[] BroadcastPlayers;

    [Token(Token = "0x40031F4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public MonoBehaviour[] EventSoundContentChangers;

    [Token(Token = "0x40031F5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public RaidDialogEntryPoint[] RaidDialogEntryPoints;

    [Token(Token = "0x40031F6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [HideInInspector]
    public TreeWind[] treeWinds;

    [Token(Token = "0x40031F7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [HideInInspector]
    public TreeWind.Settings[] treeWindSettingsPresets;

    [Token(Token = "0x40031F8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly List<LocationScene> LoadedScenes;

    [Token(Token = "0x40031F9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    public static readonly List<Collider> DoorsCollisionColliders;

    [Token(Token = "0x40031FA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private readonly Dictionary<Type, Array> _typeToContainer;

    [Token(Token = "0x170009CF")]
    private int CachedTreeWinds
    {
        [Token(Token = "0x6003CB5")]
        [Address(RVA = "0x1CCF970", Offset = "0x1CCE370", VA = "0x181CCF970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB5 token=0x6003CB5 RVA=0x1CCF970"); }
    }

    [Token(Token = "0x6003CB6")]
    private void Register<T>(T[] array)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB6 token=0x6003CB6 RVA=unavailable");
    }

    [Token(Token = "0x6003CB7")]
    private T[] GetObjects<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB7 token=0x6003CB7 RVA=unavailable");
    }

    [Token(Token = "0x6003CB8")]
    public static IEnumerable<T> GetAll<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB8 token=0x6003CB8 RVA=unavailable");
    }

    [Token(Token = "0x6003CB9")]
    public static IEnumerable<T> GetAllObjects<T>(bool withDisabled = false)
        where T : Behaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CB9 token=0x6003CB9 RVA=unavailable");
    }

    [Token(Token = "0x6003CBA")]
    public static IEnumerable<T> GetAllObjectsNoBehaviour<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CBA token=0x6003CBA RVA=unavailable");
    }

    [Token(Token = "0x6003CBB")]
    public static IEnumerable<T> GetAllObjectsAndWhenISayAllIActuallyMeanIt<T>()
        where T : Behaviour
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CBB token=0x6003CBB RVA=unavailable");
    }

    [Token(Token = "0x6003CBC")]
    [Address(RVA = "0x1CCF990", Offset = "0x1CCE390", VA = "0x181CCF990")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CBC token=0x6003CBC RVA=0x1CCF990");
    }

    [Token(Token = "0x6003CBD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CheckOnNull(Type type, Behaviour[] objects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CBD token=0x6003CBD RVA=0x6C2000");
    }

    [Token(Token = "0x6003CBE")]
    [Address(RVA = "0x1CD0CA0", Offset = "0x1CCF6A0", VA = "0x181CD0CA0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CBE token=0x6003CBE RVA=0x1CD0CA0");
    }

    [Token(Token = "0x6003CBF")]
    [Address(RVA = "0x1CD0D30", Offset = "0x1CCF730", VA = "0x181CD0D30")]
    public void FillArrays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CBF token=0x6003CBF RVA=0x1CD0D30");
    }

    [Token(Token = "0x6003CC0")]
    [Address(RVA = "0x1CD0D70", Offset = "0x1CCF770", VA = "0x181CD0D70")]
    public void FillArraysFrom(Scene scene)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC0 token=0x6003CC0 RVA=0x1CD0D70");
    }

    [Token(Token = "0x6003CC1")]
    [Address(RVA = "0x1CD25C0", Offset = "0x1CD0FC0", VA = "0x181CD25C0", Slot = "4")]
    public void OnPreProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC1 token=0x6003CC1 RVA=0x1CD25C0");
    }

    [Token(Token = "0x6003CC2")]
    [Address(RVA = "0x1CD25D0", Offset = "0x1CD0FD0", VA = "0x181CD25D0")]
    private void FillTreeWinds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC2 token=0x6003CC2 RVA=0x1CD25D0");
    }

    [Token(Token = "0x6003CC3")]
    private static T[] FindAllObjectsOnScene<T>(ref Scene scene, bool includeInactive = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC3 token=0x6003CC3 RVA=unavailable");
    }

    [Token(Token = "0x6003CC4")]
    [Address(RVA = "0x1CD2EF0", Offset = "0x1CD18F0", VA = "0x181CD2EF0")]
    public LocationScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC4 token=0x6003CC4 RVA=0x1CD2EF0");
    }

    [Token(Token = "0x6003CC5")]
    [Address(RVA = "0x1CD2FF0", Offset = "0x1CD19F0", VA = "0x181CD2FF0")]
    static LocationScene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC5 token=0x6003CC5 RVA=0x1CD2FF0");
    }

    [Token(Token = "0x6003CC6")]
    [CompilerGenerated]
    private static T[] _003CFillArraysFrom_003Eg__FindObjects_007C52_3<T>(
        bool includeInactive = true,
        ref _003C_003Ec__DisplayClass52_0 P_1
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003CC6 token=0x6003CC6 RVA=unavailable");
    }
}
