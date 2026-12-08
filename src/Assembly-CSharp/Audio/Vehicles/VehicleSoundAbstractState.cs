// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.Vehicles;

[Token(Token = "0x20010F6")]
internal abstract class VehicleSoundAbstractState
{
    [Token(Token = "0x4006840")]
    [FieldOffset(Offset = "0x10")]
    protected readonly VehicleMovementSoundContext Context;

    [Token(Token = "0x170010F7")]
    public abstract EVehicleMovementStatus Status
    {
        [Token(Token = "0x6006FB0")]
        get;
    }

    [Token(Token = "0x170010F8")]
    public bool IsCurrent
    {
        [Token(Token = "0x6006FB1")]
        [Address(RVA = "0x21B7E30", Offset = "0x21B6830", VA = "0x1821B7E30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FB1 token=0x6006FB1 RVA=0x21B7E30"); }
    }

    [Token(Token = "0x6006FB2")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected VehicleSoundAbstractState(VehicleMovementSoundContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FB2 token=0x6006FB2 RVA=0x700780");
    }

    [Token(Token = "0x6006FB3")]
    [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "5")]
    public virtual EVehicleMovementStatus Run()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FB3 token=0x6006FB3 RVA=0xB5A720");
    }

    [Token(Token = "0x6006FB4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FB4 token=0x6006FB4 RVA=0x6C2000");
    }

    [Token(Token = "0x6006FB5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Exit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FB5 token=0x6006FB5 RVA=0x6C2000");
    }
}
