// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000353")]
public class BotMinesData : BotData
{
    [Token(Token = "0x2000354")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass56_0
    {
        [Token(Token = "0x4001183")]
        [FieldOffset(Offset = "0x10")]
        public BotMinesData _003C_003E4__this;

        [Token(Token = "0x4001184")]
        [FieldOffset(Offset = "0x18")]
        public AIMinePoint place;

        [Token(Token = "0x4001185")]
        [FieldOffset(Offset = "0x20")]
        public AIMinePoint aiMinePoint;

        [Token(Token = "0x60015C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass56_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C1 token=0x60015C1 RVA=0x6C2000");
        }

        [Token(Token = "0x60015C2")]
        [Address(RVA = "0xA72C00", Offset = "0xA71600", VA = "0x180A72C00")]
        internal void _003CDoPlant_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C2 token=0x60015C2 RVA=0xA72C00");
        }
    }

    [Token(Token = "0x2000355")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass58_0
    {
        [Token(Token = "0x4001186")]
        [FieldOffset(Offset = "0x10")]
        public BotMinesData _003C_003E4__this;

        [Token(Token = "0x4001187")]
        [FieldOffset(Offset = "0x18")]
        public AIMinePoint place;

        [Token(Token = "0x60015C3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass58_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C3 token=0x60015C3 RVA=0x6C2000");
        }

        [Token(Token = "0x60015C4")]
        [Address(RVA = "0xA72CA0", Offset = "0xA716A0", VA = "0x180A72CA0")]
        internal void _003CPlantHereNow_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C4 token=0x60015C4 RVA=0xA72CA0");
        }
    }

