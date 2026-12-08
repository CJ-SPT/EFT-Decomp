// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032A8")]
[Obfuscation(Exclude = true)]
public sealed class HalloweenSyncStateEvent : SyncEventFromServer
{
    [Token(Token = "0x40105AA")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private EEventState EventState__BackingField;

    [Token(Token = "0x17003150")]
    public EEventState EventState
    {
        [Token(Token = "0x6013338")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013338 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EventState__BackingField;
        }
        [Token(Token = "0x6013339")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013339 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EventState__BackingField = value;
        }
    }

    [Token(Token = "0x601333A")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(EEventState eventState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601333A token=0x601333A RVA=0x121E840");
    }

    [Token(Token = "0x601333B")]
    [Address(RVA = "0x1221AF0", Offset = "0x12204F0", VA = "0x181221AF0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601333B token=0x601333B RVA=0x1221AF0");
    }

    [Token(Token = "0x601333C")]
    [Address(RVA = "0x1221B50", Offset = "0x1220550", VA = "0x181221B50", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601333C token=0x601333C RVA=0x1221B50");
    }

    [Token(Token = "0x601333D")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601333D token=0x601333D RVA=0x121E910");
    }

    [Token(Token = "0x601333E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HalloweenSyncStateEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601333E token=0x601333E RVA=0x6C2000");
    }
}
