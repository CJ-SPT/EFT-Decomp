// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F5")]
public sealed class StartSearchContentMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7FE")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private string SearchSoundName__BackingField;

    [Token(Token = "0x170027B1")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105C2")]
        [Address(RVA = "0xF166F0", Offset = "0xF150F0", VA = "0x180F166F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C2 token=0x60105C2 RVA=0xF166F0"); }
    }

    [Token(Token = "0x170027B2")]
    public string SearchSoundName
    {
        [Token(Token = "0x60105C3")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060105C3 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SearchSoundName__BackingField;
        }
        [Token(Token = "0x60105C4")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C4 token=0x60105C4 RVA=0x700780"); }
    }

    [Token(Token = "0x60105C5")]
    [Address(RVA = "0xF16700", Offset = "0xF15100", VA = "0x180F16700")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C5 token=0x60105C5 RVA=0xF16700");
    }

    [Token(Token = "0x60105C6")]
    [Address(RVA = "0xF16740", Offset = "0xF15140", VA = "0x180F16740", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C6 token=0x60105C6 RVA=0xF16740");
    }

    [Token(Token = "0x60105C7")]
    [Address(RVA = "0xF16760", Offset = "0xF15160", VA = "0x180F16760", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C7 token=0x60105C7 RVA=0xF16760");
    }

    [Token(Token = "0x60105C8")]
    [Address(RVA = "0xF167D0", Offset = "0xF151D0", VA = "0x180F167D0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C8 token=0x60105C8 RVA=0xF167D0");
    }

    [Token(Token = "0x60105C9")]
    [Address(RVA = "0xF16840", Offset = "0xF15240", VA = "0x180F16840", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105C9 token=0x60105C9 RVA=0xF16840");
    }

    [Token(Token = "0x60105CA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public StartSearchContentMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105CA token=0x60105CA RVA=0x6C2000");
    }
}
