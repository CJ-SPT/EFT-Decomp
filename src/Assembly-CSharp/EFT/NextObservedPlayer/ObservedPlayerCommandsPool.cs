// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A39")]
public static class ObservedPlayerCommandsPool
{
    [Token(Token = "0x400E8CA")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<CommandMessageType, ObjectPool<ICommandMessage>> _commandsPool;

    [Token(Token = "0x400E8CB")]
    [FieldOffset(Offset = "0x8")]
    private static bool _poolInited;

    [Token(Token = "0x601077B")]
    [Address(RVA = "0xF3E8D0", Offset = "0xF3D2D0", VA = "0x180F3E8D0")]
    private static void InitializePool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601077B token=0x601077B RVA=0xF3E8D0");
    }

    [Token(Token = "0x601077C")]
    public static T GetCommand<T>(CommandMessageType commandType)
        where T : ICommandMessage
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601077C token=0x601077C RVA=unavailable");
    }

    [Token(Token = "0x601077D")]
    [Address(RVA = "0xF3ECC0", Offset = "0xF3D6C0", VA = "0x180F3ECC0")]
    public static ICommandMessage GetCommand(CommandMessageType commandType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601077D token=0x601077D RVA=0xF3ECC0");
    }

    [Token(Token = "0x601077E")]
    [Address(RVA = "0xF3ED40", Offset = "0xF3D740", VA = "0x180F3ED40")]
    public static void ReturnCommand(ICommandMessage commandMessage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601077E token=0x601077E RVA=0xF3ED40");
    }

    [Token(Token = "0x601077F")]
    [Address(RVA = "0xF3EE10", Offset = "0xF3D810", VA = "0x180F3EE10")]
    private static ObjectPool<ICommandMessage> GetPool(CommandMessageType commandType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601077F token=0x601077F RVA=0xF3EE10");
    }

    [Token(Token = "0x6010780")]
    [Address(RVA = "0xF3EF30", Offset = "0xF3D930", VA = "0x180F3EF30")]
    public static void ClearPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010780 token=0x6010780 RVA=0xF3EF30");
    }
}
