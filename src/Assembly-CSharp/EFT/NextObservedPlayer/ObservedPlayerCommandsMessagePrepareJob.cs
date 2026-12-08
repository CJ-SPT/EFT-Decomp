// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;
using Unity.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B04")]
public struct ObservedPlayerCommandsMessagePrepareJob : IJob
{
    [Token(Token = "0x400EDBF")]
    [FieldOffset(Offset = "0x0")]
    public static int ByteMessageCount;

    [Token(Token = "0x400EDC0")]
    [FieldOffset(Offset = "0x8")]
    public static readonly ArraySegment<byte>[] ByteMessages;

    [Token(Token = "0x400EDC1")]
    [FieldOffset(Offset = "0x10")]
    private static NetworkReader _networkReader;

    [Token(Token = "0x400EDC2")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int[] _observedKeyToIndexMap;

    [Token(Token = "0x400EDC3")]
    [FieldOffset(Offset = "0x20")]
    public static int ObservedPlayerCount;

    [Token(Token = "0x400EDC4")]
    [FieldOffset(Offset = "0x28")]
    public static int[] ObservedPlayers;

    [Token(Token = "0x400EDC5")]
    [FieldOffset(Offset = "0x30")]
    public static readonly ObservedPlayerCommandsMessage[,] Messages;

    [Token(Token = "0x400EDC6")]
    [FieldOffset(Offset = "0x38")]
    public static readonly bool[,] MessageExists;

    [Token(Token = "0x6010CCD")]
    [Address(RVA = "0xFC1410", Offset = "0xFBFE10", VA = "0x180FC1410", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CCD token=0x6010CCD RVA=0xFC1410");
    }

    [Token(Token = "0x6010CCE")]
    [Address(RVA = "0xFC1970", Offset = "0xFC0370", VA = "0x180FC1970")]
    static ObservedPlayerCommandsMessagePrepareJob()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CCE token=0x6010CCE RVA=0xFC1970");
    }
}
