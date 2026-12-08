// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000502")]
public abstract class BotAbstractMeds : BotData
{
    [Token(Token = "0x4001B93")]
    [FieldOffset(Offset = "0x18")]
    protected List<Meds> _medsList;

    [Token(Token = "0x4001B94")]
    [FieldOffset(Offset = "0x20")]
    protected Action<bool> _callback;

    [Token(Token = "0x4001B95")]
    [FieldOffset(Offset = "0x28")]
    protected float _nextPosibleUseTime;

    [Token(Token = "0x4001B96")]
    [FieldOffset(Offset = "0x2C")]
    private bool _using;

    [Token(Token = "0x4001B97")]
    [FieldOffset(Offset = "0x2D")]
    private bool _lastIsCanceled;

    [Token(Token = "0x170005E4")]
    public bool Using
    {
        [Token(Token = "0x6002517")]
        [Address(RVA = "0x1AB6A50", Offset = "0x1AB5450", VA = "0x181AB6A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002517 token=0x6002517 RVA=0x1AB6A50"); }
        [Token(Token = "0x6002518")]
        [Address(RVA = "0x1AB6A70", Offset = "0x1AB5470", VA = "0x181AB6A70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002518 token=0x6002518 RVA=0x1AB6A70"); }
    }

    [Token(Token = "0x6002519")]
    [Address(RVA = "0x1AB6AA0", Offset = "0x1AB54A0", VA = "0x181AB6AA0")]
    protected BotAbstractMeds(BotOwner owner, Action<bool> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002519 token=0x6002519 RVA=0x1AB6AA0");
    }

    [Token(Token = "0x600251A")]
    [Address(RVA = "0x1AB6C20", Offset = "0x1AB5620", VA = "0x181AB6C20", Slot = "4")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600251A token=0x600251A RVA=0x1AB6C20");
    }

    [Token(Token = "0x600251B")]
    [Address(RVA = "0x1AB6CC0", Offset = "0x1AB56C0", VA = "0x181AB6CC0")]
    public void CancelCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600251B token=0x600251B RVA=0x1AB6CC0");
    }

    [Token(Token = "0x600251C")]
    [Address(RVA = "0x1AB6E90", Offset = "0x1AB5890", VA = "0x181AB6E90")]
    private void OnBeingHitAction(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600251C token=0x600251C RVA=0x1AB6E90");
    }

    [Token(Token = "0x600251D")]
    [Address(RVA = "0x1AB6EA0", Offset = "0x1AB58A0", VA = "0x181AB6EA0", Slot = "5")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600251D token=0x600251D RVA=0x1AB6EA0");
    }
}
