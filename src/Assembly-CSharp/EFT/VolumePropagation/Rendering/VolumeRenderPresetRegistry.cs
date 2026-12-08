// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.VolumePropagation.Rendering;

[Token(Token = "0x2002789")]
public static class VolumeRenderPresetRegistry
{
    [Token(Token = "0x400DDBE")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<byte, IVolumeRenderSettings> _cache;

    [Token(Token = "0x400DDBF")]
    [FieldOffset(Offset = "0x8")]
    private static VolumeRenderConfig _config;

    [Token(Token = "0x400DDC0")]
    [FieldOffset(Offset = "0x10")]
    private static bool _loadAttempted;

    [Token(Token = "0x600F775")]
    [Address(RVA = "0xE3EE20", Offset = "0xE3D820", VA = "0x180E3EE20")]
    public static IVolumeRenderSettings Resolve(byte presetId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F775 token=0x600F775 RVA=0xE3EE20");
    }

    [Token(Token = "0x600F776")]
    [Address(RVA = "0xE3F0E0", Offset = "0xE3DAE0", VA = "0x180E3F0E0")]
    private static VolumeRenderConfig LoadConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F776 token=0x600F776 RVA=0xE3F0E0");
    }

    [Token(Token = "0x600F777")]
    [Address(RVA = "0xE3F330", Offset = "0xE3DD30", VA = "0x180E3F330")]
    static VolumeRenderPresetRegistry()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F777 token=0x600F777 RVA=0xE3F330");
    }
}