    [Token(Token = "0x2000356")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass60_0
    {
        [Token(Token = "0x4001188")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 p1;

        [Token(Token = "0x4001189")]
        [FieldOffset(Offset = "0x1C")]
        public Vector3 p2;

        [Token(Token = "0x400118A")]
        [FieldOffset(Offset = "0x28")]
        public BotMinesData _003C_003E4__this;

        [Token(Token = "0x60015C5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass60_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C5 token=0x60015C5 RVA=0x6C2000");
        }

        [Token(Token = "0x60015C6")]
        [Address(RVA = "0xA72D30", Offset = "0xA71730", VA = "0x180A72D30")]
        internal void _003CPlantHereNow_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C6 token=0x60015C6 RVA=0xA72D30");
        }
    }

    [Token(Token = "0x4001170")]
    [FieldOffset(Offset = "0x18")]
    public BotMinesRealtimePlaceFinder MinesRealtimePlaceFinder;

    [Token(Token = "0x4001171")]
    [FieldOffset(Offset = "0x20")]
    private HashSet<int> _placesMineSetted;

    [Token(Token = "0x4001172")]
    [FieldOffset(Offset = "0x28")]
    private HashSet<AIMinePoint> _placesMineInfo;

    [Token(Token = "0x4001173")]
    [FieldOffset(Offset = "0x30")]
    private List<AIMinePoint> _placedMinesInfo;

    [Token(Token = "0x4001174")]
    [FieldOffset(Offset = "0x38")]
    private int _maxMinesPerCach;

    [Token(Token = "0x4001175")]
    private const float DIST_BETWEEN_MINES = 10f;

    [Token(Token = "0x4001176")]
    private const float SDIST_BETWEEN_MINES = 100f;

    [Token(Token = "0x4001177")]
    private const float DIST_NOT_CLOSE_TO_ENEMY = 10f;

    [Token(Token = "0x4001178")]
    private const float SDIST_NOT_CLOSE_TO_ENEMY = 100f;

    [Token(Token = "0x4001179")]
    public const float SCLOSE_TO_MINE = 2.25f;

    [Token(Token = "0x400117A")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_OnMinesStartCache;

    [Token(Token = "0x400117B")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private Action m_OnMinesCacheCompleted;

    [Token(Token = "0x400117C")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private Vector3 LastCacheCenter__BackingField;

    [Token(Token = "0x400117D")]
    [FieldOffset(Offset = "0x5C")]
    [CompilerGenerated]
    private bool Planting__BackingField;

    [Token(Token = "0x400117E")]
    [FieldOffset(Offset = "0x5D")]
    private bool _haveUnplanted;

    [Token(Token = "0x400117F")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private AIMinePoint LastPlanted__BackingField;

    [Token(Token = "0x4001180")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private AIMinePoint CurrentActive__BackingField;

    [Token(Token = "0x4001181")]
    [FieldOffset(Offset = "0x70")]
    public float _lastPlantTime;

    [Token(Token = "0x4001182")]
    [FieldOffset(Offset = "0x74")]
    private float _startPlaneTime;

    [Token(Token = "0x170004E2")]
    public Vector3 LastCacheCenter
    {
        [Token(Token = "0x60015A1")]
        [Address(RVA = "0xA6F590", Offset = "0xA6DF90", VA = "0x180A6F590")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A1 token=0x60015A1 RVA=0xA6F590"); }
        [Token(Token = "0x60015A2")]
        [Address(RVA = "0xA6F5B0", Offset = "0xA6DFB0", VA = "0x180A6F5B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A2 token=0x60015A2 RVA=0xA6F5B0"); }
    }

    [Token(Token = "0x170004E3")]
    public bool Planting
    {
        [Token(Token = "0x60015A3")]
        [Address(RVA = "0x72A890", Offset = "0x729290", VA = "0x18072A890")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060015A3 nativeRVA=0x72A890.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Planting__BackingField;
        }
        [Token(Token = "0x60015A4")]
        [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060015A4 nativeRVA=0x8CF080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Planting__BackingField = value;
        }
    }

    [Token(Token = "0x170004E4")]
    public bool HaveUnplanted
    {
        [Token(Token = "0x60015A5")]
        [Address(RVA = "0xA6F5C0", Offset = "0xA6DFC0", VA = "0x180A6F5C0")]
        get
        {
            // Reimplemented token=0x060015A5 nativeRVA=0xA6F5C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._haveUnplanted;
        }
    }

    [Token(Token = "0x170004E5")]
    public AIMinePoint LastPlanted
    {
        [Token(Token = "0x60015A8")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060015A8 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastPlanted__BackingField;
        }
        [Token(Token = "0x60015A9")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A9 token=0x60015A9 RVA=0x7227D0"); }
    }

    [Token(Token = "0x170004E6")]
    public AIMinePoint CurrentActive
    {
        [Token(Token = "0x60015AA")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060015AA nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentActive__BackingField;
        }
        [Token(Token = "0x60015AB")]
        [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AB token=0x60015AB RVA=0x722840"); }
    }

    [Token(Token = "0x170004E7")]
    public float LastPlantTime
    {
        [Token(Token = "0x60015AC")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x060015AC nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastPlantTime;
        }
    }

    [Token(Token = "0x14000038")]
    public event Action OnMinesStartCache
    {
        [Token(Token = "0x600159D")]
        [Address(RVA = "0xA6F1D0", Offset = "0xA6DBD0", VA = "0x180A6F1D0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159D token=0x600159D RVA=0xA6F1D0"); }
        [Token(Token = "0x600159E")]
        [Address(RVA = "0xA6F2C0", Offset = "0xA6DCC0", VA = "0x180A6F2C0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159E token=0x600159E RVA=0xA6F2C0"); }
    }

    [Token(Token = "0x14000039")]
    public event Action OnMinesCacheCompleted
    {
        [Token(Token = "0x600159F")]
        [Address(RVA = "0xA6F3B0", Offset = "0xA6DDB0", VA = "0x180A6F3B0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159F token=0x600159F RVA=0xA6F3B0"); }
        [Token(Token = "0x60015A0")]
        [Address(RVA = "0xA6F4A0", Offset = "0xA6DEA0", VA = "0x180A6F4A0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A0 token=0x60015A0 RVA=0xA6F4A0"); }
    }

    [Token(Token = "0x60015A6")]
    [Address(RVA = "0xA6F5D0", Offset = "0xA6DFD0", VA = "0x180A6F5D0")]
    public BotMinesData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A6 token=0x60015A6 RVA=0xA6F5D0");
    }

    [Token(Token = "0x60015A7")]
    [Address(RVA = "0xA6F8F0", Offset = "0xA6E2F0", VA = "0x180A6F8F0")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A7 token=0x60015A7 RVA=0xA6F8F0");
    }

    [Token(Token = "0x60015AD")]
    [Address(RVA = "0xA6F9A0", Offset = "0xA6E3A0", VA = "0x180A6F9A0")]
    public void MinePlantedComplete(AIMinePoint point, bool succsec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AD token=0x60015AD RVA=0xA6F9A0");
    }

    [Token(Token = "0x60015AE")]
    [Address(RVA = "0xA6FEB0", Offset = "0xA6E8B0", VA = "0x180A6FEB0")]
    public AIMinePoint FindClosestsUnplanted(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AE token=0x60015AE RVA=0xA6FEB0");
    }

    [Token(Token = "0x60015AF")]
    [Address(RVA = "0xA70630", Offset = "0xA6F030", VA = "0x180A70630")]
    public AIMinePoint GetClosestsPlanted(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AF token=0x60015AF RVA=0xA70630");
    }

    [Token(Token = "0x60015B0")]
    [Address(RVA = "0xA70830", Offset = "0xA6F230", VA = "0x180A70830")]
    public void CacheAllInRadius(Vector3 pos, float rad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B0 token=0x60015B0 RVA=0xA70830");
    }

    [Token(Token = "0x60015B1")]
    [Address(RVA = "0xA714A0", Offset = "0xA6FEA0", VA = "0x180A714A0")]
    private int ByPriority(AIMinePoint x, AIMinePoint y)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B1 token=0x60015B1 RVA=0xA714A0");
    }

    [Token(Token = "0x60015B2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B2 token=0x60015B2 RVA=0x6C2000");
    }

    [Token(Token = "0x60015B3")]
    [Address(RVA = "0xA714E0", Offset = "0xA6FEE0", VA = "0x180A714E0")]
    public bool HaveAtCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B3 token=0x60015B3 RVA=0xA714E0");
    }

    [Token(Token = "0x60015B4")]
    [Address(RVA = "0xA71530", Offset = "0xA6FF30", VA = "0x180A71530")]
    public AIMinePoint GetClosestsFromCache(Vector3 ownerPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B4 token=0x60015B4 RVA=0xA71530");
    }

    [Token(Token = "0x60015B5")]
    [Address(RVA = "0x722840", Offset = "0x721240", VA = "0x180722840")]
    public void SetActive(AIMinePoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B5 token=0x60015B5 RVA=0x722840");
    }

    [Token(Token = "0x60015B6")]
    [Address(RVA = "0xA718B0", Offset = "0xA702B0", VA = "0x180A718B0")]
    public void ClearCache()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B6 token=0x60015B6 RVA=0xA718B0");
    }

    [Token(Token = "0x60015B7")]
    [Address(RVA = "0xA71A30", Offset = "0xA70430", VA = "0x180A71A30")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B7 token=0x60015B7 RVA=0xA71A30");
    }

    [Token(Token = "0x60015B8")]
    [Address(RVA = "0xA71CA0", Offset = "0xA706A0", VA = "0x180A71CA0")]
    public bool IsPlanted(AIMinePoint closests)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B8 token=0x60015B8 RVA=0xA71CA0");
    }

    [Token(Token = "0x60015B9")]
    [Address(RVA = "0xA71D00", Offset = "0xA70700", VA = "0x180A71D00")]
    public void StartPlant(AIMinePoint place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015B9 token=0x60015B9 RVA=0xA71D00");
    }

    [Token(Token = "0x60015BA")]
    [Address(RVA = "0xA71D60", Offset = "0xA70760", VA = "0x180A71D60")]
    public bool GetFirstGrenade(ThrowWeapType throwType, out ThrowWeap grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015BA token=0x60015BA RVA=0xA71D60");
    }

    [Token(Token = "0x60015BB")]
    [Address(RVA = "0xA720A0", Offset = "0xA70AA0", VA = "0x180A720A0")]
    public bool GetFirstFragGrenade(out ThrowWeap grenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015BB token=0x60015BB RVA=0xA720A0");
    }

    [Token(Token = "0x60015BC")]
    [Address(RVA = "0xA720B0", Offset = "0xA70AB0", VA = "0x180A720B0")]
    private void DoPlant(AIMinePoint place, ThrowWeap potentialGrenade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015BC token=0x60015BC RVA=0xA720B0");
    }

    [Token(Token = "0x60015BD")]
    [Address(RVA = "0xA72520", Offset = "0xA70F20", VA = "0x180A72520")]
    public bool PlantHereNow(AIMinePoint place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015BD token=0x60015BD RVA=0xA72520");
    }

    [Token(Token = "0x60015BE")]
    [Address(RVA = "0xA72530", Offset = "0xA70F30", VA = "0x180A72530")]
    public bool PlantHereNow(AIMinePoint place, ThrowWeapType throwType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015BE token=0x60015BE RVA=0xA72530");
    }

    [Token(Token = "0x60015BF")]
    [Address(RVA = "0xA727D0", Offset = "0xA711D0", VA = "0x180A727D0")]
    public bool PlantHereNow(Vector3 p1, Vector3 p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015BF token=0x60015BF RVA=0xA727D0");
    }

    [Token(Token = "0x60015C0")]
    [Address(RVA = "0xA729E0", Offset = "0xA713E0", VA = "0x180A729E0")]
    public bool PlantHereNow(Vector3 p1, Vector3 p2, ThrowWeapType throwType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015C0 token=0x60015C0 RVA=0xA729E0");
    }
}
