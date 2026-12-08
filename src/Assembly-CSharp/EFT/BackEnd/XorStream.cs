// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace EFT.BackEnd;

[Token(Token = "0x2003667")]
public class XorStream : Stream
{
    [Token(Token = "0x40116AF")]
    [FieldOffset(Offset = "0x28")]
    private readonly Stream _baseStream;

    [Token(Token = "0x40116B0")]
    [FieldOffset(Offset = "0x30")]
    private readonly byte _xorKey;

    [Token(Token = "0x170036B5")]
    public override bool CanRead
    {
        [Token(Token = "0x6014D82")]
        [Address(RVA = "0x1420040", Offset = "0x141EA40", VA = "0x181420040", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D82 token=0x6014D82 RVA=0x1420040"); }
    }

    [Token(Token = "0x170036B6")]
    public override bool CanSeek
    {
        [Token(Token = "0x6014D83")]
        [Address(RVA = "0x1420070", Offset = "0x141EA70", VA = "0x181420070", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D83 token=0x6014D83 RVA=0x1420070"); }
    }

    [Token(Token = "0x170036B7")]
    public override bool CanWrite
    {
        [Token(Token = "0x6014D84")]
        [Address(RVA = "0x14200A0", Offset = "0x141EAA0", VA = "0x1814200A0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D84 token=0x6014D84 RVA=0x14200A0"); }
    }

    [Token(Token = "0x170036B8")]
    public override long Length
    {
        [Token(Token = "0x6014D85")]
        [Address(RVA = "0x14200D0", Offset = "0x141EAD0", VA = "0x1814200D0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D85 token=0x6014D85 RVA=0x14200D0"); }
    }

    [Token(Token = "0x170036B9")]
    public override long Position
    {
        [Token(Token = "0x6014D86")]
        [Address(RVA = "0x1420100", Offset = "0x141EB00", VA = "0x181420100", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D86 token=0x6014D86 RVA=0x1420100"); }
        [Token(Token = "0x6014D87")]
        [Address(RVA = "0x1420130", Offset = "0x141EB30", VA = "0x181420130", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D87 token=0x6014D87 RVA=0x1420130"); }
    }

    [Token(Token = "0x6014D81")]
    [Address(RVA = "0x141FF80", Offset = "0x141E980", VA = "0x18141FF80")]
    public XorStream(Stream baseStream, byte xorKey = 13)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D81 token=0x6014D81 RVA=0x141FF80");
    }

    [Token(Token = "0x6014D88")]
    [Address(RVA = "0x1420160", Offset = "0x141EB60", VA = "0x181420160", Slot = "24")]
    public override void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D88 token=0x6014D88 RVA=0x1420160");
    }

    [Token(Token = "0x6014D89")]
    [Address(RVA = "0x1420190", Offset = "0x141EB90", VA = "0x181420190", Slot = "36")]
    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D89 token=0x6014D89 RVA=0x1420190");
    }

    [Token(Token = "0x6014D8A")]
    [Address(RVA = "0x1420230", Offset = "0x141EC30", VA = "0x181420230", Slot = "34")]
    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D8A token=0x6014D8A RVA=0x1420230");
    }

    [Token(Token = "0x6014D8B")]
    [Address(RVA = "0x1420260", Offset = "0x141EC60", VA = "0x181420260", Slot = "35")]
    public override void SetLength(long value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D8B token=0x6014D8B RVA=0x1420260");
    }

    [Token(Token = "0x6014D8C")]
    [Address(RVA = "0x1420290", Offset = "0x141EC90", VA = "0x181420290", Slot = "39")]
    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D8C token=0x6014D8C RVA=0x1420290");
    }

    [Token(Token = "0x6014D8D")]
    [Address(RVA = "0x1420380", Offset = "0x141ED80", VA = "0x181420380", Slot = "23")]
    protected override void Dispose(bool disposing)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D8D token=0x6014D8D RVA=0x1420380");
    }
}
