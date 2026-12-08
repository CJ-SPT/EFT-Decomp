// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D1A")]
public abstract class ConnectionState
{
    [Token(Token = "0x400F399")]
    [FieldOffset(Offset = "0x10")]
    public NetworkConnection Connection;

    [Token(Token = "0x601170D")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected ConnectionState(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601170D token=0x601170D RVA=0x700780");
    }

    [Token(Token = "0x601170E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void Enter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601170E token=0x601170E RVA=0x6C2000");
    }

    [Token(Token = "0x601170F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Exit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601170F token=0x601170F RVA=0x6C2000");
    }

    [Token(Token = "0x6011710")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public virtual void HandelReceive(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011710 token=0x6011710 RVA=0x6C2000");
    }

    [Token(Token = "0x6011711")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011711 token=0x6011711 RVA=0x6C2000");
    }

    [Token(Token = "0x6011712")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011712 token=0x6011712 RVA=0x6C2000");
    }

    [Token(Token = "0x6011713")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "9")]
    public virtual void Connect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011713 token=0x6011713 RVA=0x6C2000");
    }

    [Token(Token = "0x6011714")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public virtual void Disconnect(byte reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011714 token=0x6011714 RVA=0x6C2000");
    }

    [Token(Token = "0x6011715")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public virtual void Send(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011715 token=0x6011715 RVA=0x6C2000");
    }
}
