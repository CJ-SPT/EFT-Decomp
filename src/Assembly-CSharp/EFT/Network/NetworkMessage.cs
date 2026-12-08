// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D0C")]
public struct NetworkMessage
{
    [Token(Token = "0x400F363")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private NetworkConnection Connection__BackingField;

    [Token(Token = "0x400F364")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private NetworkChannel Channel__BackingField;

    [Token(Token = "0x400F365")]
    [FieldOffset(Offset = "0xA")]
    [CompilerGenerated]
    private short MessageType__BackingField;

    [Token(Token = "0x400F366")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private ArraySegment<byte> buffer__BackingField;

    [Token(Token = "0x17002AD7")]
    public NetworkConnection Connection
    {
        [Token(Token = "0x60116C3")]
        [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C3 token=0x60116C3 RVA=0x9B4CF0"); }
        [Token(Token = "0x60116C4")]
        [Address(RVA = "0xAB4690", Offset = "0xAB3090", VA = "0x180AB4690")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C4 token=0x60116C4 RVA=0xAB4690"); }
    }

    [Token(Token = "0x17002AD8")]
    public NetworkChannel Channel
    {
        [Token(Token = "0x60116C5")]
        [Address(RVA = "0x1044D00", Offset = "0x1043700", VA = "0x181044D00")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C5 token=0x60116C5 RVA=0x1044D00"); }
        [Token(Token = "0x60116C6")]
        [Address(RVA = "0x1044D10", Offset = "0x1043710", VA = "0x181044D10")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C6 token=0x60116C6 RVA=0x1044D10"); }
    }

    [Token(Token = "0x17002AD9")]
    public short MessageType
    {
        [Token(Token = "0x60116C7")]
        [Address(RVA = "0x1044D20", Offset = "0x1043720", VA = "0x181044D20")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C7 token=0x60116C7 RVA=0x1044D20"); }
        [Token(Token = "0x60116C8")]
        [Address(RVA = "0x1044D30", Offset = "0x1043730", VA = "0x181044D30")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C8 token=0x60116C8 RVA=0x1044D30"); }
    }

    [Token(Token = "0x17002ADA")]
    public ArraySegment<byte> buffer
    {
        [Token(Token = "0x60116C9")]
        [Address(RVA = "0x1044D40", Offset = "0x1043740", VA = "0x181044D40")]
        [CompilerGenerated]
        readonly get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116C9 token=0x60116C9 RVA=0x1044D40"); }
        [Token(Token = "0x60116CA")]
        [Address(RVA = "0x1044D50", Offset = "0x1043750", VA = "0x181044D50")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116CA token=0x60116CA RVA=0x1044D50"); }
    }

    [Token(Token = "0x60116CB")]
    public T ReadMessage<T>()
        where T : ISerializableMessage, new()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116CB token=0x60116CB RVA=unavailable");
    }
}
