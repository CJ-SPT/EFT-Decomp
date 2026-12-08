// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x2001703")]
public sealed class CmdSyncEffects : ISerializableMessage
{
    [Token(Token = "0x400892E")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string ProfileId__BackingField;

    [Token(Token = "0x17001668")]
    public string ProfileId
    {
        [Token(Token = "0x6009603")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009603 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfileId__BackingField;
        }
        [Token(Token = "0x6009604")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009604 token=0x6009604 RVA=0x700780"); }
    }

    [Token(Token = "0x6009605")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdSyncEffects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009605 token=0x6009605 RVA=0x6C2000");
    }

    [Token(Token = "0x6009606")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public CmdSyncEffects(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009606 token=0x6009606 RVA=0x700780");
    }

    [Token(Token = "0x6009607")]
    [Address(RVA = "0xF16740", Offset = "0xF15140", VA = "0x180F16740", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009607 token=0x6009607 RVA=0xF16740");
    }

    [Token(Token = "0x6009608")]
    [Address(RVA = "0xF16760", Offset = "0xF15160", VA = "0x180F16760", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009608 token=0x6009608 RVA=0xF16760");
    }
}
