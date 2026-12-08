// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027B4")]
public sealed class ClientMetricsConfig
{
    [Token(Token = "0x400DE1D")]
    [FieldOffset(Offset = "0x10")]
    public uint[] Keys;

    [Token(Token = "0x400DE1E")]
    [FieldOffset(Offset = "0x18")]
    public uint[] NetProcessingBins;

    [Token(Token = "0x400DE1F")]
    [FieldOffset(Offset = "0x20")]
    public uint[] RenderBins;

    [Token(Token = "0x400DE20")]
    [FieldOffset(Offset = "0x28")]
    public uint[] GameUpdateBins;

    [Token(Token = "0x400DE21")]
    [FieldOffset(Offset = "0x30")]
    public float? MemoryMeasureInterval;

    [Token(Token = "0x400DE22")]
    [FieldOffset(Offset = "0x38")]
    public ProfilerHelper.EPauseReason[] PauseReasons;

    [Token(Token = "0x600F822")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClientMetricsConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F822 token=0x600F822 RVA=0x6C2000");
    }
}
