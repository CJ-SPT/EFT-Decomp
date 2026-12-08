// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A13")]
public sealed class LoadAmmoToCamoraCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E84C")]
    [FieldOffset(Offset = "0x10")]
    public bool LoadAmmo;

    [Token(Token = "0x400E84D")]
    [FieldOffset(Offset = "0x11")]
    public bool RemoveShell;

    [Token(Token = "0x400E84E")]
    [FieldOffset(Offset = "0x14")]
    public int CamoraIndex;

    [Token(Token = "0x400E84F")]
    [FieldOffset(Offset = "0x18")]
    public MongoID AmmoToLoad;

    [Token(Token = "0x170027CF")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601068F")]
        [Address(RVA = "0xF1A870", Offset = "0xF19270", VA = "0x180F1A870", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601068F token=0x601068F RVA=0xF1A870"); }
    }

    [Token(Token = "0x6010690")]
    [Address(RVA = "0xF1A880", Offset = "0xF19280", VA = "0x180F1A880")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010690 token=0x6010690 RVA=0xF1A880");
    }

    [Token(Token = "0x6010691")]
    [Address(RVA = "0xF1A8C0", Offset = "0xF192C0", VA = "0x180F1A8C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010691 token=0x6010691 RVA=0xF1A8C0");
    }

    [Token(Token = "0x6010692")]
    [Address(RVA = "0xF1AAF0", Offset = "0xF194F0", VA = "0x180F1AAF0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010692 token=0x6010692 RVA=0xF1AAF0");
    }

    [Token(Token = "0x6010693")]
    [Address(RVA = "0xF1AC80", Offset = "0xF19680", VA = "0x180F1AC80", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010693 token=0x6010693 RVA=0xF1AC80");
    }

    [Token(Token = "0x6010694")]
    [Address(RVA = "0xF1AD40", Offset = "0xF19740", VA = "0x180F1AD40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010694 token=0x6010694 RVA=0xF1AD40");
    }

    [Token(Token = "0x6010695")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoadAmmoToCamoraCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010695 token=0x6010695 RVA=0x6C2000");
    }
}
