// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003281")]
[Obfuscation(Exclude = true)]
public sealed class BaseReconnectEvent : SyncEventFromServer
{
    [Token(Token = "0x401056C")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PlayerRaidID__BackingField;

    [Token(Token = "0x17003138")]
    public int PlayerRaidID
    {
        [Token(Token = "0x6013294")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013294 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PlayerRaidID__BackingField;
        }
        [Token(Token = "0x6013295")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013295 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PlayerRaidID__BackingField = value;
        }
    }

    [Token(Token = "0x6013296")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013296 token=0x6013296 RVA=0x121E840");
    }

    [Token(Token = "0x6013297")]
    [Address(RVA = "0x121E850", Offset = "0x121D250", VA = "0x18121E850", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013297 token=0x6013297 RVA=0x121E850");
    }

    [Token(Token = "0x6013298")]
    [Address(RVA = "0x121E8B0", Offset = "0x121D2B0", VA = "0x18121E8B0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013298 token=0x6013298 RVA=0x121E8B0");
    }

    [Token(Token = "0x6013299")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013299 token=0x6013299 RVA=0x121E910");
    }

    [Token(Token = "0x601329A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BaseReconnectEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601329A token=0x601329A RVA=0x6C2000");
    }
}
