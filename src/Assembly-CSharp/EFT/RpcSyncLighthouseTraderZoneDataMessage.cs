// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016FE")]
public sealed class RpcSyncLighthouseTraderZoneDataMessage : ISerializableMessage
{
    [Token(Token = "0x4008927")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private LighthouseTraderZoneData Data__BackingField;

    [Token(Token = "0x17001661")]
    public LighthouseTraderZoneData Data
    {
        [Token(Token = "0x60095DF")]
        [Address(RVA = "0x1044D40", Offset = "0x1043740", VA = "0x181044D40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095DF token=0x60095DF RVA=0x1044D40"); }
        [Token(Token = "0x60095E0")]
        [Address(RVA = "0x1044D50", Offset = "0x1043750", VA = "0x181044D50")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E0 token=0x60095E0 RVA=0x1044D50"); }
    }

    [Token(Token = "0x60095E1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSyncLighthouseTraderZoneDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E1 token=0x60095E1 RVA=0x6C2000");
    }

    [Token(Token = "0x60095E2")]
    [Address(RVA = "0x1044D50", Offset = "0x1043750", VA = "0x181044D50")]
    public RpcSyncLighthouseTraderZoneDataMessage(LighthouseTraderZoneData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E2 token=0x60095E2 RVA=0x1044D50");
    }

    [Token(Token = "0x60095E3")]
    [Address(RVA = "0x24F7830", Offset = "0x24F6230", VA = "0x1824F7830", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E3 token=0x60095E3 RVA=0x24F7830");
    }

    [Token(Token = "0x60095E4")]
    [Address(RVA = "0x24F79F0", Offset = "0x24F63F0", VA = "0x1824F79F0")]
    public void SerializeLighthouse(NetworkWriter writer, LighthouseTraderZonePlayerData lighthouseTraderZonePlayerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E4 token=0x60095E4 RVA=0x24F79F0");
    }

    [Token(Token = "0x60095E5")]
    [Address(RVA = "0x24F7A40", Offset = "0x24F6440", VA = "0x1824F7A40", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E5 token=0x60095E5 RVA=0x24F7A40");
    }

    [Token(Token = "0x60095E6")]
    [Address(RVA = "0x24F7ED0", Offset = "0x24F68D0", VA = "0x1824F7ED0")]
    public LighthouseTraderZonePlayerData DeserializeLighthouse(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095E6 token=0x60095E6 RVA=0x24F7ED0");
    }
}
