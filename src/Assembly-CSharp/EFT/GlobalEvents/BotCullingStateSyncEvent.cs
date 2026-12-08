// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Reflection;
using BitPacking;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003283")]
[Obfuscation(Exclude = true)]
public sealed class BotCullingStateSyncEvent : SyncEventFromServer
{
    [Token(Token = "0x401056E")]
    [FieldOffset(Offset = "0x18")]
    public HashSet<int> CullingForceHide;

    [Token(Token = "0x60132A2")]
    [Address(RVA = "0x121E9E0", Offset = "0x121D3E0", VA = "0x18121E9E0", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A2 token=0x60132A2 RVA=0x121E9E0");
    }

    [Token(Token = "0x60132A3")]
    [Address(RVA = "0x121EC30", Offset = "0x121D630", VA = "0x18121EC30", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A3 token=0x60132A3 RVA=0x121EC30");
    }

    [Token(Token = "0x60132A4")]
    [Address(RVA = "0x121EDF0", Offset = "0x121D7F0", VA = "0x18121EDF0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A4 token=0x60132A4 RVA=0x121EDF0");
    }

    [Token(Token = "0x60132A5")]
    [Address(RVA = "0x121EE80", Offset = "0x121D880", VA = "0x18121EE80")]
    public BotCullingStateSyncEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132A5 token=0x60132A5 RVA=0x121EE80");
    }
}
