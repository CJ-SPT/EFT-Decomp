// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016FD")]
public sealed class RpcSendClientRadioTransmitterDataMessage : ISerializableMessage
{
    [Token(Token = "0x4008926")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private RadioTransmitterData Data__BackingField;

    [Token(Token = "0x17001660")]
    public RadioTransmitterData Data
    {
        [Token(Token = "0x60095D9")]
        [Address(RVA = "0x7FA000", Offset = "0x7F8A00", VA = "0x1807FA000")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D9 token=0x60095D9 RVA=0x7FA000"); }
        [Token(Token = "0x60095DA")]
        [Address(RVA = "0x9C4AD0", Offset = "0x9C34D0", VA = "0x1809C4AD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095DA token=0x60095DA RVA=0x9C4AD0"); }
    }

    [Token(Token = "0x60095DB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSendClientRadioTransmitterDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095DB token=0x60095DB RVA=0x6C2000");
    }

    [Token(Token = "0x60095DC")]
    [Address(RVA = "0x9C4AD0", Offset = "0x9C34D0", VA = "0x1809C4AD0")]
    public RpcSendClientRadioTransmitterDataMessage(RadioTransmitterData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095DC token=0x60095DC RVA=0x9C4AD0");
    }

    [Token(Token = "0x60095DD")]
    [Address(RVA = "0x24F74B0", Offset = "0x24F5EB0", VA = "0x1824F74B0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095DD token=0x60095DD RVA=0x24F74B0");
    }

    [Token(Token = "0x60095DE")]
    [Address(RVA = "0x24F7650", Offset = "0x24F6050", VA = "0x1824F7650", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095DE token=0x60095DE RVA=0x24F7650");
    }
}
