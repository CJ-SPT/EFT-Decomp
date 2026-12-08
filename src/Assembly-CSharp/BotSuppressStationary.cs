// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000595")]
public class BotSuppressStationary : BotData
{
    [Token(Token = "0x4001EA4")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Func<Vector3> PointToArtSuppress__BackingField;

    [Token(Token = "0x4001EA5")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private AbstractSuppressStationary CurUsingLogic__BackingField;

    [Token(Token = "0x4001EA6")]
    [FieldOffset(Offset = "0x28")]
    private NoSuppressData _noSupress;

    [Token(Token = "0x4001EA7")]
    [FieldOffset(Offset = "0x30")]
    private BotMGSuppress _mgSuppress;

    [Token(Token = "0x4001EA8")]
    [FieldOffset(Offset = "0x38")]
    private BotArtillerySuppress _artillerySuppress;

    [Token(Token = "0x4001EA9")]
    [FieldOffset(Offset = "0x40")]
    private EnemyInfo _enemyInfo;

    [Token(Token = "0x4001EAA")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private float LastHitTargetTime__BackingField;

    [Token(Token = "0x1700067D")]
    public Func<Vector3> PointToArtSuppress
    {
        [Token(Token = "0x6002993")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002993 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointToArtSuppress__BackingField;
        }
        [Token(Token = "0x6002994")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002994 token=0x6002994 RVA=0x759C30"); }
    }

    [Token(Token = "0x1700067E")]
    public AbstractSuppressStationary CurUsingLogic
    {
        [Token(Token = "0x6002995")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002995 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurUsingLogic__BackingField;
        }
        [Token(Token = "0x6002996")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002996 token=0x6002996 RVA=0x710A20"); }
    }

    [Token(Token = "0x1700067F")]
    public float LastHitTargetTime
    {
        [Token(Token = "0x6002998")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002998 nativeRVA=0xCCD1F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastHitTargetTime__BackingField;
        }
        [Token(Token = "0x6002999")]
        [Address(RVA = "0xE16DC0", Offset = "0xE157C0", VA = "0x180E16DC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06002999 nativeRVA=0xE16DC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastHitTargetTime__BackingField = value;
        }
    }

    [Token(Token = "0x6002997")]
    [Address(RVA = "0x1B22520", Offset = "0x1B20F20", VA = "0x181B22520")]
    public BotSuppressStationary(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002997 token=0x6002997 RVA=0x1B22520");
    }

    [Token(Token = "0x600299A")]
    [Address(RVA = "0x1B22850", Offset = "0x1B21250", VA = "0x181B22850")]
    public void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600299A token=0x600299A RVA=0x1B22850");
    }

    [Token(Token = "0x600299B")]
    [Address(RVA = "0x1B22A00", Offset = "0x1B21400", VA = "0x181B22A00")]
    private void OnLinkedWeaponChange(StationaryWeaponLink obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600299B token=0x600299B RVA=0x1B22A00");
    }

    [Token(Token = "0x600299C")]
    [Address(RVA = "0x1B22B70", Offset = "0x1B21570", VA = "0x181B22B70")]
    public void SetTargetGetter(Func<Vector3> pointToArtSuppress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600299C token=0x600299C RVA=0x1B22B70");
    }

    [Token(Token = "0x600299D")]
    [Address(RVA = "0x1B22C50", Offset = "0x1B21650", VA = "0x181B22C50")]
    public void SetTargetGetter(Func<Vector3> pointToArtSuppress, EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600299D token=0x600299D RVA=0x1B22C50");
    }

    [Token(Token = "0x600299E")]
    [Address(RVA = "0x1B22D30", Offset = "0x1B21730", VA = "0x181B22D30")]
    private void TryUnsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600299E token=0x600299E RVA=0x1B22D30");
    }

    [Token(Token = "0x600299F")]
    [Address(RVA = "0x1B22E60", Offset = "0x1B21860", VA = "0x181B22E60")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600299F token=0x600299F RVA=0x1B22E60");
    }

    [Token(Token = "0x60029A0")]
    [Address(RVA = "0x1B22E70", Offset = "0x1B21870", VA = "0x181B22E70")]
    private void OnHitTarget(DamageInfo damageInfo, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029A0 token=0x60029A0 RVA=0x1B22E70");
    }

    [Token(Token = "0x60029A1")]
    [Address(RVA = "0x7A1160", Offset = "0x79FB60", VA = "0x1807A1160")]
    public bool HaveEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060029A1 token=0x60029A1 RVA=0x7A1160");
    }
}
