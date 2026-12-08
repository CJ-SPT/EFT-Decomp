// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002BC")]
public class BotCurrentCoverInfo
{
    [Token(Token = "0x4000E06")]
    private const float SIT_CHANGE_SPEED = 2f;

    [Token(Token = "0x4000E07")]
    private const float UPPER_SIT_POS = 1.2f;

    [Token(Token = "0x4000E08")]
    [FieldOffset(Offset = "0x10")]
    public float nextToLookTime;

    [Token(Token = "0x4000E09")]
    [FieldOffset(Offset = "0x14")]
    public int ShootsFromCover;

    [Token(Token = "0x4000E0A")]
    [FieldOffset(Offset = "0x18")]
    public CoverWithPath CoverWithPath;

    [Token(Token = "0x4000E0B")]
    [FieldOffset(Offset = "0x20")]
    private ShootCoverStatus _shootCoverStatus;

    [Token(Token = "0x4000E0C")]
    [FieldOffset(Offset = "0x24")]
    private float nextCheckTime;

    [Token(Token = "0x4000E0D")]
    [FieldOffset(Offset = "0x28")]
    private AttackFromCoverType AttackFromCoverType;

    [Token(Token = "0x4000E0E")]
    [FieldOffset(Offset = "0x30")]
    private readonly BotOwner _owner;

    [Token(Token = "0x4000E0F")]
    [FieldOffset(Offset = "0x38")]
    private int _shootsNear;

    [Token(Token = "0x4000E10")]
    [FieldOffset(Offset = "0x3C")]
    private int _shootsToMe;

    [Token(Token = "0x4000E11")]
    [FieldOffset(Offset = "0x40")]
    private int _shootsUnkownToMe;

    [Token(Token = "0x4000E12")]
    [FieldOffset(Offset = "0x44")]
    private bool _useDogFightOut;

    [Token(Token = "0x4000E13")]
    [FieldOffset(Offset = "0x48")]
    private float _shootsNearPeriod;

    [Token(Token = "0x4000E14")]
    [FieldOffset(Offset = "0x4C")]
    private float _hideInCoverComplete;

    [Token(Token = "0x4000E15")]
    [FieldOffset(Offset = "0x50")]
    private float _outOfCoverComplete;

    [Token(Token = "0x4000E16")]
    [FieldOffset(Offset = "0x54")]
    private float _sitState;

