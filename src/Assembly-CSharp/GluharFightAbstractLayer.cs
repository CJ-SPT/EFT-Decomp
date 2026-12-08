// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000401")]
public abstract class GluharFightAbstractLayer : BossKillaLayer
{
    [Token(Token = "0x40014DA")]
    [FieldOffset(Offset = "0xD0")]
    protected CustomNavigationPoint _pointToProtect;

    [Token(Token = "0x40014DB")]
    [FieldOffset(Offset = "0xD8")]
    protected Vector3 _protecttionPos;

    [Token(Token = "0x40014DC")]
    [FieldOffset(Offset = "0xE4")]
    private float _adaptiveGoodDistSqrt;

    [Token(Token = "0x40014DD")]
    [FieldOffset(Offset = "0xE8")]
    [CompilerGenerated]
    private BossGluhar _gluhar__BackingField;

    [Token(Token = "0x1700055F")]
    protected BossGluhar _gluhar
    {
        [Token(Token = "0x6001C68")]
        [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06001C68 nativeRVA=0x722EC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._gluhar__BackingField;
        }
        [Token(Token = "0x6001C69")]
        [Address(RVA = "0x722ED0", Offset = "0x7218D0", VA = "0x180722ED0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C69 token=0x6001C69 RVA=0x722ED0"); }
    }

    [Token(Token = "0x6001C6A")]
    [Address(RVA = "0x13E0F80", Offset = "0x13DF980", VA = "0x1813E0F80")]
    public GluharFightAbstractLayer([NotNull] BotOwner owner, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C6A token=0x6001C6A RVA=0x13E0F80");
    }

    [Token(Token = "0x6001C6B")]
    [Address(RVA = "0x13E4920", Offset = "0x13E3320", VA = "0x1813E4920")]
    public void SetBoss(BossGluhar gluhar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C6B token=0x6001C6B RVA=0x13E4920");
    }
}
