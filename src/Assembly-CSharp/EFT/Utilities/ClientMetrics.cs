// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Settings.Graphics;
using Il2CppDummyDll;

namespace EFT.Utilities;

[Token(Token = "0x20027B3")]
public sealed class ClientMetrics
{
    [Token(Token = "0x400DE14")]
    [FieldOffset(Offset = "0x10")]
    public string sid;

    [Token(Token = "0x400DE15")]
    [FieldOffset(Offset = "0x18")]
    public GraphicsSettingsGroup Settings;

    [Token(Token = "0x400DE16")]
    [FieldOffset(Offset = "0x20")]
    public SharedSettingsClientMetricsInfo SharedSettings;

    [Token(Token = "0x400DE17")]
    [FieldOffset(Offset = "0x28")]
    public ClientHardwareDescription HardwareDescription;

    [Token(Token = "0x400DE18")]
    [FieldOffset(Offset = "0x30")]
    public string Location;

    [Token(Token = "0x400DE19")]
    [FieldOffset(Offset = "0x38")]
    public Metrics Metrics;

    [Token(Token = "0x400DE1A")]
    [FieldOffset(Offset = "0x40")]
    public ClientMetricsEvents ClientEvents;

    [Token(Token = "0x400DE1B")]
    [FieldOffset(Offset = "0x48")]
    public List<ReleaseProfilerSpikeAnalyser.SpikeSample> SpikeSamples;

    [Token(Token = "0x400DE1C")]
    [FieldOffset(Offset = "0x50")]
    public EClientMetrics mode;

    [Token(Token = "0x600F821")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClientMetrics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F821 token=0x600F821 RVA=0x6C2000");
    }
}
