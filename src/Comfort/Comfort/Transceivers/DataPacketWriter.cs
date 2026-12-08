// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace Comfort.Transceivers;

[Token(Token = "0x2000005")]
public sealed class DataPacketWriter : BinaryWriter
{
    [Token(Token = "0x400000C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly byte[] Header;

    [Token(Token = "0x400000D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private Transceiver _transceiver;

    [Token(Token = "0x400000E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly Action _disposeCallback;

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x2772180", Offset = "0x2770B80", VA = "0x182772180")]
    public DataPacketWriter(Transceiver transceiver, [Optional] Action disposeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x2772180");
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x2772320", Offset = "0x2770D20", VA = "0x182772320", Slot = "7")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x2772320");
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x2772420", Offset = "0x2770E20", VA = "0x182772420", Slot = "8")]
    public override void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=0x2772420");
    }

    [Token(Token = "0x600001F")]
    [Address(RVA = "0x2772710", Offset = "0x2771110", VA = "0x182772710")]
    private static void WriteCount(byte[] buffer, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001F token=0x600001F RVA=0x2772710");
    }

    [Token(Token = "0x6000020")]
    [Address(RVA = "0x2772760", Offset = "0x2771160", VA = "0x182772760")]
    static DataPacketWriter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000020 token=0x6000020 RVA=0x2772760");
    }
}
