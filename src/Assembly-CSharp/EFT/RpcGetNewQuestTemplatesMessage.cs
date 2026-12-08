// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F4")]
public sealed class RpcGetNewQuestTemplatesMessage : ISerializableMessage
{
    [Token(Token = "0x400891A")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private byte[] Data__BackingField;

    [Token(Token = "0x17001656")]
    public byte[] Data
    {
        [Token(Token = "0x60095A6")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095A6 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Data__BackingField;
        }
        [Token(Token = "0x60095A7")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095A7 token=0x60095A7 RVA=0x700780"); }
    }

    [Token(Token = "0x60095A8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RpcGetNewQuestTemplatesMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095A8 token=0x60095A8 RVA=0x6C2000");
    }

    [Token(Token = "0x60095A9")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public RpcGetNewQuestTemplatesMessage(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095A9 token=0x60095A9 RVA=0x700780");
    }

    [Token(Token = "0x60095AA")]
    [Address(RVA = "0x24F6F30", Offset = "0x24F5930", VA = "0x1824F6F30", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095AA token=0x60095AA RVA=0x24F6F30");
    }

    [Token(Token = "0x60095AB")]
    [Address(RVA = "0x24F3DA0", Offset = "0x24F27A0", VA = "0x1824F3DA0", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095AB token=0x60095AB RVA=0x24F3DA0");
    }
}
