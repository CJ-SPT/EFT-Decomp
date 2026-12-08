// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x2000018")]
internal class ProtectiveStream : Stream
{
    [Token(Token = "0x4000041")]
    [FieldOffset(Offset = "0x28")]
    private readonly Stream _originalStream;

    [Token(Token = "0x1700000F")]
    public override bool CanRead
    {
        [Token(Token = "0x600004A")]
        [Address(RVA = "0x1420040", Offset = "0x141EA40", VA = "0x181420040", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x1420040"); }
    }

    [Token(Token = "0x17000010")]
    public override bool CanSeek
    {
        [Token(Token = "0x600004B")]
        [Address(RVA = "0x1420070", Offset = "0x141EA70", VA = "0x181420070", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x1420070"); }
    }

    [Token(Token = "0x17000011")]
    public override bool CanWrite
    {
        [Token(Token = "0x600004C")]
        [Address(RVA = "0x14200A0", Offset = "0x141EAA0", VA = "0x1814200A0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x14200A0"); }
    }

    [Token(Token = "0x17000012")]
    public override long Length
    {
        [Token(Token = "0x600004D")]
        [Address(RVA = "0x14200D0", Offset = "0x141EAD0", VA = "0x1814200D0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x14200D0"); }
    }

    [Token(Token = "0x17000013")]
    public override long Position
    {
        [Token(Token = "0x600004E")]
        [Address(RVA = "0x1420100", Offset = "0x141EB00", VA = "0x181420100", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x1420100"); }
        [Token(Token = "0x600004F")]
        [Address(RVA = "0x1420130", Offset = "0x141EB30", VA = "0x181420130", Slot = "15")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x1420130"); }
    }

    [Token(Token = "0x6000050")]
    [Address(RVA = "0x287BBB0", Offset = "0x287A5B0", VA = "0x18287BBB0")]
    public ProtectiveStream(Stream stream)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=0x287BBB0");
    }

    [Token(Token = "0x6000051")]
    [Address(RVA = "0x1420230", Offset = "0x141EC30", VA = "0x181420230", Slot = "34")]
    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=0x1420230");
    }

    [Token(Token = "0x6000052")]
    [Address(RVA = "0x287BC50", Offset = "0x287A650", VA = "0x18287BC50", Slot = "36")]
    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=0x287BC50");
    }

    [Token(Token = "0x6000053")]
    [Address(RVA = "0x287BC80", Offset = "0x287A680", VA = "0x18287BC80", Slot = "39")]
    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=0x287BC80");
    }

    [Token(Token = "0x6000054")]
    [Address(RVA = "0x1420160", Offset = "0x141EB60", VA = "0x181420160", Slot = "24")]
    public override void Flush()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=0x1420160");
    }

    [Token(Token = "0x6000055")]
    [Address(RVA = "0x1420260", Offset = "0x141EC60", VA = "0x181420260", Slot = "35")]
    public override void SetLength(long value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=0x1420260");
    }
}
