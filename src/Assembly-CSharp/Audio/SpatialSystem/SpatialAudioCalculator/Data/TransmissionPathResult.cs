// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.SpatialSystem.SpatialAudioCalculator.Data;

[Token(Token = "0x20011D8")]
public struct TransmissionPathResult
{
    [Token(Token = "0x4006DBC")]
    [FieldOffset(Offset = "0x0")]
    public float RemainingEnergy;

    [Token(Token = "0x4006DBD")]
    [FieldOffset(Offset = "0x4")]
    public float TotalThickness;

    [Token(Token = "0x4006DBE")]
    [FieldOffset(Offset = "0x8")]
    public bool PathPotentiallyValid;

    [Token(Token = "0x170011F1")]
    public static TransmissionPathResult NoPath
    {
        [Token(Token = "0x60075B7")]
        [Address(RVA = "0x2222DE0", Offset = "0x22217E0", VA = "0x182222DE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B7 token=0x60075B7 RVA=0x2222DE0"); }
    }

    [Token(Token = "0x170011F2")]
    public static TransmissionPathResult ClearPath
    {
        [Token(Token = "0x60075B8")]
        [Address(RVA = "0x2222E00", Offset = "0x2221800", VA = "0x182222E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060075B8 token=0x60075B8 RVA=0x2222E00"); }
    }
}
