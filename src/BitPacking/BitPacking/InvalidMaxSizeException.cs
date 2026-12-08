// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace BitPacking;

[Token(Token = "0x2000017")]
public sealed class InvalidMaxSizeException : Exception
{
    [Token(Token = "0x4000112")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private int Size__BackingField;

    [Token(Token = "0x4000113")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private uint MaxSize__BackingField;

    [Token(Token = "0x4000114")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private byte[] Bytes__BackingField;

    [Token(Token = "0x4000115")]
    [FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private int BitsRead__BackingField;

    [Token(Token = "0x4000116")]
    [FieldOffset(Offset = "0xA4")]
    [CompilerGenerated]
    private int BytesRead__BackingField;

    [Token(Token = "0x17000027")]
    public int Size
    {
        [Token(Token = "0x60000CD")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CD token=0x60000CD RVA=0x85C030"); }
        [Token(Token = "0x60000CE")]
        [Address(RVA = "0x85C040", Offset = "0x85AA40", VA = "0x18085C040")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CE token=0x60000CE RVA=0x85C040"); }
    }

    [Token(Token = "0x17000028")]
    public uint MaxSize
    {
        [Token(Token = "0x60000CF")]
        [Address(RVA = "0x13E9B80", Offset = "0x13E8580", VA = "0x1813E9B80")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CF token=0x60000CF RVA=0x13E9B80"); }
        [Token(Token = "0x60000D0")]
        [Address(RVA = "0x13EA870", Offset = "0x13E9270", VA = "0x1813EA870")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D0 token=0x60000D0 RVA=0x13EA870"); }
    }

    [Token(Token = "0x17000029")]
    public byte[] Bytes
    {
        [Token(Token = "0x60000D1")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D1 token=0x60000D1 RVA=0x702D40"); }
        [Token(Token = "0x60000D2")]
        [Address(RVA = "0x722AA0", Offset = "0x7214A0", VA = "0x180722AA0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D2 token=0x60000D2 RVA=0x722AA0"); }
    }

    [Token(Token = "0x1700002A")]
    public int BitsRead
    {
        [Token(Token = "0x60000D3")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D3 token=0x60000D3 RVA=0x7298B0"); }
        [Token(Token = "0x60000D4")]
        [Address(RVA = "0x7298C0", Offset = "0x7282C0", VA = "0x1807298C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D4 token=0x60000D4 RVA=0x7298C0"); }
    }

    [Token(Token = "0x1700002B")]
    public int BytesRead
    {
        [Token(Token = "0x60000D5")]
        [Address(RVA = "0x7298D0", Offset = "0x7282D0", VA = "0x1807298D0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D5 token=0x60000D5 RVA=0x7298D0"); }
        [Token(Token = "0x60000D6")]
        [Address(RVA = "0x7298E0", Offset = "0x7282E0", VA = "0x1807298E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D6 token=0x60000D6 RVA=0x7298E0"); }
    }

    [Token(Token = "0x60000D7")]
    [Address(RVA = "0x260EE80", Offset = "0x260D880", VA = "0x18260EE80")]
    public InvalidMaxSizeException(int size, uint maxSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D7 token=0x60000D7 RVA=0x260EE80");
    }

    [Token(Token = "0x60000D8")]
    [Address(RVA = "0x260EF00", Offset = "0x260D900", VA = "0x18260EF00")]
    public InvalidMaxSizeException(int size, uint maxSize, IBitReader bitReader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D8 token=0x60000D8 RVA=0x260EF00");
    }

    [Token(Token = "0x60000D9")]
    [Address(RVA = "0x260F040", Offset = "0x260DA40", VA = "0x18260F040", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D9 token=0x60000D9 RVA=0x260F040");
    }
}
