// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003282")]
[Obfuscation(Exclude = true)]
public class BotsCrowdSpawnEvent : SyncEventFromServer
{
    [Token(Token = "0x401056D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidId__BackingField;

    [Token(Token = "0x17003139")]
    public int PlayerRaidId
    {
        [Token(Token = "0x601329B")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601329B nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidId__BackingField;
        }
        [Token(Token = "0x601329C")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601329C nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidId__BackingField = value;
        }
    }

    [Token(Token = "0x601329D")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(int playerRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601329D token=0x601329D RVA=0x121E840");
    }

    [Token(Token = "0x601329E")]
    [Address(RVA = "0x121E920", Offset = "0x121D320", VA = "0x18121E920", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601329E token=0x601329E RVA=0x121E920");
    }

    [Token(Token = "0x601329F")]
    [Address(RVA = "0x121E980", Offset = "0x121D380", VA = "0x18121E980", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601329F token=0x601329F RVA=0x121E980");
    }

    [Token(Token = "0x60132A0")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A0 token=0x60132A0 RVA=0x121E910");
    }

    [Token(Token = "0x60132A1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BotsCrowdSpawnEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A1 token=0x60132A1 RVA=0x6C2000");
    }
}
