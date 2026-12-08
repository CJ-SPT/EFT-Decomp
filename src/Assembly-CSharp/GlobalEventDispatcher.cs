// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.GlobalEvents.ArtilleryShellingEcents;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.SynchronizableObjects;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000828")]
public class GlobalEventDispatcher : Singleton<GlobalEventDispatcher>
{
    [Token(Token = "0x2000829")]
    public delegate void ArtilleryDelegate(string zoneId, Vector3 position, float radius);

    [Token(Token = "0x200082A")]
    public delegate void ArtilleryTimerDelegate(Vector3 position, float radius, float delay);

    [Token(Token = "0x200082B")]
    public delegate void GestusDelegate(BotReceiverGestus data);

    [Token(Token = "0x200082C")]
    public delegate void QETiltDelegate(IPlayer player);

    [Token(Token = "0x200082D")]
    public delegate void HardAimDelegate(IPlayer player, bool status);

    [Token(Token = "0x200082E")]
    public delegate void ThrowItemDelegate(LootItem item);

    [Token(Token = "0x200082F")]
    public delegate void TakeItemDelegate(LootItem item);

    [Token(Token = "0x2000830")]
    public delegate void GrenadeExplosive(
        Vector3 position,
        int playerRaidIDWhoThrew,
        bool isSmoke,
        float smokeRadius,
        float smokeLifeTime,
        int throwableId
    );

    [Token(Token = "0x2000831")]
    public delegate void RocketExplosive(Vector3 position, int playerRaidIDWhoThrew);

    [Token(Token = "0x2000832")]
    public delegate void GrenadeThrow(Grenade grenade, Vector3 position, Vector3 force, float mass);

    [Token(Token = "0x2000833")]
    public delegate void KillDelegate(IPlayer killer, IPlayer target);

    [Token(Token = "0x2000834")]
    public delegate void PoseChangedDelegate(IPlayer player, int pose);

    [Token(Token = "0x2000835")]
    public delegate void PlayerHealingDelegate(IPlayer player);

    [Token(Token = "0x2000836")]
    public delegate void OnLootSpawnDelegate(IList<Vector3> lootPositions);

    [Token(Token = "0x2000837")]
    public class PhraseDelegateInfo
    {
        [Token(Token = "0x4002FC3")]
        [FieldOffset(Offset = "0x10")]
        public IPlayer PlayerRequester;

        [Token(Token = "0x4002FC4")]
        [FieldOffset(Offset = "0x18")]
        public EPhraseTrigger phrase;

        [Token(Token = "0x4002FC5")]
        [FieldOffset(Offset = "0x1C")]
        private bool _canUse;

        [Token(Token = "0x4002FC6")]
        [FieldOffset(Offset = "0x1D")]
        private bool _isCalculated;

        [Token(Token = "0x4002FC7")]
        [FieldOffset(Offset = "0x20")]
        public int UsedTimes;

        [Token(Token = "0x17000978")]
        public bool CanUse
        {
            [Token(Token = "0x6003A74")]
            [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
            get
            {
                // Reimplemented token=0x06003A74 nativeRVA=0x804E80.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._canUse;
            }
        }

        [Token(Token = "0x6003A75")]
        [Address(RVA = "0x1CA5620", Offset = "0x1CA4020", VA = "0x181CA5620")]
        public bool CalcChanceByLoyalty()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A75 token=0x6003A75 RVA=0x1CA5620");
        }

