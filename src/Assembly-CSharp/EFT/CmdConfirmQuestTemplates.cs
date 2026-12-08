// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT;

[Token(Token = "0x20016F5")]
public sealed class CmdConfirmQuestTemplates : ISerializableMessage
{
    [Token(Token = "0x400891B")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string PlayerProfileID__BackingField;

    [Token(Token = "0x400891C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string Error__BackingField;

    [Token(Token = "0x17001657")]
    public string PlayerProfileID
    {
        [Token(Token = "0x60095AC")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095AC nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerProfileID__BackingField;
        }
        [Token(Token = "0x60095AD")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095AD token=0x60095AD RVA=0x700780"); }
    }

    [Token(Token = "0x17001658")]
    public string Error
    {
        [Token(Token = "0x60095AE")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060095AE nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Error__BackingField;
        }
        [Token(Token = "0x60095AF")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095AF token=0x60095AF RVA=0x759C30"); }
    }

    [Token(Token = "0x60095B0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CmdConfirmQuestTemplates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B0 token=0x60095B0 RVA=0x6C2000");
    }

    [Token(Token = "0x60095B1")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public CmdConfirmQuestTemplates(string profileId, string error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B1 token=0x60095B1 RVA=0x6FF8D0");
    }

    [Token(Token = "0x60095B2")]
    [Address(RVA = "0x24F59D0", Offset = "0x24F43D0", VA = "0x1824F59D0", Slot = "4")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B2 token=0x60095B2 RVA=0x24F59D0");
    }

    [Token(Token = "0x60095B3")]
    [Address(RVA = "0x24F5A10", Offset = "0x24F4410", VA = "0x1824F5A10", Slot = "5")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060095B3 token=0x60095B3 RVA=0x24F5A10");
    }
}
