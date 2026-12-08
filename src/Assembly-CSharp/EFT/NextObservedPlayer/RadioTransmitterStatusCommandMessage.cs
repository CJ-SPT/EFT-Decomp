// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A1A")]
public class RadioTransmitterStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E867")]
    [FieldOffset(Offset = "0x10")]
    public RadioTransmitterStatus RadioTransmitterStatus;

    [Token(Token = "0x170027D6")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60106C0")]
        [Address(RVA = "0xF1C280", Offset = "0xF1AC80", VA = "0x180F1C280", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C0 token=0x60106C0 RVA=0xF1C280"); }
    }

    [Token(Token = "0x60106C1")]
    [Address(RVA = "0xF1C290", Offset = "0xF1AC90", VA = "0x180F1C290")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C1 token=0x60106C1 RVA=0xF1C290");
    }

    [Token(Token = "0x60106C2")]
    [Address(RVA = "0xF0F2E0", Offset = "0xF0DCE0", VA = "0x180F0F2E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C2 token=0x60106C2 RVA=0xF0F2E0");
    }

    [Token(Token = "0x60106C3")]
    [Address(RVA = "0xF1C2D0", Offset = "0xF1ACD0", VA = "0x180F1C2D0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C3 token=0x60106C3 RVA=0xF1C2D0");
    }

    [Token(Token = "0x60106C4")]
    [Address(RVA = "0xF1C330", Offset = "0xF1AD30", VA = "0x180F1C330", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C4 token=0x60106C4 RVA=0xF1C330");
    }

    [Token(Token = "0x60106C5")]
    [Address(RVA = "0xC89410", Offset = "0xC87E10", VA = "0x180C89410", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C5 token=0x60106C5 RVA=0xC89410");
    }

    [Token(Token = "0x60106C6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RadioTransmitterStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060106C6 token=0x60106C6 RVA=0x6C2000");
    }
}
