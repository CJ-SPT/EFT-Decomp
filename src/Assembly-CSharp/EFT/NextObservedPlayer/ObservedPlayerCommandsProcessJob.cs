// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A89")]
public struct ObservedPlayerCommandsProcessJob : IJobParallelFor
{
    [Token(Token = "0x400EB0C")]
    private const int BREADTH_SIZE = 256;

    [Token(Token = "0x400EB0D")]
    private const int DEPTH_SIZE = 1024;

    [Token(Token = "0x400EB0E")]
    [FieldOffset(Offset = "0x0")]
    public static int Count;

    [Token(Token = "0x400EB0F")]
    [FieldOffset(Offset = "0x8")]
    public static bool[,] Exists;

    [Token(Token = "0x400EB10")]
    [FieldOffset(Offset = "0x10")]
    public static ObservedPlayerCommandsMessage[,] Messages;

    [Token(Token = "0x400EB11")]
    [FieldOffset(Offset = "0x18")]
    public static ObservedPlayerModel[] Models;

    [Token(Token = "0x6010A30")]
    [Address(RVA = "0xF78610", Offset = "0xF77010", VA = "0x180F78610", Slot = "4")]
    public void Execute(int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A30 token=0x6010A30 RVA=0xF78610");
    }

    [Token(Token = "0x6010A31")]
    [Address(RVA = "0xF78950", Offset = "0xF77350", VA = "0x180F78950")]
    static ObservedPlayerCommandsProcessJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010A31 token=0x6010A31 RVA=0xF78950");
    }
}
