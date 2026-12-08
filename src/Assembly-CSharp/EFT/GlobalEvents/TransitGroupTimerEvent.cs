// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003278")]
[Obfuscation(Exclude = true)]
public sealed class TransitGroupTimerEvent : SyncEventFromServer
{
    [Token(Token = "0x401054F")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PointId__BackingField;

    [Token(Token = "0x4010550")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Dictionary<int, ushort> Timers__BackingField;

    [Token(Token = "0x1700312A")]
    public int PointId
    {
        [Token(Token = "0x601325A")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601325A nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointId__BackingField;
        }
        [Token(Token = "0x601325B")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0601325B nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointId__BackingField = value;
        }
    }

    [Token(Token = "0x1700312B")]
    public Dictionary<int, ushort> Timers
    {
        [Token(Token = "0x601325C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0601325C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Timers__BackingField;
        }
        [Token(Token = "0x601325D")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601325D token=0x601325D RVA=0x710A20"); }
    }

    [Token(Token = "0x601325E")]
    [Address(RVA = "0xBC8270", Offset = "0xBC6C70", VA = "0x180BC8270")]
    public void Invoke(int pointId, Dictionary<int, ushort> playerTimers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601325E token=0x601325E RVA=0xBC8270");
    }

    [Token(Token = "0x601325F")]
    [Address(RVA = "0x121B720", Offset = "0x121A120", VA = "0x18121B720", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601325F token=0x601325F RVA=0x121B720");
    }

    [Token(Token = "0x6013260")]
    [Address(RVA = "0x121BA90", Offset = "0x121A490", VA = "0x18121BA90", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013260 token=0x6013260 RVA=0x121BA90");
    }

    [Token(Token = "0x6013261")]
    [Address(RVA = "0x121BCF0", Offset = "0x121A6F0", VA = "0x18121BCF0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013261 token=0x6013261 RVA=0x121BCF0");
    }

    [Token(Token = "0x6013262")]
    [Address(RVA = "0x121BD40", Offset = "0x121A740", VA = "0x18121BD40")]
    public TransitGroupTimerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013262 token=0x6013262 RVA=0x121BD40");
    }
}
