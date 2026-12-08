// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016FA")]
public sealed class RpcSendLeftHandDataMessage : ISerializableMessage
{
    [Token(Token = "0x20016FB")]
    public struct LeftHandData
    {
        [Token(Token = "0x4008923")]
        [FieldOffset(Offset = "0x0")]
        public bool IsUsing;

        [Token(Token = "0x4008924")]
        [FieldOffset(Offset = "0x8")]
        public string ItemId;
    }

    [Token(Token = "0x4008922")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private LeftHandData Data__BackingField;

    [Token(Token = "0x1700165E")]
    public LeftHandData Data
    {
        [Token(Token = "0x60095CD")]
        [Address(RVA = "0x1044D40", Offset = "0x1043740", VA = "0x181044D40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095CD token=0x60095CD RVA=0x1044D40"); }
        [Token(Token = "0x60095CE")]
        [Address(RVA = "0x24F7140", Offset = "0x24F5B40", VA = "0x1824F7140")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095CE token=0x60095CE RVA=0x24F7140"); }
    }

    [Token(Token = "0x60095CF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcSendLeftHandDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095CF token=0x60095CF RVA=0x6C2000");
    }

    [Token(Token = "0x60095D0")]
    [Address(RVA = "0x24F7140", Offset = "0x24F5B40", VA = "0x1824F7140")]
    public RpcSendLeftHandDataMessage(LeftHandData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D0 token=0x60095D0 RVA=0x24F7140");
    }

    [Token(Token = "0x60095D1")]
    [Address(RVA = "0x24F71A0", Offset = "0x24F5BA0", VA = "0x1824F71A0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D1 token=0x60095D1 RVA=0x24F71A0");
    }

    [Token(Token = "0x60095D2")]
    [Address(RVA = "0x24F7240", Offset = "0x24F5C40", VA = "0x1824F7240", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095D2 token=0x60095D2 RVA=0x24F7240");
    }
}
