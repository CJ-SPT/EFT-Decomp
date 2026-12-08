// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E2")]
public sealed class SetAnimatorLayerWeight : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7B3")]
    [FieldOffset(Offset = "0x10")]
    public int LayerIndex;

    [Token(Token = "0x400E7B4")]
    [FieldOffset(Offset = "0x14")]
    public float Weight;

    [Token(Token = "0x1700279E")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601054E")]
        [Address(RVA = "0xDD5100", Offset = "0xDD3B00", VA = "0x180DD5100", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601054E token=0x601054E RVA=0xDD5100"); }
    }

    [Token(Token = "0x601054F")]
    [Address(RVA = "0xF11D30", Offset = "0xF10730", VA = "0x180F11D30")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601054F token=0x601054F RVA=0xF11D30");
    }

    [Token(Token = "0x6010550")]
    [Address(RVA = "0xF11D70", Offset = "0xF10770", VA = "0x180F11D70", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010550 token=0x6010550 RVA=0xF11D70");
    }

    [Token(Token = "0x6010551")]
    [Address(RVA = "0xF11E50", Offset = "0xF10850", VA = "0x180F11E50", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010551 token=0x6010551 RVA=0xF11E50");
    }

    [Token(Token = "0x6010552")]
    [Address(RVA = "0xF11EE0", Offset = "0xF108E0", VA = "0x180F11EE0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010552 token=0x6010552 RVA=0xF11EE0");
    }

    [Token(Token = "0x6010553")]
    [Address(RVA = "0xF111C0", Offset = "0xF0FBC0", VA = "0x180F111C0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010553 token=0x6010553 RVA=0xF111C0");
    }

    [Token(Token = "0x6010554")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SetAnimatorLayerWeight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010554 token=0x6010554 RVA=0x6C2000");
    }
}
