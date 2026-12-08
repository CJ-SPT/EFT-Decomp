// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using Unity.Collections;

namespace AnimationSystem.RootMotionTable;

[Token(Token = "0x2000011")]
internal sealed class RootMotionBinaryReader
{
    [StructLayout(LayoutKind.Explicit)]
    [Token(Token = "0x2000012")]
    private struct IntFloat
    {
        [Token(Token = "0x400004C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int Int;

        [Token(Token = "0x400004D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float Float;
    }

    [Token(Token = "0x4000049")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly NativeArray<byte> _data;

    [Token(Token = "0x400004A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private byte[] _stringBuffer;

    [Token(Token = "0x400004B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int Position__BackingField;

    [Token(Token = "0x1700001D")]
    public int Position
    {
        [Token(Token = "0x600006E")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=0x75EB90"); }
        [Token(Token = "0x600006F")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=0x75EBA0"); }
    }

    [Token(Token = "0x1700001E")]
    public int Length
    {
        [Token(Token = "0x6000070")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=0x78F5F0"); }
    }

    [Token(Token = "0x6000071")]
    [Address(RVA = "0x1F2FE90", Offset = "0x1F2E890", VA = "0x181F2FE90")]
    public RootMotionBinaryReader(NativeArray<byte> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000071 token=0x6000071 RVA=0x1F2FE90");
    }

    [Token(Token = "0x6000072")]
    [Address(RVA = "0x4BA9200", Offset = "0x4BA7C00", VA = "0x184BA9200")]
    public byte ReadByte()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000072 token=0x6000072 RVA=0x4BA9200");
    }

    [Token(Token = "0x6000073")]
    [Address(RVA = "0x4BA9270", Offset = "0x4BA7C70", VA = "0x184BA9270")]
    public bool ReadBoolean()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000073 token=0x6000073 RVA=0x4BA9270");
    }

    [Token(Token = "0x6000074")]
    [Address(RVA = "0x4BA9290", Offset = "0x4BA7C90", VA = "0x184BA9290")]
    public short ReadInt16()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000074 token=0x6000074 RVA=0x4BA9290");
    }

    [Token(Token = "0x6000075")]
    [Address(RVA = "0x4BA9310", Offset = "0x4BA7D10", VA = "0x184BA9310")]
    public int ReadInt32()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=0x4BA9310");
    }

    [Token(Token = "0x6000076")]
    [Address(RVA = "0x4BA93B0", Offset = "0x4BA7DB0", VA = "0x184BA93B0")]
    public float ReadSingle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x4BA93B0");
    }

    [Token(Token = "0x6000077")]
    [Address(RVA = "0x4BA93D0", Offset = "0x4BA7DD0", VA = "0x184BA93D0")]
    public string ReadString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x4BA93D0");
    }

    [Token(Token = "0x6000078")]
    [Address(RVA = "0x4BA9610", Offset = "0x4BA8010", VA = "0x184BA9610")]
    private int Read7BitEncodedInt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x4BA9610");
    }

    [Token(Token = "0x6000079")]
    [Address(RVA = "0x4BA96A0", Offset = "0x4BA80A0", VA = "0x184BA96A0")]
    private void EnsureAvailable(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x4BA96A0");
    }
}