    [Token(Token = "0x4000E17")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private float ComeToCoverTime__BackingField;

    [Token(Token = "0x4000E18")]
    [FieldOffset(Offset = "0x60")]
    [CompilerGenerated]
    private CustomNavigationPoint LastCover__BackingField;

    [Token(Token = "0x4000E19")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private float LeaveCoverTime__BackingField;

    [Token(Token = "0x4000E1A")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private float LastChangeCoverStatusTime__BackingField;

    [Token(Token = "0x4000E1B")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private CustomNavigationPoint CovPoint__BackingField;

    [Token(Token = "0x17000412")]
    public float ComeToCoverTime
    {
        [Token(Token = "0x6001031")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001031 nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ComeToCoverTime__BackingField;
        }
        [Token(Token = "0x6001032")]
        [Address(RVA = "0xE83490", Offset = "0xE81E90", VA = "0x180E83490")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001032 nativeRVA=0xE83490.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ComeToCoverTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000413")]
    public CustomNavigationPoint LastCover
    {
        [Token(Token = "0x6001033")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001033 nativeRVA=0x7227C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastCover__BackingField;
        }
        [Token(Token = "0x6001034")]
        [Address(RVA = "0x7227D0", Offset = "0x7211D0", VA = "0x1807227D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001034 token=0x6001034 RVA=0x7227D0"); }
    }

    [Token(Token = "0x17000414")]
    public float LeaveCoverTime
    {
        [Token(Token = "0x6001035")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001035 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LeaveCoverTime__BackingField;
        }
        [Token(Token = "0x6001036")]
        [Address(RVA = "0xFBB7F0", Offset = "0xFBA1F0", VA = "0x180FBB7F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001036 nativeRVA=0xFBB7F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LeaveCoverTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000415")]
    public float LastChangeCoverStatusTime
    {
        [Token(Token = "0x6001037")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001037 nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastChangeCoverStatusTime__BackingField;
        }
        [Token(Token = "0x6001038")]
        [Address(RVA = "0xFBB800", Offset = "0xFBA200", VA = "0x180FBB800")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06001038 nativeRVA=0xFBB800.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastChangeCoverStatusTime__BackingField = value;
        }
    }

    [Token(Token = "0x17000416")]
    public ShootCoverStatus CoverStatus
    {
        [Token(Token = "0x6001039")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06001039 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._shootCoverStatus;
        }
        [Token(Token = "0x600103A")]
        [Address(RVA = "0x243CEA0", Offset = "0x243B8A0", VA = "0x18243CEA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103A token=0x600103A RVA=0x243CEA0"); }
    }

    [Token(Token = "0x17000417")]
    public CustomNavigationPoint CovPoint
    {
        [Token(Token = "0x600103B")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600103B nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CovPoint__BackingField;
        }
        [Token(Token = "0x600103C")]
        [Address(RVA = "0x7228A0", Offset = "0x7212A0", VA = "0x1807228A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103C token=0x600103C RVA=0x7228A0"); }
    }

    [Token(Token = "0x17000418")]
    public bool IsCoveringComplete
    {
        [Token(Token = "0x600103D")]
        [Address(RVA = "0x243D0A0", Offset = "0x243BAA0", VA = "0x18243D0A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103D token=0x600103D RVA=0x243D0A0"); }
    }

    [Token(Token = "0x17000419")]
    public bool IsOutOfCoverComplete
    {
        [Token(Token = "0x600103E")]
        [Address(RVA = "0x1B657B0", Offset = "0x1B641B0", VA = "0x181B657B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103E token=0x600103E RVA=0x1B657B0"); }
    }

    [Token(Token = "0x1700041A")]
    public bool HaveCover
    {
        [Token(Token = "0x600103F")]
        [Address(RVA = "0x243D100", Offset = "0x243BB00", VA = "0x18243D100")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600103F token=0x600103F RVA=0x243D100"); }
    }

    [Token(Token = "0x6001040")]
    [Address(RVA = "0x243D110", Offset = "0x243BB10", VA = "0x18243D110")]
    public BotCurrentCoverInfo(BotOwner player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001040 token=0x6001040 RVA=0x243D110");
    }

    [Token(Token = "0x6001041")]
    [Address(RVA = "0x243D210", Offset = "0x243BC10", VA = "0x18243D210")]
    public float CalcSit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001041 token=0x6001041 RVA=0x243D210");
    }

    [Token(Token = "0x6001042")]
    [Address(RVA = "0x243D2B0", Offset = "0x243BCB0", VA = "0x18243D2B0")]
    public void TryCheckSafe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001042 token=0x6001042 RVA=0x243D2B0");
    }

    [Token(Token = "0x6001043")]
    [Address(RVA = "0x243D390", Offset = "0x243BD90", VA = "0x18243D390")]
    public void ComeToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001043 token=0x6001043 RVA=0x243D390");
    }

    [Token(Token = "0x6001044")]
    [Address(RVA = "0x243D710", Offset = "0x243C110", VA = "0x18243D710")]
    public void Leaved()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001044 token=0x6001044 RVA=0x243D710");
    }

    [Token(Token = "0x6001045")]
    [Address(RVA = "0x243D790", Offset = "0x243C190", VA = "0x18243D790")]
    public bool ShouldGoToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001045 token=0x6001045 RVA=0x243D790");
    }

    [Token(Token = "0x6001046")]
    [Address(RVA = "0x243D9E0", Offset = "0x243C3E0", VA = "0x18243D9E0")]
    public bool CanChangeWayByDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001046 token=0x6001046 RVA=0x243D9E0");
    }

    [Token(Token = "0x6001047")]
    [Address(RVA = "0x243DAF0", Offset = "0x243C4F0", VA = "0x18243DAF0")]
    public void Spotted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001047 token=0x6001047 RVA=0x243DAF0");
    }

    [Token(Token = "0x6001048")]
    [Address(RVA = "0x243DB00", Offset = "0x243C500", VA = "0x18243DB00")]
    public void SetCover(CustomNavigationPoint value, bool withSetOwner = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001048 token=0x6001048 RVA=0x243DB00");
    }

    [Token(Token = "0x6001049")]
    [Address(RVA = "0x243E290", Offset = "0x243CC90", VA = "0x18243E290")]
    public void HitInCoverByEnemy(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001049 token=0x6001049 RVA=0x243E290");
    }

    [Token(Token = "0x600104A")]
    [Address(RVA = "0x243E360", Offset = "0x243CD60", VA = "0x18243E360")]
    public void HitInCoverByUnknown(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104A token=0x600104A RVA=0x243E360");
    }

    [Token(Token = "0x600104B")]
    [Address(RVA = "0x243E430", Offset = "0x243CE30", VA = "0x18243E430")]
    public void AddShootDirection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104B token=0x600104B RVA=0x243E430");
    }

    [Token(Token = "0x600104C")]
    [Address(RVA = "0x243E580", Offset = "0x243CF80", VA = "0x18243E580")]
    public bool UseDogFight(float delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104C token=0x600104C RVA=0x243E580");
    }

    [Token(Token = "0x600104D")]
    [Address(RVA = "0x243E600", Offset = "0x243D000", VA = "0x18243E600")]
    public void SetPathToCover(CustomNavigationPoint resultPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104D token=0x600104D RVA=0x243E600");
    }

    [Token(Token = "0x600104E")]
    [Address(RVA = "0x243E6C0", Offset = "0x243D0C0", VA = "0x18243E6C0")]
    internal void UseDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104E token=0x600104E RVA=0x243E6C0");
    }

    [Token(Token = "0x600104F")]
    [Address(RVA = "0x243E6D0", Offset = "0x243D0D0", VA = "0x18243E6D0")]
    private void CheckSafe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600104F token=0x600104F RVA=0x243E6D0");
    }
}
