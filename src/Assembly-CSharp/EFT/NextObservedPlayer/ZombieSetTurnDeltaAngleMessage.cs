// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A05")]
public class ZombieSetTurnDeltaAngleMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E828")]
    [FieldOffset(Offset = "0x10")]
    public float TurnDeltaAngle;

    [Token(Token = "0x170027C1")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601062D")]
        [Address(RVA = "0xF188E0", Offset = "0xF172E0", VA = "0x180F188E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601062D token=0x601062D RVA=0xF188E0"); }
    }

    [Token(Token = "0x601062E")]
    [Address(RVA = "0xF188F0", Offset = "0xF172F0", VA = "0x180F188F0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601062E token=0x601062E RVA=0xF188F0");
    }

    [Token(Token = "0x601062F")]
    [Address(RVA = "0xF17310", Offset = "0xF15D10", VA = "0x180F17310", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601062F token=0x601062F RVA=0xF17310");
    }

    [Token(Token = "0x6010630")]
    [Address(RVA = "0xF17390", Offset = "0xF15D90", VA = "0x180F17390", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010630 token=0x6010630 RVA=0xF17390");
    }

    [Token(Token = "0x6010631")]
    [Address(RVA = "0xC89410", Offset = "0xC87E10", VA = "0x180C89410", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010631 token=0x6010631 RVA=0xC89410");
    }

    [Token(Token = "0x6010632")]
    [Address(RVA = "0xF18930", Offset = "0xF17330", VA = "0x180F18930", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010632 token=0x6010632 RVA=0xF18930");
    }

    [Token(Token = "0x6010633")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ZombieSetTurnDeltaAngleMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010633 token=0x6010633 RVA=0x6C2000");
    }
}
