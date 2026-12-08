// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace Comfort.Transceivers;

[Token(Token = "0x2000003")]
public sealed class DataPacketReader
{
    [Token(Token = "0x2000004")]
    public sealed class CustomStream : Stream
    {
        [Token(Token = "0x4000008")]
        [FieldOffset(Offset = "0x28")]
        private byte[] _buffer;

        [Token(Token = "0x4000009")]
        [FieldOffset(Offset = "0x30")]
        private int _offset;

        [Token(Token = "0x400000A")]
        [FieldOffset(Offset = "0x34")]
        private int _count;

        [Token(Token = "0x400000B")]
        [FieldOffset(Offset = "0x38")]
        private int _position;

        [Token(Token = "0x17000002")]
        public override bool CanRead
        {
            [Token(Token = "0x6000015")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "9")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x746A10"); }
        }

        [Token(Token = "0x17000003")]
        public override bool CanSeek
        {
            [Token(Token = "0x6000016")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x746A10"); }
        }

        [Token(Token = "0x17000004")]
        public override bool CanWrite
        {
            [Token(Token = "0x6000017")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x6C3680"); }
        }

        [Token(Token = "0x17000005")]
        public override long Length
        {
            [Token(Token = "0x6000018")]
            [Address(RVA = "0x2772110", Offset = "0x2770B10", VA = "0x182772110", Slot = "13")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x2772110"); }
        }

        [Token(Token = "0x17000006")]
        public override long Position
        {
            [Token(Token = "0x6000019")]
            [Address(RVA = "0x2772120", Offset = "0x2770B20", VA = "0x182772120", Slot = "14")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x2772120"); }
            [Token(Token = "0x600001A")]
            [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0", Slot = "15")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x7C4DB0"); }
        }

        [Token(Token = "0x600000F")]
        [Address(RVA = "0x2771F40", Offset = "0x2770940", VA = "0x182771F40")]
        public void SetSegment(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x2771F40");
        }

        [Token(Token = "0x6000010")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "24")]
        public override void Flush()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x6C2000");
        }

        [Token(Token = "0x6000011")]
        [Address(RVA = "0x2771FB0", Offset = "0x27709B0", VA = "0x182771FB0", Slot = "34")]
        public override long Seek(long offset, SeekOrigin origin)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2771FB0");
        }

        [Token(Token = "0x6000012")]
        [Address(RVA = "0x2771FF0", Offset = "0x27709F0", VA = "0x182771FF0", Slot = "35")]
        public override void SetLength(long value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x2771FF0");
        }

        [Token(Token = "0x6000013")]
        [Address(RVA = "0x2772030", Offset = "0x2770A30", VA = "0x182772030", Slot = "36")]
        public override int Read(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x2772030");
        }

        [Token(Token = "0x6000014")]
        [Address(RVA = "0x27720D0", Offset = "0x2770AD0", VA = "0x1827720D0", Slot = "39")]
        public override void Write(byte[] buffer, int offset, int count)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x27720D0");
        }

        [Token(Token = "0x600001B")]
        [Address(RVA = "0x2772130", Offset = "0x2770B30", VA = "0x182772130")]
        public CustomStream()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x2772130");
        }
    }

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x10")]
    private readonly BinaryReceiver _receiver;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x18")]
    private readonly CustomStream _stream;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x20")]
    private readonly BinaryReader _reader;

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x2771900", Offset = "0x2770300", VA = "0x182771900")]
    public DataPacketReader(BinaryReceiver receiver)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x2771900");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x2771AE0", Offset = "0x27704E0", VA = "0x182771AE0")]
    public int Transceive(ref ArraySegment<byte> segment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x2771AE0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x2771E50", Offset = "0x2770850", VA = "0x182771E50")]
    private void TransceivePacket(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2771E50");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x2771EF0", Offset = "0x27708F0", VA = "0x182771EF0")]
    public DataPacketReader(BinaryReceiver P_0, int P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x2771EF0");
    }
}
