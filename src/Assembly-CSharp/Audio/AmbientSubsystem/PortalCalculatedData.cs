// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001270")]
public struct PortalCalculatedData
{
    [Token(Token = "0x4007043")]
    [FieldOffset(Offset = "0x0")]
    public float score;

    [Token(Token = "0x4007044")]
    [FieldOffset(Offset = "0x4")]
    public float distanceToListener;

    [Token(Token = "0x4007045")]
    [FieldOffset(Offset = "0x8")]
    public readonly PortalData portalData;

    [Token(Token = "0x60078BD")]
    [Address(RVA = "0x224BFD0", Offset = "0x224A9D0", VA = "0x18224BFD0")]
    public PortalCalculatedData(float score, float distanceToListener, PortalData portalData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078BD token=0x60078BD RVA=0x224BFD0");
    }

    [Token(Token = "0x60078BE")]
    [Address(RVA = "0x224C000", Offset = "0x224AA00", VA = "0x18224C000")]
    public static PortalCalculatedData Default()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078BE token=0x60078BE RVA=0x224C000");
    }
}
