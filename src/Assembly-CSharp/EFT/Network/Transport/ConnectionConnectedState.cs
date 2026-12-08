// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D16")]
public class ConnectionConnectedState : ConnectionState
{
    [Token(Token = "0x400F392")]
    [FieldOffset(Offset = "0x18")]
    private bool _syn;

    [Token(Token = "0x400F393")]
    [FieldOffset(Offset = "0x19")]
    private bool _asc;

    [Token(Token = "0x60116F3")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ConnectionConnectedState(NetworkConnection connection)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F3 token=0x60116F3 RVA=0x700780");
    }

    [Token(Token = "0x60116F4")]
    [Address(RVA = "0x1047390", Offset = "0x1045D90", VA = "0x181047390")]
    public ConnectionConnectedState(NetworkConnection connection, bool syn, bool asc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F4 token=0x60116F4 RVA=0x1047390");
    }

    [Token(Token = "0x60116F5")]
    [Address(RVA = "0x1047400", Offset = "0x1045E00", VA = "0x181047400", Slot = "4")]
    public override void Enter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F5 token=0x60116F5 RVA=0x1047400");
    }

    [Token(Token = "0x60116F6")]
    [Address(RVA = "0x1047730", Offset = "0x1046130", VA = "0x181047730", Slot = "6")]
    public override void HandelReceive(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F6 token=0x60116F6 RVA=0x1047730");
    }

    [Token(Token = "0x60116F7")]
    [Address(RVA = "0x1047A20", Offset = "0x1046420", VA = "0x181047A20", Slot = "7")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F7 token=0x60116F7 RVA=0x1047A20");
    }

    [Token(Token = "0x60116F8")]
    [Address(RVA = "0x1047BD0", Offset = "0x10465D0", VA = "0x181047BD0", Slot = "8")]
    public override void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F8 token=0x60116F8 RVA=0x1047BD0");
    }

    [Token(Token = "0x60116F9")]
    [Address(RVA = "0x1047C60", Offset = "0x1046660", VA = "0x181047C60", Slot = "10")]
    public override void Disconnect(byte reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116F9 token=0x60116F9 RVA=0x1047C60");
    }

    [Token(Token = "0x60116FA")]
    [Address(RVA = "0x1047D40", Offset = "0x1046740", VA = "0x181047D40", Slot = "11")]
    public override void Send(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116FA token=0x60116FA RVA=0x1047D40");
    }

    [Token(Token = "0x60116FB")]
    [Address(RVA = "0x1047D90", Offset = "0x1046790", VA = "0x181047D90")]
    private void HandelTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116FB token=0x60116FB RVA=0x1047D90");
    }

    [Token(Token = "0x60116FC")]
    [Address(RVA = "0x1047DA0", Offset = "0x10467A0", VA = "0x181047DA0")]
    private void HandelTimeoutClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116FC token=0x60116FC RVA=0x1047DA0");
    }

    [Token(Token = "0x60116FD")]
    [Address(RVA = "0x1048010", Offset = "0x1046A10", VA = "0x181048010")]
    private void HandelSend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116FD token=0x60116FD RVA=0x1048010");
    }
}
