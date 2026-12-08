// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Serialization;

[Token(Token = "0x20005AD")]
public class BotZone : MonoBehaviour, IBotZone
{
    [Serializable]
    [Token(Token = "0x20005AE")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4001F0B")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001F0C")]
        [FieldOffset(Offset = "0x8")]
        public static Func<SpawnPointMarker, ISpawnPoint> _003C_003E9__28_0;

        [Token(Token = "0x6002A4E")]
        [Address(RVA = "0x1B2F260", Offset = "0x1B2DC60", VA = "0x181B2F260")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A4E token=0x6002A4E RVA=0x1B2F260");
        }

        [Token(Token = "0x6002A4F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A4F token=0x6002A4F RVA=0x6C2000");
        }

        [Token(Token = "0x6002A50")]
        [Address(RVA = "0x76A280", Offset = "0x768C80", VA = "0x18076A280")]
        internal ISpawnPoint _003Cget_SpawnPoints_003Eb__28_0(SpawnPointMarker marker)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A50 token=0x6002A50 RVA=0x76A280");
        }
    }

    [Token(Token = "0x4001EF7")]
    [FieldOffset(Offset = "0x20")]
    [FormerlySerializedAs("DistanceCoef")]
    public float _distanceCoef;

    [Token(Token = "0x4001EF8")]
    [FieldOffset(Offset = "0x24")]
    public int Id;

    [Token(Token = "0x4001EF9")]
    private const int NORMAL_SNIPERS_COUNT_PER_ZONE = 2;

    [Token(Token = "0x4001EFA")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [FormerlySerializedAs("MaxPersons")]
    private int _maxPersons;

    [Token(Token = "0x4001EFB")]
    [FieldOffset(Offset = "0x2C")]
    public bool CanSpawnBoss;

    [Token(Token = "0x4001EFC")]
    [FieldOffset(Offset = "0x2D")]
    public bool SnipeZone;

    [Token(Token = "0x4001EFD")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Vector3 CenterOfSpawnPoints__BackingField;

    [Token(Token = "0x4001EFE")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [FormerlySerializedAs("PatrolWays")]
    private PatrolWay[] _patrolWays;

    [Token(Token = "0x4001EFF")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [FormerlySerializedAs("SpawnPointMarkers")]
    private List<SpawnPointMarker> _spawnPointMarkers;

    [Token(Token = "0x4001F00")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [FormerlySerializedAs("SpawnPointMarkers")]
    private UnspawnPoint[] _unSpawnPoints;

    [Token(Token = "0x4001F01")]
    [FieldOffset(Offset = "0x58")]
    private ISpawnPoint[] _spawnPoints;

    [Token(Token = "0x4001F02")]
    [FieldOffset(Offset = "0x60")]
    [HideInInspector]
    public bool HasPmcBotSpawns;

    [Token(Token = "0x4001F03")]
    [FieldOffset(Offset = "0x61")]
    [HideInInspector]
    public bool HasSeason01BotSpawns;

    [Token(Token = "0x4001F04")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private BotLocationModifier Modifier__BackingField;

    [Token(Token = "0x4001F05")]
    [FieldOffset(Offset = "0x70")]
    private BotsController _botsController;

    [Token(Token = "0x4001F06")]
    [FieldOffset(Offset = "0x78")]
    public BotZoneNavMeshCutter ZoneNavMeshCutters;

    [Token(Token = "0x4001F07")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private BotZoneDangerAreas ZoneDangerAreas__BackingField;

    [Token(Token = "0x4001F08")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private string ShortName__BackingField;

    [Token(Token = "0x4001F09")]
    [FieldOffset(Offset = "0x90")]
    [HideInInspector]
    public string CoverPointCreatorPresetName;

    [Token(Token = "0x4001F0A")]
    public const int NORMAL_BOT_COUNT = 10;

    [Token(Token = "0x17000687")]
    public float DistanceCoef
    {
        [Token(Token = "0x6002A31")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0", Slot = "14")]
        get
        {
            // Reimplemented token=0x06002A31 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._distanceCoef;
        }
    }

    [Token(Token = "0x17000688")]
    public int MaxPersons
    {
        [Token(Token = "0x6002A32")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90", Slot = "12")]
        get
        {
            // Reimplemented token=0x06002A32 nativeRVA=0x75EB90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxPersons;
        }
    }

    [Token(Token = "0x17000689")]
    public Vector3 CenterOfSpawnPoints
    {
        [Token(Token = "0x6002A33")]
        [Address(RVA = "0x1ABE4C0", Offset = "0x1ABCEC0", VA = "0x181ABE4C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A33 token=0x6002A33 RVA=0x1ABE4C0"); }
        [Token(Token = "0x6002A34")]
        [Address(RVA = "0x1ABE4E0", Offset = "0x1ABCEE0", VA = "0x181ABE4E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A34 token=0x6002A34 RVA=0x1ABE4E0"); }
    }

    [Token(Token = "0x1700068A")]
    public PatrolWay[] PatrolWays
    {
        [Token(Token = "0x6002A35")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0", Slot = "8")]
        get
        {
            // Reimplemented token=0x06002A35 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._patrolWays;
        }
        [Token(Token = "0x6002A36")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A36 token=0x6002A36 RVA=0x7397B0"); }
    }

    [Token(Token = "0x1700068B")]
    public List<SpawnPointMarker> SpawnPointMarkers
    {
        [Token(Token = "0x6002A37")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "9")]
        get
        {
            // Reimplemented token=0x06002A37 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._spawnPointMarkers;
        }
        [Token(Token = "0x6002A38")]
        [Address(RVA = "0x718790", Offset = "0x717190", VA = "0x180718790")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A38 token=0x6002A38 RVA=0x718790"); }
    }

    [Token(Token = "0x1700068C")]
    public UnspawnPoint[] UnSpawnPoints
    {
        [Token(Token = "0x6002A39")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "10")]
        get
        {
            // Reimplemented token=0x06002A39 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._unSpawnPoints;
        }
        [Token(Token = "0x6002A3A")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A3A token=0x6002A3A RVA=0x7226F0"); }
    }

    [Token(Token = "0x1700068D")]
    public ISpawnPoint[] SpawnPoints
    {
        [Token(Token = "0x6002A3B")]
        [Address(RVA = "0x1B2DB10", Offset = "0x1B2C510", VA = "0x181B2DB10", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A3B token=0x6002A3B RVA=0x1B2DB10"); }
    }

    [Token(Token = "0x1700068E")]
    public BotLocationModifier Modifier
    {
        [Token(Token = "0x6002A3C")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002A3C nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Modifier__BackingField;
        }
        [Token(Token = "0x6002A3D")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A3D token=0x6002A3D RVA=0x722840"); }
    }

    [Token(Token = "0x1700068F")]
    public string NameZone
    {
        [Token(Token = "0x6002A3E")]
        [Address(RVA = "0x819760", Offset = "0x818160", VA = "0x180819760", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A3E token=0x6002A3E RVA=0x819760"); }
    }

    [Token(Token = "0x17000690")]
    public BotZoneDangerAreas ZoneDangerAreas
    {
        [Token(Token = "0x6002A3F")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "7")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002A3F nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ZoneDangerAreas__BackingField;
        }
        [Token(Token = "0x6002A40")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A40 token=0x6002A40 RVA=0x722970"); }
    }

    [Token(Token = "0x17000691")]
    public string ShortName
    {
        [Token(Token = "0x6002A41")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002A41 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ShortName__BackingField;
        }
        [Token(Token = "0x6002A42")]
        [Address(RVA = "0x7229E0", Offset = "0x7213E0", VA = "0x1807229E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A42 token=0x6002A42 RVA=0x7229E0"); }
    }

    [Token(Token = "0x6002A43")]
    [Address(RVA = "0x1B2DD60", Offset = "0x1B2C760", VA = "0x181B2DD60")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A43 token=0x6002A43 RVA=0x1B2DD60");
    }

    [Token(Token = "0x6002A44")]
    [Address(RVA = "0x1B2DD70", Offset = "0x1B2C770", VA = "0x181B2DD70")]
    public void Init(BotLocationModifier modifier, BotsController botsController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A44 token=0x6002A44 RVA=0x1B2DD70");
    }

    [Token(Token = "0x6002A45")]
    [Address(RVA = "0x1B2EAF0", Offset = "0x1B2D4F0", VA = "0x181B2EAF0")]
    private static bool IsOnNavMesh(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A45 token=0x6002A45 RVA=0x1B2EAF0");
    }

    [Token(Token = "0x6002A46")]
    [Address(RVA = "0x1B2EB80", Offset = "0x1B2D580", VA = "0x181B2EB80")]
    private void OffAllColliders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A46 token=0x6002A46 RVA=0x1B2EB80");
    }

    [Token(Token = "0x6002A47")]
    [Address(RVA = "0x1B2EF50", Offset = "0x1B2D950", VA = "0x181B2EF50")]
    private void CheckColliderAndOff(GameObject obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A47 token=0x6002A47 RVA=0x1B2EF50");
    }

    [Token(Token = "0x6002A48")]
    [Address(RVA = "0x1B2F060", Offset = "0x1B2DA60", VA = "0x181B2F060")]
    public bool IsValid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A48 token=0x6002A48 RVA=0x1B2F060");
    }

    [Token(Token = "0x6002A49")]
    [Address(RVA = "0x1B2F0C0", Offset = "0x1B2DAC0", VA = "0x181B2F0C0")]
    public void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A49 token=0x6002A49 RVA=0x1B2F0C0");
    }

    [Token(Token = "0x6002A4A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ClearPools()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A4A token=0x6002A4A RVA=0x6C2000");
    }

    [Token(Token = "0x6002A4B")]
    [Address(RVA = "0x1B2F170", Offset = "0x1B2DB70", VA = "0x181B2F170")]
    public bool HaveFreeSpace(int requestedCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A4B token=0x6002A4B RVA=0x1B2F170");
    }

    [Token(Token = "0x6002A4C")]
    [Address(RVA = "0x1B2F200", Offset = "0x1B2DC00", VA = "0x181B2F200")]
    public BotZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A4C token=0x6002A4C RVA=0x1B2F200");
    }

    [Token(Token = "0x6002A4D")]
    [Address(RVA = "0x819760", Offset = "0x818160", VA = "0x180819760", Slot = "4")]
    private string IBotZone_002Eget_name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A4D token=0x6002A4D RVA=0x819760");
    }
}
