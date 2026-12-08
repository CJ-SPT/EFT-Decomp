// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x2001700")]
public sealed class RpcReceiveProfileMessage : ISerializableMessage
{
    [Token(Token = "0x4008929")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x400892A")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private byte[] Data__BackingField;

    [Token(Token = "0x17001663")]
    public string Id
    {
        [Token(Token = "0x60095ED")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095ED nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x60095EE")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095EE token=0x60095EE RVA=0x700780"); }
    }

    [Token(Token = "0x17001664")]
    public byte[] Data
    {
        [Token(Token = "0x60095EF")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095EF nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Data__BackingField;
        }
        [Token(Token = "0x60095F0")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095F0 token=0x60095F0 RVA=0x759C30"); }
    }

    [Token(Token = "0x60095F1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcReceiveProfileMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095F1 token=0x60095F1 RVA=0x6C2000");
    }

    [Token(Token = "0x60095F2")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public RpcReceiveProfileMessage(string id, byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095F2 token=0x60095F2 RVA=0x6FF8D0");
    }

    [Token(Token = "0x60095F3")]
    [Address(RVA = "0x24F86D0", Offset = "0x24F70D0", VA = "0x1824F86D0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095F3 token=0x60095F3 RVA=0x24F86D0");
    }

    [Token(Token = "0x60095F4")]
    [Address(RVA = "0x24F8730", Offset = "0x24F7130", VA = "0x1824F8730", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095F4 token=0x60095F4 RVA=0x24F8730");
    }
}
