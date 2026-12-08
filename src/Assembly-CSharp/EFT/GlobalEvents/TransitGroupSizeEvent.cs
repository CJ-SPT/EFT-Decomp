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

[Token(Token = "0x2003277")]
[Obfuscation(Exclude = true)]
public sealed class TransitGroupSizeEvent : SyncEventFromServer
{
    [Token(Token = "0x401054D")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private int PointId__BackingField;

    [Token(Token = "0x401054E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Dictionary<int, byte> Sizes__BackingField;

    [Token(Token = "0x17003128")]
    public int PointId
    {
        [Token(Token = "0x6013251")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013251 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.PointId__BackingField;
        }
        [Token(Token = "0x6013252")]
        [Address(RVA = "0x7D6760", Offset = "0x7D5160", VA = "0x1807D6760")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013252 nativeRVA=0x7D6760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.PointId__BackingField = value;
        }
    }

    [Token(Token = "0x17003129")]
    public Dictionary<int, byte> Sizes
    {
        [Token(Token = "0x6013253")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013253 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sizes__BackingField;
        }
        [Token(Token = "0x6013254")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013254 token=0x6013254 RVA=0x710A20"); }
    }

    [Token(Token = "0x6013255")]
    [Address(RVA = "0xBC8270", Offset = "0xBC6C70", VA = "0x180BC8270")]
    public void Invoke(int pointId, Dictionary<int, byte> playerSizes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013255 token=0x6013255 RVA=0xBC8270");
    }

    [Token(Token = "0x6013256")]
    [Address(RVA = "0x121B050", Offset = "0x1219A50", VA = "0x18121B050", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013256 token=0x6013256 RVA=0x121B050");
    }

    [Token(Token = "0x6013257")]
    [Address(RVA = "0x121B3C0", Offset = "0x1219DC0", VA = "0x18121B3C0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013257 token=0x6013257 RVA=0x121B3C0");
    }

    [Token(Token = "0x6013258")]
    [Address(RVA = "0x121B620", Offset = "0x121A020", VA = "0x18121B620", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013258 token=0x6013258 RVA=0x121B620");
    }

    [Token(Token = "0x6013259")]
    [Address(RVA = "0x121B670", Offset = "0x121A070", VA = "0x18121B670")]
    public TransitGroupSizeEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013259 token=0x6013259 RVA=0x121B670");
    }
}
