// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000019")]
internal class PartialStream : Stream
{
    [Token(Token = "0x4000042")]
    [FieldOffset(Offset = "0x28")]
    private readonly Stream _originalStream;

    [Token(Token = "0x4000043")]
    [FieldOffset(Offset = "0x30")]
    private readonly long _length;

    [Token(Token = "0x4000044")]
    [FieldOffset(Offset = "0x38")]
    private readonly long _startPosition;

    [Token(Token = "0x4000045")]
    [FieldOffset(Offset = "0x40")]
    private readonly long _endPosition;

    [Token(Token = "0x17000014")]
    public override bool CanRead
    {
        [Token(Token = "0x6000056")]
        [Address(RVA = "0x1420040", Offset = "0x141EA40", VA = "0x181420040", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=0x1420040"); }
    }

    [Token(Token = "0x17000015")]
    public override bool CanSeek
    {
        [Token(Token = "0x6000057")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=0x6C3680"); }
    }

    [Token(Token = "0x17000016")]
    public override bool CanWrite
    {
        [Token(Token = "0x6000058")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x6C3680"); }
    }

    [Token(Token = "0x17000017")]
    public override long Length
    {
        [Token(Token = "0x6000059")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x78C440"); }
    }

    [Token(Token = "0x17000018")]
    public override long Position
    {
        [Token(Token = "0x600005A")]
        [Address(RVA = "0x287BCB0", Offset = "0x287A6B0", VA = "0x18287BCB0", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x287BCB0"); }
        [Token(Token = "0x600005B")]
        [Address(RVA = "0x287BCF0", Offset = "0x287A6F0", VA = "0x18287BCF0", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x287BCF0"); }
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x287BD30", Offset = "0x287A730", VA = "0x18287BD30")]
    public PartialStream(Stream stream, long length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x287BD30");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x287BE20", Offset = "0x287A820", VA = "0x18287BE20", Slot = "36")]
    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x287BE20");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x1420160", Offset = "0x141EB60", VA = "0x181420160", Slot = "24")]
    public override void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x1420160");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x287BF20", Offset = "0x287A920", VA = "0x18287BF20", Slot = "34")]
    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x287BF20");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x287BF60", Offset = "0x287A960", VA = "0x18287BF60", Slot = "35")]
    public override void SetLength(long value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x287BF60");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x287BFA0", Offset = "0x287A9A0", VA = "0x18287BFA0", Slot = "39")]
    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x287BFA0");
    }
}
