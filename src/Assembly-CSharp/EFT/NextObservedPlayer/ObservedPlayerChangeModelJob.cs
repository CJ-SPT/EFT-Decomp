// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B03")]
public struct ObservedPlayerChangeModelJob : IJobParallelFor
{
    [Token(Token = "0x400EDB9")]
    [FieldOffset(Offset = "0x0")]
    public static int ObservedPlayerCount;

    [Token(Token = "0x400EDBA")]
    [FieldOffset(Offset = "0x8")]
    public static int[] ObservedPlayers;

    [Token(Token = "0x400EDBB")]
    [FieldOffset(Offset = "0x10")]
    public static ObservedPlayerModel[] ObservedPlayerModels;

    [Token(Token = "0x400EDBC")]
    [FieldOffset(Offset = "0x18")]
    public static int CommandsMessageCount;

    [Token(Token = "0x400EDBD")]
    [FieldOffset(Offset = "0x20")]
    public static ObservedPlayerCommandsMessage[,] CommandsMessages;

    [Token(Token = "0x400EDBE")]
    [FieldOffset(Offset = "0x28")]
    public static bool[,] CommandsMessageExists;

    [Token(Token = "0x6010CCB")]
    [Address(RVA = "0xFC10B0", Offset = "0xFBFAB0", VA = "0x180FC10B0", Slot = "4")]
    public void Execute(int observedPlayerIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CCB token=0x6010CCB RVA=0xFC10B0");
    }

    [Token(Token = "0x6010CCC")]
    [Address(RVA = "0xFC1350", Offset = "0xFBFD50", VA = "0x180FC1350")]
    static ObservedPlayerChangeModelJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CCC token=0x6010CCC RVA=0xFC1350");
    }
}
