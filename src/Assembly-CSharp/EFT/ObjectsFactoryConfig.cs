// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D14")]
public sealed class ObjectsFactoryConfig
{
    [Token(Token = "0x400AAE4")]
    [FieldOffset(Offset = "0x10")]
    public readonly int AmmoPoolSize;

    [Token(Token = "0x400AAE5")]
    [FieldOffset(Offset = "0x14")]
    public readonly int WeaponsPoolSize;

    [Token(Token = "0x400AAE6")]
    [FieldOffset(Offset = "0x18")]
    public readonly int MagsPoolSize;

    [Token(Token = "0x400AAE7")]
    [FieldOffset(Offset = "0x1C")]
    public readonly int ItemsPoolSize;

    [Token(Token = "0x400AAE8")]
    [FieldOffset(Offset = "0x20")]
    public readonly int PlayersPoolSize;

    [Token(Token = "0x400AAE9")]
    [FieldOffset(Offset = "0x0")]
    private static ObjectsFactoryConfig _default;

    [Token(Token = "0x400AAEA")]
    [FieldOffset(Offset = "0x8")]
    public static ObjectsFactoryConfig Zero;

    [Token(Token = "0x17001CA9")]
    public static ObjectsFactoryConfig Default
    {
        [Token(Token = "0x600BFC2")]
        [Address(RVA = "0x950BF0", Offset = "0x94F5F0", VA = "0x180950BF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC2 token=0x600BFC2 RVA=0x950BF0"); }
    }

    [Token(Token = "0x600BFC0")]
    [Address(RVA = "0x950B50", Offset = "0x94F550", VA = "0x180950B50")]
    public ObjectsFactoryConfig(int ammoPoolSize, int weaponsPoolSize, int magsPoolSize, int itemsPoolSize, int playersPoolSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC0 token=0x600BFC0 RVA=0x950B50");
    }

    [Token(Token = "0x600BFC1")]
    [Address(RVA = "0x950B70", Offset = "0x94F570", VA = "0x180950B70")]
    public static ObjectsFactoryConfig Create(
        int ammoPoolSize,
        int weaponsPoolSize,
        int magsPoolSize,
        int itemsPoolSize,
        int playersPoolSize
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC1 token=0x600BFC1 RVA=0x950B70");
    }

    [Token(Token = "0x600BFC3")]
    [Address(RVA = "0x950DF0", Offset = "0x94F7F0", VA = "0x180950DF0")]
    public int GetPoolSizeForResourceType(ResourceType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC3 token=0x600BFC3 RVA=0x950DF0");
    }

    [Token(Token = "0x600BFC4")]
    [Address(RVA = "0x950E30", Offset = "0x94F830", VA = "0x180950E30")]
    static ObjectsFactoryConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BFC4 token=0x600BFC4 RVA=0x950E30");
    }
}
