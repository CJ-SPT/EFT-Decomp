// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D17")]
public class ConnectionConnectingState : ConnectionState
{
    [Token(Token = "0x400F394")]
    [FieldOffset(Offset = "0x18")]
    private bool _syn;

    [Token(Token = "0x400F395")]
    [FieldOffset(Offset = "0x19")]
    private bool _asc;

    [Token(Token = "0x400F396")]
    [FieldOffset(Offset = "0x1C")]
    private float _connectingStartTime;

    [Token(Token = "0x400F397")]
    [FieldOffset(Offset = "0x20")]
    private uint _lastSendConnect;

    [Token(Token = "0x60116FE")]
    [Address(RVA = "0x10480E0", Offset = "0x1046AE0", VA = "0x1810480E0")]
    public ConnectionConnectingState(NetworkConnection connection, bool syn, bool asc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116FE token=0x60116FE RVA=0x10480E0");
    }

    [Token(Token = "0x60116FF")]
    [Address(RVA = "0x1048150", Offset = "0x1046B50", VA = "0x181048150", Slot = "4")]
    public override void Enter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116FF token=0x60116FF RVA=0x1048150");
    }

    [Token(Token = "0x6011700")]
    [Address(RVA = "0x10484A0", Offset = "0x1046EA0", VA = "0x1810484A0", Slot = "6")]
    public override void HandelReceive(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011700 token=0x6011700 RVA=0x10484A0");
    }

    [Token(Token = "0x6011701")]
    [Address(RVA = "0x1048720", Offset = "0x1047120", VA = "0x181048720", Slot = "7")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011701 token=0x6011701 RVA=0x1048720");
    }

    [Token(Token = "0x6011702")]
    [Address(RVA = "0x10487B0", Offset = "0x10471B0", VA = "0x1810487B0", Slot = "11")]
    public override void Send(NetworkMessagePooled message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011702 token=0x6011702 RVA=0x10487B0");
    }

    [Token(Token = "0x6011703")]
    [Address(RVA = "0x1048820", Offset = "0x1047220", VA = "0x181048820")]
    private void SendConnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011703 token=0x6011703 RVA=0x1048820");
    }

    [Token(Token = "0x6011704")]
    [Address(RVA = "0x1048870", Offset = "0x1047270", VA = "0x181048870")]
    public void HandelResendConnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011704 token=0x6011704 RVA=0x1048870");
    }

    [Token(Token = "0x6011705")]
    [Address(RVA = "0x10488F0", Offset = "0x10472F0", VA = "0x1810488F0")]
    private void HandelTimeout()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011705 token=0x6011705 RVA=0x10488F0");
    }

    [Token(Token = "0x6011706")]
    [Address(RVA = "0x1048B30", Offset = "0x1047530", VA = "0x181048B30", Slot = "10")]
    public override void Disconnect(byte reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011706 token=0x6011706 RVA=0x1048B30");
    }
}
