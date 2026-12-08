// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000418")]
public abstract class BaseAbstractKojaniyLayer : BaseLogicLayer
{
    [Token(Token = "0x400151C")]
    [FieldOffset(Offset = "0x90")]
    protected Vector3? _firstAppearPos;

    [Token(Token = "0x400151D")]
    [FieldOffset(Offset = "0xA0")]
    private Vector3 _lootPosition;

    [Token(Token = "0x400151E")]
    [FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private IBossKojaniy _bossKojaniy__BackingField;

    [Token(Token = "0x17000563")]
    protected IBossKojaniy _bossKojaniy
    {
        [Token(Token = "0x6001D0A")]
        [Address(RVA = "0x722BC0", Offset = "0x7215C0", VA = "0x180722BC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001D0A nativeRVA=0x722BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bossKojaniy__BackingField;
        }
        [Token(Token = "0x6001D0B")]
        [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D0B token=0x6001D0B RVA=0x722BD0"); }
    }

    [Token(Token = "0x6001D0C")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public BaseAbstractKojaniyLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D0C token=0x6001D0C RVA=0xF206C0");
    }

    [Token(Token = "0x6001D0D")]
    [Address(RVA = "0x13EFCC0", Offset = "0x13EE6C0", VA = "0x1813EFCC0")]
    public void SetCarePosition(Vector3 lootPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D0D token=0x6001D0D RVA=0x13EFCC0");
    }

    [Token(Token = "0x6001D0E")]
    [Address(RVA = "0x13EFCE0", Offset = "0x13EE6E0", VA = "0x1813EFCE0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D0E token=0x6001D0E RVA=0x13EFCE0");
    }

    [Token(Token = "0x6001D0F")]
    [Address(RVA = "0x13EFDF0", Offset = "0x13EE7F0", VA = "0x1813EFDF0")]
    public HashSet<Vector3> GetCarePos(HashSet<Vector3> prevPositions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D0F token=0x6001D0F RVA=0x13EFDF0");
    }

    [Token(Token = "0x6001D10")]
    [Address(RVA = "0x13F0090", Offset = "0x13EEA90", VA = "0x1813F0090")]
    protected void SetBossData(IBossKojaniy bossData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D10 token=0x6001D10 RVA=0x13F0090");
    }

    [Token(Token = "0x6001D11")]
    protected abstract bool ShallAttack();

    [Token(Token = "0x6001D12")]
    [Address(RVA = "0x13F0240", Offset = "0x13EEC40", VA = "0x1813F0240")]
    protected bool SomeOneSeeEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D12 token=0x6001D12 RVA=0x13F0240");
    }

    [Token(Token = "0x6001D13")]
    [Address(RVA = "0x13F0560", Offset = "0x13EEF60", VA = "0x1813F0560")]
    private void OnThrowRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D13 token=0x6001D13 RVA=0x13F0560");
    }

    [Token(Token = "0x6001D14")]
    [Address(RVA = "0x13F0660", Offset = "0x13EF060", VA = "0x1813F0660", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D14 token=0x6001D14 RVA=0x13F0660");
    }
}
