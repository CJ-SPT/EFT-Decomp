// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E7")]
public sealed class CmdGetRadiotransmitterDataMessage : ISerializableMessage
{
    [Token(Token = "0x40088FC")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string PlayerProfileID__BackingField;

    [Token(Token = "0x17001638")]
    public string PlayerProfileID
    {
        [Token(Token = "0x6009536")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009536 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerProfileID__BackingField;
        }
        [Token(Token = "0x6009537")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009537 token=0x6009537 RVA=0x700780"); }
    }

    [Token(Token = "0x6009538")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdGetRadiotransmitterDataMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009538 token=0x6009538 RVA=0x6C2000");
    }

    [Token(Token = "0x6009539")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CmdGetRadiotransmitterDataMessage(string playerProfileID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009539 token=0x6009539 RVA=0x700780");
    }

    [Token(Token = "0x600953A")]
    [Address(RVA = "0xF16740", Offset = "0xF15140", VA = "0x180F16740", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600953A token=0x600953A RVA=0xF16740");
    }

    [Token(Token = "0x600953B")]
    [Address(RVA = "0xF16760", Offset = "0xF15160", VA = "0x180F16760", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600953B token=0x600953B RVA=0xF16760");
    }
}
