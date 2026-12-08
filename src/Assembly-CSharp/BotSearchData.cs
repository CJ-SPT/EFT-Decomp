// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x20004D8")]
public class BotSearchData : BotData
{
    [Token(Token = "0x4001AA3")]
    [FieldOffset(Offset = "0x18")]
    protected bool _going;

    [Token(Token = "0x4001AA4")]
    [FieldOffset(Offset = "0x1C")]
    private float _updatePointTimer;

    [Token(Token = "0x4001AA5")]
    [FieldOffset(Offset = "0x20")]
    private bool isReachableLast;

    [Token(Token = "0x4001AA6")]
    [FieldOffset(Offset = "0x28")]
    private CustomNavigationPoint closePoint;

    [Token(Token = "0x4001AA7")]
    [FieldOffset(Offset = "0x30")]
    private float _nextPosibleCheckTime;

    [Token(Token = "0x4001AA8")]
    [FieldOffset(Offset = "0x34")]
    private float _nextPosibleGoRefresh;

    [Token(Token = "0x4001AA9")]
    [FieldOffset(Offset = "0x38")]
    private float _lastCheckEnemyPos;

    [Token(Token = "0x4001AAA")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private BotSearchPoint SearchPoint__BackingField;

    [Token(Token = "0x4001AAB")]
    [FieldOffset(Offset = "0x48")]
    private BotSearchPoint _lastSearchPoint;

    [Token(Token = "0x17000592")]
    public BotSearchPoint SearchPoint
    {
        [Token(Token = "0x60023AB")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060023AB nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchPoint__BackingField;
        }
        [Token(Token = "0x60023AC")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023AC token=0x60023AC RVA=0x7397B0"); }
    }

    [Token(Token = "0x60023AA")]
    [Address(RVA = "0x1A8F910", Offset = "0x1A8E310", VA = "0x181A8F910")]
    public static BotSearchData Create(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023AA token=0x60023AA RVA=0x1A8F910");
    }

    [Token(Token = "0x60023AD")]
    [Address(RVA = "0x1A8DC80", Offset = "0x1A8C680", VA = "0x181A8DC80")]
    protected BotSearchData([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023AD token=0x60023AD RVA=0x1A8DC80");
    }

    [Token(Token = "0x60023AE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023AE token=0x60023AE RVA=0x6C2000");
    }

    [Token(Token = "0x60023AF")]
    [Address(RVA = "0x1A8FBA0", Offset = "0x1A8E5A0", VA = "0x181A8FBA0")]
    public void RefreshSearchPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023AF token=0x60023AF RVA=0x1A8FBA0");
    }

    [Token(Token = "0x60023B0")]
    [Address(RVA = "0x1A8FCE0", Offset = "0x1A8E6E0", VA = "0x181A8FCE0", Slot = "5")]
    public virtual void UpdateByNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B0 token=0x60023B0 RVA=0x1A8FCE0");
    }

    [Token(Token = "0x60023B1")]
    [Address(RVA = "0x1A90290", Offset = "0x1A8EC90", VA = "0x181A90290")]
    protected void GoStraightCoverPoint(Vector3 goTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B1 token=0x60023B1 RVA=0x1A90290");
    }

    [Token(Token = "0x60023B2")]
    [Address(RVA = "0x1A90620", Offset = "0x1A8F020", VA = "0x181A90620")]
    private void Compare(BotSearchPoint nextSearchPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B2 token=0x60023B2 RVA=0x1A90620");
    }

    [Token(Token = "0x60023B3")]
    [Address(RVA = "0x1A908A0", Offset = "0x1A8F2A0", VA = "0x181A908A0")]
    private BotSearchPoint FindSearchPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B3 token=0x60023B3 RVA=0x1A908A0");
    }

    [Token(Token = "0x60023B4")]
    [Address(RVA = "0x1A908D0", Offset = "0x1A8F2D0", VA = "0x181A908D0")]
    private BotSearchPoint FindTargetPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B4 token=0x60023B4 RVA=0x1A908D0");
    }

    [Token(Token = "0x60023B5")]
    [Address(RVA = "0x1A90B30", Offset = "0x1A8F530", VA = "0x181A90B30")]
    private BotSearchPoint FindEnemyPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B5 token=0x60023B5 RVA=0x1A90B30");
    }

    [Token(Token = "0x60023B6")]
    [Address(RVA = "0x1A90CF0", Offset = "0x1A8F6F0", VA = "0x181A90CF0")]
    private void InPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B6 token=0x60023B6 RVA=0x1A90CF0");
    }

    [Token(Token = "0x60023B7")]
    [Address(RVA = "0x1A91020", Offset = "0x1A8FA20", VA = "0x181A91020")]
    private void RestartFindTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B7 token=0x60023B7 RVA=0x1A91020");
    }

    [Token(Token = "0x60023B8")]
    [Address(RVA = "0x1A91100", Offset = "0x1A8FB00", VA = "0x181A91100")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023B8 token=0x60023B8 RVA=0x1A91100");
    }
}