        [Token(Token = "0x6003A76")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PhraseDelegateInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A76 token=0x6003A76 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000838")]
    public delegate void PhraseDelegate(PhraseDelegateInfo info);

    [Token(Token = "0x2000839")]
    public delegate void BeingHitActionDelegate(DamageInfo damageInfo, Player victim);

    [Token(Token = "0x200083A")]
    public delegate void PlantTripwireDelegate(TripwireSynchronizableObject throwWeap, Vector3 position);

    [Token(Token = "0x200083B")]
    public delegate void SoundDelegate(IPlayer player, Vector3 position, float power, AISoundType type);

    [Token(Token = "0x200083C")]
    public delegate void DeactivatTripwireDelegate(TripwireSynchronizableObject throwWear);

    [Token(Token = "0x200083D")]
    public delegate void FlareDelegate(IPlayer player, Vector3 position, AmmoTemplate ammoTemplate);

    [Token(Token = "0x200083E")]
    public delegate void WorldInteractiveObjectDelegate(string doorId, Vector3 position);

    [Serializable]
    [Token(Token = "0x200083F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4002FC8")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4002FC9")]
        [FieldOffset(Offset = "0x8")]
        public static Action<int, WorldInteractiveObject> _003C_003E9__0_2;

        [Token(Token = "0x6003A93")]
        [Address(RVA = "0x1CA6150", Offset = "0x1CA4B50", VA = "0x181CA6150")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A93 token=0x6003A93 RVA=0x1CA6150");
        }

        [Token(Token = "0x6003A94")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A94 token=0x6003A94 RVA=0x6C2000");
        }

        [Token(Token = "0x6003A95")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__0_2(int i, WorldInteractiveObject o)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A95 token=0x6003A95 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4002FA0")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private SoundDelegate m_OnSoundPlayed;

    [Token(Token = "0x4002FA1")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private KillDelegate m_OnKill;

    [Token(Token = "0x4002FA2")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private HardAimDelegate m_OnHardAimDelegate;

    [Token(Token = "0x4002FA3")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private GrenadeThrow m_OnGrenadeThrow;

    [Token(Token = "0x4002FA4")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private QETiltDelegate m_OnQETilt;

    [Token(Token = "0x4002FA5")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private GrenadeExplosive m_OnGrenadeExplosive;

    [Token(Token = "0x4002FA6")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private RocketExplosive m_OnRocketExplosive;

    [Token(Token = "0x4002FA7")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action<Vector3> m_OnBodyBotDead;

    [Token(Token = "0x4002FA8")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Action<Locomotive.ETravelState> m_OnTrainCome;

    [Token(Token = "0x4002FA9")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private PhraseDelegate m_OnPhraseSay;

    [Token(Token = "0x4002FAA")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private FlareDelegate m_OnFlareDelegate;

    [Token(Token = "0x4002FAB")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private PlantTripwireDelegate m_OnPlantTripwire;

    [Token(Token = "0x4002FAC")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private DeactivatTripwireDelegate m_OnDeactivateTripwire;

    [Token(Token = "0x4002FAD")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private BeingHitActionDelegate m_OnBeingHit;

    [Token(Token = "0x4002FAE")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private GestusDelegate m_OnGestusShow;

    [Token(Token = "0x4002FAF")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private WorldInteractiveObjectDelegate m_OnInteractObject;

    [Token(Token = "0x4002FB0")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private ArtilleryDelegate m_OnArtilleryStart;

    [Token(Token = "0x4002FB1")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private ArtilleryDelegate m_OnArtilleryEnd;

    [Token(Token = "0x4002FB2")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private ArtilleryTimerDelegate m_OnArtilleryStartWithTimer;

    [Token(Token = "0x4002FB3")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private PoseChangedDelegate m_OnPoseChanged;

    [Token(Token = "0x4002FB4")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private PlayerHealingDelegate m_OnPlayerHealing;

    [Token(Token = "0x4002FB5")]
    [FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private OnLootSpawnDelegate m_OnLootSpawn;

    [Token(Token = "0x4002FB6")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<TripwireSynchronizableObject> m_OnTripwireChangeState;

    [Token(Token = "0x4002FB7")]
    [FieldOffset(Offset = "0xC8")]
    [CompilerGenerated]
    private Action<string> m_OnPlayerComeToPlace;

    [Token(Token = "0x4002FB8")]
    [FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private Action<string> m_OnEvent;

    [Token(Token = "0x4002FB9")]
    [FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private Action<int> m_OnExitActivated;

    [Token(Token = "0x4002FBA")]
    [FieldOffset(Offset = "0xE0")]
    [CompilerGenerated]
    private Action<int, WorldInteractiveObject> m_OnDoorInteracted;

    [Token(Token = "0x4002FBB")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private Action m_OnStopBotSpawn;

    [Token(Token = "0x4002FBC")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private Action<Player> m_OnApplyLighthouseKeeperFriendlyUsecs;

    [Token(Token = "0x4002FBD")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private Action<Player> m_OnApplyLighthouseKeeperFriendlyZryachiy;

    [Token(Token = "0x4002FBE")]
    [FieldOffset(Offset = "0x100")]
    [CompilerGenerated]
    private Action<List<Player>> m_OnApplyTraderServiceBtrSupport;

    [Token(Token = "0x4002FBF")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private Action m_OnStopTraderServiceBtrSupport;

    [Token(Token = "0x4002FC0")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private Action<Player> m_OnInterruptTraderServiceBtrSupportByBetrayer;

    [Token(Token = "0x4002FC1")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private Action<Player> m_OnTerminalTransitAccessGained;

    [Token(Token = "0x4002FC2")]
    [FieldOffset(Offset = "0x120")]
    [CompilerGenerated]
    private Action<BotOwner> m_OnBotActivated;

    [Token(Token = "0x14000083")]
    public event SoundDelegate OnSoundPlayed
    {
        [Token(Token = "0x60039D3")]
        [Address(RVA = "0x1C9F240", Offset = "0x1C9DC40", VA = "0x181C9F240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D3 token=0x60039D3 RVA=0x1C9F240"); }
        [Token(Token = "0x60039D4")]
        [Address(RVA = "0x1C9F330", Offset = "0x1C9DD30", VA = "0x181C9F330")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D4 token=0x60039D4 RVA=0x1C9F330"); }
    }

    [Token(Token = "0x14000084")]
    public event KillDelegate OnKill
    {
        [Token(Token = "0x60039D5")]
        [Address(RVA = "0x1C9F420", Offset = "0x1C9DE20", VA = "0x181C9F420")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D5 token=0x60039D5 RVA=0x1C9F420"); }
        [Token(Token = "0x60039D6")]
        [Address(RVA = "0x1C9F510", Offset = "0x1C9DF10", VA = "0x181C9F510")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D6 token=0x60039D6 RVA=0x1C9F510"); }
    }

    [Token(Token = "0x14000085")]
    public event HardAimDelegate OnHardAimDelegate
    {
        [Token(Token = "0x60039D7")]
        [Address(RVA = "0x1C9F600", Offset = "0x1C9E000", VA = "0x181C9F600")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D7 token=0x60039D7 RVA=0x1C9F600"); }
        [Token(Token = "0x60039D8")]
        [Address(RVA = "0x1C9F6F0", Offset = "0x1C9E0F0", VA = "0x181C9F6F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D8 token=0x60039D8 RVA=0x1C9F6F0"); }
    }

    [Token(Token = "0x14000086")]
    public event GrenadeThrow OnGrenadeThrow
    {
        [Token(Token = "0x60039D9")]
        [Address(RVA = "0x1C9F7E0", Offset = "0x1C9E1E0", VA = "0x181C9F7E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D9 token=0x60039D9 RVA=0x1C9F7E0"); }
        [Token(Token = "0x60039DA")]
        [Address(RVA = "0x1C9F8D0", Offset = "0x1C9E2D0", VA = "0x181C9F8D0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039DA token=0x60039DA RVA=0x1C9F8D0"); }
    }

    [Token(Token = "0x14000087")]
    public event QETiltDelegate OnQETilt
    {
        [Token(Token = "0x60039DB")]
        [Address(RVA = "0x1C9F9C0", Offset = "0x1C9E3C0", VA = "0x181C9F9C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039DB token=0x60039DB RVA=0x1C9F9C0"); }
        [Token(Token = "0x60039DC")]
        [Address(RVA = "0x1C9FAB0", Offset = "0x1C9E4B0", VA = "0x181C9FAB0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039DC token=0x60039DC RVA=0x1C9FAB0"); }
    }

    [Token(Token = "0x14000088")]
    public event GrenadeExplosive OnGrenadeExplosive
    {
        [Token(Token = "0x60039DD")]
        [Address(RVA = "0x1C9FBA0", Offset = "0x1C9E5A0", VA = "0x181C9FBA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039DD token=0x60039DD RVA=0x1C9FBA0"); }
        [Token(Token = "0x60039DE")]
        [Address(RVA = "0x1C9FC90", Offset = "0x1C9E690", VA = "0x181C9FC90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039DE token=0x60039DE RVA=0x1C9FC90"); }
    }

    [Token(Token = "0x14000089")]
    public event RocketExplosive OnRocketExplosive
    {
        [Token(Token = "0x60039DF")]
        [Address(RVA = "0x1C9FD80", Offset = "0x1C9E780", VA = "0x181C9FD80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039DF token=0x60039DF RVA=0x1C9FD80"); }
        [Token(Token = "0x60039E0")]
        [Address(RVA = "0x1C9FE70", Offset = "0x1C9E870", VA = "0x181C9FE70")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E0 token=0x60039E0 RVA=0x1C9FE70"); }
    }

    [Token(Token = "0x1400008A")]
    public event Action<Vector3> OnBodyBotDead
    {
        [Token(Token = "0x60039E1")]
        [Address(RVA = "0x1C9FF60", Offset = "0x1C9E960", VA = "0x181C9FF60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E1 token=0x60039E1 RVA=0x1C9FF60"); }
        [Token(Token = "0x60039E2")]
        [Address(RVA = "0x1CA0070", Offset = "0x1C9EA70", VA = "0x181CA0070")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E2 token=0x60039E2 RVA=0x1CA0070"); }
    }

    [Token(Token = "0x1400008B")]
    public event Action<Locomotive.ETravelState> OnTrainCome
    {
        [Token(Token = "0x60039E3")]
        [Address(RVA = "0x1CA0180", Offset = "0x1C9EB80", VA = "0x181CA0180")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E3 token=0x60039E3 RVA=0x1CA0180"); }
        [Token(Token = "0x60039E4")]
        [Address(RVA = "0x1CA0290", Offset = "0x1C9EC90", VA = "0x181CA0290")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E4 token=0x60039E4 RVA=0x1CA0290"); }
    }

    [Token(Token = "0x1400008C")]
    public event PhraseDelegate OnPhraseSay
    {
        [Token(Token = "0x60039E5")]
        [Address(RVA = "0x1CA03A0", Offset = "0x1C9EDA0", VA = "0x181CA03A0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E5 token=0x60039E5 RVA=0x1CA03A0"); }
        [Token(Token = "0x60039E6")]
        [Address(RVA = "0x1CA0490", Offset = "0x1C9EE90", VA = "0x181CA0490")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E6 token=0x60039E6 RVA=0x1CA0490"); }
    }

    [Token(Token = "0x1400008D")]
    public event FlareDelegate OnFlareDelegate
    {
        [Token(Token = "0x60039E7")]
        [Address(RVA = "0x1CA0580", Offset = "0x1C9EF80", VA = "0x181CA0580")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E7 token=0x60039E7 RVA=0x1CA0580"); }
        [Token(Token = "0x60039E8")]
        [Address(RVA = "0x1CA0670", Offset = "0x1C9F070", VA = "0x181CA0670")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E8 token=0x60039E8 RVA=0x1CA0670"); }
    }

    [Token(Token = "0x1400008E")]
    public event PlantTripwireDelegate OnPlantTripwire
    {
        [Token(Token = "0x60039E9")]
        [Address(RVA = "0x1CA0760", Offset = "0x1C9F160", VA = "0x181CA0760")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039E9 token=0x60039E9 RVA=0x1CA0760"); }
        [Token(Token = "0x60039EA")]
        [Address(RVA = "0x1CA0850", Offset = "0x1C9F250", VA = "0x181CA0850")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039EA token=0x60039EA RVA=0x1CA0850"); }
    }

    [Token(Token = "0x1400008F")]
    public event DeactivatTripwireDelegate OnDeactivateTripwire
    {
        [Token(Token = "0x60039EB")]
        [Address(RVA = "0x1CA0940", Offset = "0x1C9F340", VA = "0x181CA0940")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039EB token=0x60039EB RVA=0x1CA0940"); }
        [Token(Token = "0x60039EC")]
        [Address(RVA = "0x1CA0A30", Offset = "0x1C9F430", VA = "0x181CA0A30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039EC token=0x60039EC RVA=0x1CA0A30"); }
    }

    [Token(Token = "0x14000090")]
    public event BeingHitActionDelegate OnBeingHit
    {
        [Token(Token = "0x60039ED")]
        [Address(RVA = "0x1CA0B20", Offset = "0x1C9F520", VA = "0x181CA0B20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039ED token=0x60039ED RVA=0x1CA0B20"); }
        [Token(Token = "0x60039EE")]
        [Address(RVA = "0x1CA0C10", Offset = "0x1C9F610", VA = "0x181CA0C10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039EE token=0x60039EE RVA=0x1CA0C10"); }
    }

    [Token(Token = "0x14000091")]
    public event GestusDelegate OnGestusShow
    {
        [Token(Token = "0x60039EF")]
        [Address(RVA = "0x1CA0D00", Offset = "0x1C9F700", VA = "0x181CA0D00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039EF token=0x60039EF RVA=0x1CA0D00"); }
        [Token(Token = "0x60039F0")]
        [Address(RVA = "0x1CA0E00", Offset = "0x1C9F800", VA = "0x181CA0E00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F0 token=0x60039F0 RVA=0x1CA0E00"); }
    }

    [Token(Token = "0x14000092")]
    public event WorldInteractiveObjectDelegate OnInteractObject
    {
        [Token(Token = "0x60039F1")]
        [Address(RVA = "0x1CA0F00", Offset = "0x1C9F900", VA = "0x181CA0F00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F1 token=0x60039F1 RVA=0x1CA0F00"); }
        [Token(Token = "0x60039F2")]
        [Address(RVA = "0x1CA1000", Offset = "0x1C9FA00", VA = "0x181CA1000")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F2 token=0x60039F2 RVA=0x1CA1000"); }
    }

    [Token(Token = "0x14000093")]
    public event ArtilleryDelegate OnArtilleryStart
    {
        [Token(Token = "0x60039F3")]
        [Address(RVA = "0x1CA1100", Offset = "0x1C9FB00", VA = "0x181CA1100")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F3 token=0x60039F3 RVA=0x1CA1100"); }
        [Token(Token = "0x60039F4")]
        [Address(RVA = "0x1CA1200", Offset = "0x1C9FC00", VA = "0x181CA1200")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F4 token=0x60039F4 RVA=0x1CA1200"); }
    }

    [Token(Token = "0x14000094")]
    public event ArtilleryDelegate OnArtilleryEnd
    {
        [Token(Token = "0x60039F5")]
        [Address(RVA = "0x1CA1300", Offset = "0x1C9FD00", VA = "0x181CA1300")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F5 token=0x60039F5 RVA=0x1CA1300"); }
        [Token(Token = "0x60039F6")]
        [Address(RVA = "0x1CA1400", Offset = "0x1C9FE00", VA = "0x181CA1400")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F6 token=0x60039F6 RVA=0x1CA1400"); }
    }

    [Token(Token = "0x14000095")]
    public event ArtilleryTimerDelegate OnArtilleryStartWithTimer
    {
        [Token(Token = "0x60039F7")]
        [Address(RVA = "0x1CA1500", Offset = "0x1C9FF00", VA = "0x181CA1500")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F7 token=0x60039F7 RVA=0x1CA1500"); }
        [Token(Token = "0x60039F8")]
        [Address(RVA = "0x1CA1600", Offset = "0x1CA0000", VA = "0x181CA1600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F8 token=0x60039F8 RVA=0x1CA1600"); }
    }

    [Token(Token = "0x14000096")]
    public event PoseChangedDelegate OnPoseChanged
    {
        [Token(Token = "0x60039F9")]
        [Address(RVA = "0x1CA1700", Offset = "0x1CA0100", VA = "0x181CA1700")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039F9 token=0x60039F9 RVA=0x1CA1700"); }
        [Token(Token = "0x60039FA")]
        [Address(RVA = "0x1CA1800", Offset = "0x1CA0200", VA = "0x181CA1800")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039FA token=0x60039FA RVA=0x1CA1800"); }
    }

    [Token(Token = "0x14000097")]
    public event PlayerHealingDelegate OnPlayerHealing
    {
        [Token(Token = "0x60039FB")]
        [Address(RVA = "0x1CA1900", Offset = "0x1CA0300", VA = "0x181CA1900")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039FB token=0x60039FB RVA=0x1CA1900"); }
        [Token(Token = "0x60039FC")]
        [Address(RVA = "0x1CA1A00", Offset = "0x1CA0400", VA = "0x181CA1A00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039FC token=0x60039FC RVA=0x1CA1A00"); }
    }

    [Token(Token = "0x14000098")]
    public event OnLootSpawnDelegate OnLootSpawn
    {
        [Token(Token = "0x60039FD")]
        [Address(RVA = "0x1CA1B00", Offset = "0x1CA0500", VA = "0x181CA1B00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039FD token=0x60039FD RVA=0x1CA1B00"); }
        [Token(Token = "0x60039FE")]
        [Address(RVA = "0x1CA1C00", Offset = "0x1CA0600", VA = "0x181CA1C00")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039FE token=0x60039FE RVA=0x1CA1C00"); }
    }

    [Token(Token = "0x14000099")]
    public event Action<TripwireSynchronizableObject> OnTripwireChangeState
    {
        [Token(Token = "0x60039FF")]
        [Address(RVA = "0x1CA1D00", Offset = "0x1CA0700", VA = "0x181CA1D00")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039FF token=0x60039FF RVA=0x1CA1D00"); }
        [Token(Token = "0x6003A00")]
        [Address(RVA = "0x1CA1E20", Offset = "0x1CA0820", VA = "0x181CA1E20")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A00 token=0x6003A00 RVA=0x1CA1E20"); }
    }

    [Token(Token = "0x1400009A")]
    public event Action<string> OnPlayerComeToPlace
    {
        [Token(Token = "0x6003A01")]
        [Address(RVA = "0x1CA1F40", Offset = "0x1CA0940", VA = "0x181CA1F40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A01 token=0x6003A01 RVA=0x1CA1F40"); }
        [Token(Token = "0x6003A02")]
        [Address(RVA = "0x1CA2060", Offset = "0x1CA0A60", VA = "0x181CA2060")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A02 token=0x6003A02 RVA=0x1CA2060"); }
    }

    [Token(Token = "0x1400009B")]
    public event Action<string> OnEvent
    {
        [Token(Token = "0x6003A03")]
        [Address(RVA = "0x1CA2180", Offset = "0x1CA0B80", VA = "0x181CA2180")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A03 token=0x6003A03 RVA=0x1CA2180"); }
        [Token(Token = "0x6003A04")]
        [Address(RVA = "0x1CA22A0", Offset = "0x1CA0CA0", VA = "0x181CA22A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A04 token=0x6003A04 RVA=0x1CA22A0"); }
    }

    [Token(Token = "0x1400009C")]
    public event Action<int> OnExitActivated
    {
        [Token(Token = "0x6003A05")]
        [Address(RVA = "0x1CA23C0", Offset = "0x1CA0DC0", VA = "0x181CA23C0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A05 token=0x6003A05 RVA=0x1CA23C0"); }
        [Token(Token = "0x6003A06")]
        [Address(RVA = "0x1CA24E0", Offset = "0x1CA0EE0", VA = "0x181CA24E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A06 token=0x6003A06 RVA=0x1CA24E0"); }
    }

    [Token(Token = "0x1400009D")]
    public event Action<int, WorldInteractiveObject> OnDoorInteracted
    {
        [Token(Token = "0x6003A07")]
        [Address(RVA = "0x1CA2600", Offset = "0x1CA1000", VA = "0x181CA2600")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A07 token=0x6003A07 RVA=0x1CA2600"); }
        [Token(Token = "0x6003A08")]
        [Address(RVA = "0x1CA2720", Offset = "0x1CA1120", VA = "0x181CA2720")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A08 token=0x6003A08 RVA=0x1CA2720"); }
    }

    [Token(Token = "0x1400009E")]
    public event Action OnStopBotSpawn
    {
        [Token(Token = "0x6003A09")]
        [Address(RVA = "0x1CA2840", Offset = "0x1CA1240", VA = "0x181CA2840")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A09 token=0x6003A09 RVA=0x1CA2840"); }
        [Token(Token = "0x6003A0A")]
        [Address(RVA = "0x1CA2940", Offset = "0x1CA1340", VA = "0x181CA2940")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A0A token=0x6003A0A RVA=0x1CA2940"); }
    }

    [Token(Token = "0x1400009F")]
    public event Action<Player> OnApplyLighthouseKeeperFriendlyUsecs
    {
        [Token(Token = "0x6003A0B")]
        [Address(RVA = "0x1CA2A40", Offset = "0x1CA1440", VA = "0x181CA2A40")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A0B token=0x6003A0B RVA=0x1CA2A40"); }
        [Token(Token = "0x6003A0C")]
        [Address(RVA = "0x1CA2B60", Offset = "0x1CA1560", VA = "0x181CA2B60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A0C token=0x6003A0C RVA=0x1CA2B60"); }
    }

    [Token(Token = "0x140000A0")]
    public event Action<Player> OnApplyLighthouseKeeperFriendlyZryachiy
    {
        [Token(Token = "0x6003A0D")]
        [Address(RVA = "0x1CA2C80", Offset = "0x1CA1680", VA = "0x181CA2C80")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A0D token=0x6003A0D RVA=0x1CA2C80"); }
        [Token(Token = "0x6003A0E")]
        [Address(RVA = "0x1CA2DA0", Offset = "0x1CA17A0", VA = "0x181CA2DA0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A0E token=0x6003A0E RVA=0x1CA2DA0"); }
    }

    [Token(Token = "0x140000A1")]
    public event Action<List<Player>> OnApplyTraderServiceBtrSupport
    {
        [Token(Token = "0x6003A0F")]
        [Address(RVA = "0x1CA2EC0", Offset = "0x1CA18C0", VA = "0x181CA2EC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A0F token=0x6003A0F RVA=0x1CA2EC0"); }
        [Token(Token = "0x6003A10")]
        [Address(RVA = "0x1CA2FE0", Offset = "0x1CA19E0", VA = "0x181CA2FE0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A10 token=0x6003A10 RVA=0x1CA2FE0"); }
    }

    [Token(Token = "0x140000A2")]
    public event Action OnStopTraderServiceBtrSupport
    {
        [Token(Token = "0x6003A11")]
        [Address(RVA = "0x1CA3100", Offset = "0x1CA1B00", VA = "0x181CA3100")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A11 token=0x6003A11 RVA=0x1CA3100"); }
        [Token(Token = "0x6003A12")]
        [Address(RVA = "0x1CA3200", Offset = "0x1CA1C00", VA = "0x181CA3200")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A12 token=0x6003A12 RVA=0x1CA3200"); }
    }

    [Token(Token = "0x140000A3")]
    public event Action<Player> OnInterruptTraderServiceBtrSupportByBetrayer
    {
        [Token(Token = "0x6003A13")]
        [Address(RVA = "0x1CA3300", Offset = "0x1CA1D00", VA = "0x181CA3300")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A13 token=0x6003A13 RVA=0x1CA3300"); }
        [Token(Token = "0x6003A14")]
        [Address(RVA = "0x1CA3420", Offset = "0x1CA1E20", VA = "0x181CA3420")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A14 token=0x6003A14 RVA=0x1CA3420"); }
    }

    [Token(Token = "0x140000A4")]
    public event Action<Player> OnTerminalTransitAccessGained
    {
        [Token(Token = "0x6003A15")]
        [Address(RVA = "0x1CA3540", Offset = "0x1CA1F40", VA = "0x181CA3540")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A15 token=0x6003A15 RVA=0x1CA3540"); }
        [Token(Token = "0x6003A16")]
        [Address(RVA = "0x1CA3660", Offset = "0x1CA2060", VA = "0x181CA3660")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A16 token=0x6003A16 RVA=0x1CA3660"); }
    }

    [Token(Token = "0x140000A5")]
    public event Action<BotOwner> OnBotActivated
    {
        [Token(Token = "0x6003A17")]
        [Address(RVA = "0x1CA3780", Offset = "0x1CA2180", VA = "0x181CA3780")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A17 token=0x6003A17 RVA=0x1CA3780"); }
        [Token(Token = "0x6003A18")]
        [Address(RVA = "0x1CA38A0", Offset = "0x1CA22A0", VA = "0x181CA38A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A18 token=0x6003A18 RVA=0x1CA38A0"); }
    }

    [Token(Token = "0x60039D2")]
    [Address(RVA = "0x1C9EF70", Offset = "0x1C9D970", VA = "0x181C9EF70")]
    public GlobalEventDispatcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060039D2 token=0x60039D2 RVA=0x1C9EF70");
    }

    [Token(Token = "0x6003A19")]
    [Address(RVA = "0x1CA39C0", Offset = "0x1CA23C0", VA = "0x181CA39C0")]
    public void ApplyOnTerminalTransitAccessGained(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A19 token=0x6003A19 RVA=0x1CA39C0");
    }

    [Token(Token = "0x6003A1A")]
    [Address(RVA = "0x1CA39E0", Offset = "0x1CA23E0", VA = "0x181CA39E0")]
    public void ApplyLighthouseKeeperFriendlyUsecs(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A1A token=0x6003A1A RVA=0x1CA39E0");
    }

    [Token(Token = "0x6003A1B")]
    [Address(RVA = "0x1CA3A00", Offset = "0x1CA2400", VA = "0x181CA3A00")]
    public void ApplyLighthouseKeeperFriendlyZryachiy(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A1B token=0x6003A1B RVA=0x1CA3A00");
    }

    [Token(Token = "0x6003A1C")]
    [Address(RVA = "0x1CA3A20", Offset = "0x1CA2420", VA = "0x181CA3A20")]
    public void ApplyTraderServiceBtrSupport(List<Player> players)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A1C token=0x6003A1C RVA=0x1CA3A20");
    }

    [Token(Token = "0x6003A1D")]
    [Address(RVA = "0x18534E0", Offset = "0x1851EE0", VA = "0x1818534E0")]
    public void StopTraderServiceBtrSupport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A1D token=0x6003A1D RVA=0x18534E0");
    }

    [Token(Token = "0x6003A1E")]
    [Address(RVA = "0x12C8DC0", Offset = "0x12C77C0", VA = "0x1812C8DC0")]
    public void InterruptTraderServiceBtrSupportByBetrayer(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A1E token=0x6003A1E RVA=0x12C8DC0");
    }

    [Token(Token = "0x6003A1F")]
    [Address(RVA = "0x1CA3A40", Offset = "0x1CA2440", VA = "0x181CA3A40")]
    public void StopBotSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A1F token=0x6003A1F RVA=0x1CA3A40");
    }

    [Token(Token = "0x6003A20")]
    [Address(RVA = "0x1CA3A60", Offset = "0x1CA2460", VA = "0x181CA3A60")]
    public void PlayerComeToPlace(string zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A20 token=0x6003A20 RVA=0x1CA3A60");
    }

    [Token(Token = "0x6003A21")]
    [Address(RVA = "0x1CA3A80", Offset = "0x1CA2480", VA = "0x181CA3A80")]
    public void AnyEvent(string eventId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A21 token=0x6003A21 RVA=0x1CA3A80");
    }

    [Token(Token = "0x6003A22")]
    [Address(RVA = "0x1CA3AA0", Offset = "0x1CA24A0", VA = "0x181CA3AA0")]
    public void ExitActivated(int eventId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A22 token=0x6003A22 RVA=0x1CA3AA0");
    }

    [Token(Token = "0x6003A23")]
    [Address(RVA = "0x1CA3AC0", Offset = "0x1CA24C0", VA = "0x181CA3AC0")]
    public void ArtilleryStart(Vector3 position, float radius, float delay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A23 token=0x6003A23 RVA=0x1CA3AC0");
    }

    [Token(Token = "0x6003A24")]
    [Address(RVA = "0x1CA3B00", Offset = "0x1CA2500", VA = "0x181CA3B00")]
    public void PlaySound(IPlayer person, Vector3 position, float power, AISoundType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A24 token=0x6003A24 RVA=0x1CA3B00");
    }

    [Token(Token = "0x6003A25")]
    [Address(RVA = "0x1CA3B50", Offset = "0x1CA2550", VA = "0x181CA3B50")]
    public void SayPhrase(IPlayer player, EPhraseTrigger @event)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A25 token=0x6003A25 RVA=0x1CA3B50");
    }

    [Token(Token = "0x6003A26")]
    [Address(RVA = "0x191E000", Offset = "0x191CA00", VA = "0x18191E000")]
    public void TrainCome(Locomotive.ETravelState val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A26 token=0x6003A26 RVA=0x191E000");
    }

    [Token(Token = "0x6003A27")]
    [Address(RVA = "0x1CA3C30", Offset = "0x1CA2630", VA = "0x181CA3C30")]
    public void DeadBodySound(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A27 token=0x6003A27 RVA=0x1CA3C30");
    }

    [Token(Token = "0x6003A28")]
    [Address(RVA = "0x1CA3C70", Offset = "0x1CA2670", VA = "0x181CA3C70")]
    public void InteractObject(string id, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A28 token=0x6003A28 RVA=0x1CA3C70");
    }

    [Token(Token = "0x6003A29")]
    [Address(RVA = "0x1CA3CB0", Offset = "0x1CA26B0", VA = "0x181CA3CB0")]
    public void GrenadeExplosion(
        Vector3 position,
        int playerRaidIDWhoThrew,
        bool isSmoke,
        float smokeRadius,
        float smokeLifeTime,
        int throwableId
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A29 token=0x6003A29 RVA=0x1CA3CB0");
    }

    [Token(Token = "0x6003A2A")]
    [Address(RVA = "0x1CA3D20", Offset = "0x1CA2720", VA = "0x181CA3D20")]
    public void RocketExplosion(Vector3 position, int playerRaidIDWhoThrew)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A2A token=0x6003A2A RVA=0x1CA3D20");
    }

    [Token(Token = "0x6003A2B")]
    [Address(RVA = "0xCCE790", Offset = "0xCCD190", VA = "0x180CCE790")]
    public void Kill(IPlayer killer, IPlayer target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A2B token=0x6003A2B RVA=0xCCE790");
    }

    [Token(Token = "0x6003A2C")]
    [Address(RVA = "0x1CA3D60", Offset = "0x1CA2760", VA = "0x181CA3D60")]
    public void ThrowGrenade(Grenade grenade, Vector3 position, Vector3 force, float mass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A2C token=0x6003A2C RVA=0x1CA3D60");
    }

    [Token(Token = "0x6003A2D")]
    [Address(RVA = "0x1CA3DD0", Offset = "0x1CA27D0", VA = "0x181CA3DD0")]
    public void ShowGesture(Player player, EInteraction gesture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A2D token=0x6003A2D RVA=0x1CA3DD0");
    }

    [Token(Token = "0x6003A2E")]
    [Address(RVA = "0x75C8C0", Offset = "0x75B2C0", VA = "0x18075C8C0")]
    public void QETilt(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A2E token=0x6003A2E RVA=0x75C8C0");
    }

    [Token(Token = "0x6003A2F")]
    [Address(RVA = "0x1CA3EB0", Offset = "0x1CA28B0", VA = "0x181CA3EB0")]
    public void HardAim(IPlayer player, bool val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A2F token=0x6003A2F RVA=0x1CA3EB0");
    }

    [Token(Token = "0x6003A30")]
    [Address(RVA = "0x1CA3ED0", Offset = "0x1CA28D0", VA = "0x181CA3ED0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A30 token=0x6003A30 RVA=0x1CA3ED0");
    }

    [Token(Token = "0x6003A31")]
    [Address(RVA = "0x1CA4730", Offset = "0x1CA3130", VA = "0x181CA4730")]
    public void BeingHitAction(DamageInfo damageInfo, Player victim)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A31 token=0x6003A31 RVA=0x1CA4730");
    }

    [Token(Token = "0x6003A32")]
    [Address(RVA = "0x1CA47E0", Offset = "0x1CA31E0", VA = "0x181CA47E0")]
    public void SuccessFlare(Player player, Vector3 position, AmmoTemplate ammoTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A32 token=0x6003A32 RVA=0x1CA47E0");
    }

    [Token(Token = "0x6003A33")]
    [Address(RVA = "0x1CA4820", Offset = "0x1CA3220", VA = "0x181CA4820")]
    public void PlantTripwire(TripwireSynchronizableObject throwWeap, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A33 token=0x6003A33 RVA=0x1CA4820");
    }

    [Token(Token = "0x6003A34")]
    [Address(RVA = "0xD31960", Offset = "0xD30360", VA = "0x180D31960")]
    public void DeactivateTripwire(TripwireSynchronizableObject throwWeap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A34 token=0x6003A34 RVA=0xD31960");
    }

    [Token(Token = "0x6003A35")]
    [Address(RVA = "0x1CA4860", Offset = "0x1CA3260", VA = "0x181CA4860")]
    public void TripwireChangeState(TripwireSynchronizableObject tripwireSynchronizableObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A35 token=0x6003A35 RVA=0x1CA4860");
    }

    [Token(Token = "0x6003A36")]
    [Address(RVA = "0x1CA4880", Offset = "0x1CA3280", VA = "0x181CA4880")]
    public void PoseChanged(Player player, int poseToInt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A36 token=0x6003A36 RVA=0x1CA4880");
    }

    [Token(Token = "0x6003A37")]
    [Address(RVA = "0x17FE470", Offset = "0x17FCE70", VA = "0x1817FE470")]
    public void PlayerHealing(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A37 token=0x6003A37 RVA=0x17FE470");
    }

    [Token(Token = "0x6003A38")]
    [Address(RVA = "0xD6C700", Offset = "0xD6B100", VA = "0x180D6C700")]
    public void SpawnLoot(List<Vector3> spawnedLootPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A38 token=0x6003A38 RVA=0xD6C700");
    }

    [Token(Token = "0x6003A39")]
    [Address(RVA = "0x1CA48A0", Offset = "0x1CA32A0", VA = "0x181CA48A0")]
    public void BotActivated(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A39 token=0x6003A39 RVA=0x1CA48A0");
    }

    [Token(Token = "0x6003A3A")]
    [Address(RVA = "0x1CA48C0", Offset = "0x1CA32C0", VA = "0x181CA48C0")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__0_0(FirstShellingExplosionZoneEvent eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A3A token=0x6003A3A RVA=0x1CA48C0");
    }

    [Token(Token = "0x6003A3B")]
    [Address(RVA = "0x1CA4920", Offset = "0x1CA3320", VA = "0x181CA4920")]
    [CompilerGenerated]
    private void _003C_002Ector_003Eb__0_1(LastShellingExplosionZoneEvent eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003A3B token=0x6003A3B RVA=0x1CA4920");
    }
}
