// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027A4")]
public sealed class ServerMetricsConfig
{
    [Token(Token = "0x400DDEF")]
    [FieldOffset(Offset = "0x10")]
    public uint[] Keys;

    [Token(Token = "0x400DDF0")]
    [FieldOffset(Offset = "0x18")]
    public uint[] NetProcessingBins;

    [Token(Token = "0x400DDF1")]
    [FieldOffset(Offset = "0x20")]
    public uint[] RenderBins;

    [Token(Token = "0x400DDF2")]
    [FieldOffset(Offset = "0x28")]
    public uint[] GameUpdateBins;

    [Token(Token = "0x400DDF3")]
    [FieldOffset(Offset = "0x30")]
    public uint[] MaxRtt;

    [Token(Token = "0x400DDF4")]
    [FieldOffset(Offset = "0x38")]
    public uint[] MaxLoss;

    [Token(Token = "0x400DDF5")]
    [FieldOffset(Offset = "0x40")]
    public uint[] MaxClientServerTimeDiff;

    [Token(Token = "0x400DDF6")]
    [FieldOffset(Offset = "0x48")]
    public uint[] MaxClientServerTimeDiffByPlayer;

    [Token(Token = "0x400DDF7")]
    [FieldOffset(Offset = "0x50")]
    public uint[] MaxPacketsQueueCount;

    [Token(Token = "0x400DDF8")]
    [FieldOffset(Offset = "0x58")]
    public uint[] MaxPacketsQueueTime;

    [Token(Token = "0x400DDF9")]
    [FieldOffset(Offset = "0x60")]
    public uint[] FixedUpdate;

    [Token(Token = "0x400DDFA")]
    [FieldOffset(Offset = "0x68")]
    public uint[] FrameWithoutFixedUpdates;

    [Token(Token = "0x400DDFB")]
    [FieldOffset(Offset = "0x70")]
    public uint[] ReceivedPacketsCount;

    [Token(Token = "0x400DDFC")]
    [FieldOffset(Offset = "0x78")]
    public uint[] UnprocessedPacketsCount;

    [Token(Token = "0x400DDFD")]
    [FieldOffset(Offset = "0x80")]
    public float? MemoryMeasureInterval;

    [Token(Token = "0x600F7F0")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ServerMetricsConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F7F0 token=0x600F7F0 RVA=0x6C2000");
    }
}
