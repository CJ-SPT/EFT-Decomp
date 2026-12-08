// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using BitPacking;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT.Interactive.SecretExfiltrations;

[Token(Token = "0x200362B")]
[Obfuscation(Exclude = true)]
public class SecretExfiltrationPointFoundShareEvent : SyncEventFromServer
{
    [Token(Token = "0x4011546")]
    [FieldOffset(Offset = "0x18")]
    public string GroupId;

    [Token(Token = "0x4011547")]
    [FieldOffset(Offset = "0x20")]
    public string TeamId;

    [Token(Token = "0x4011548")]
    [FieldOffset(Offset = "0x28")]
    public string ExitName;

    [Token(Token = "0x6014C40")]
    [Address(RVA = "0x1402750", Offset = "0x1401150", VA = "0x181402750", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C40 token=0x6014C40 RVA=0x1402750");
    }

    [Token(Token = "0x6014C41")]
    [Address(RVA = "0x1402850", Offset = "0x1401250", VA = "0x181402850", Slot = "11")]
    public override void Serialize(ref IBitWriterStream writerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C41 token=0x6014C41 RVA=0x1402850");
    }

    [Token(Token = "0x6014C42")]
    [Address(RVA = "0x14028F0", Offset = "0x14012F0", VA = "0x1814028F0", Slot = "12")]
    public override void Deserialize(ref IBitReaderStream readerStream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C42 token=0x6014C42 RVA=0x14028F0");
    }

    [Token(Token = "0x6014C43")]
    [Address(RVA = "0x1402AE0", Offset = "0x14014E0", VA = "0x181402AE0")]
    public void Invoke(string groupId, string teamId, string exitName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C43 token=0x6014C43 RVA=0x1402AE0");
    }

    [Token(Token = "0x6014C44")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SecretExfiltrationPointFoundShareEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C44 token=0x6014C44 RVA=0x6C2000");
    }
}
