// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016EA")]
public sealed class CmdRequestProfileMessage : ISerializableMessage
{
    [Token(Token = "0x4008901")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Id__BackingField;

    [Token(Token = "0x1700163D")]
    public string Id
    {
        [Token(Token = "0x600954C")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600954C nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Id__BackingField;
        }
        [Token(Token = "0x600954D")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600954D token=0x600954D RVA=0x700780"); }
    }

    [Token(Token = "0x600954E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdRequestProfileMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600954E token=0x600954E RVA=0x6C2000");
    }

    [Token(Token = "0x600954F")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CmdRequestProfileMessage(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600954F token=0x600954F RVA=0x700780");
    }

    [Token(Token = "0x6009550")]
    [Address(RVA = "0xF16740", Offset = "0xF15140", VA = "0x180F16740", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009550 token=0x6009550 RVA=0xF16740");
    }

    [Token(Token = "0x6009551")]
    [Address(RVA = "0xF16760", Offset = "0xF15160", VA = "0x180F16760", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009551 token=0x6009551 RVA=0xF16760");
    }
}
