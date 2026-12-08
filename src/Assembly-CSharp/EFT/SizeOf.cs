// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016E3")]
public sealed class SizeOf : ISerializableMessage
{
    [Token(Token = "0x40088F5")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string Size__BackingField;

    [Token(Token = "0x17001631")]
    public string Size
    {
        [Token(Token = "0x6009518")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06009518 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Size__BackingField;
        }
        [Token(Token = "0x6009519")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009519 token=0x6009519 RVA=0x700780"); }
    }

    [Token(Token = "0x600951A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SizeOf()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600951A token=0x600951A RVA=0x6C2000");
    }

    [Token(Token = "0x600951B")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public SizeOf(string Size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600951B token=0x600951B RVA=0x700780");
    }

    [Token(Token = "0x600951C")]
    [Address(RVA = "0xF16740", Offset = "0xF15140", VA = "0x180F16740", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600951C token=0x600951C RVA=0xF16740");
    }

    [Token(Token = "0x600951D")]
    [Address(RVA = "0xF16760", Offset = "0xF15160", VA = "0x180F16760", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600951D token=0x600951D RVA=0xF16760");
    }
}
