// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B59")]
public struct CylinderMagStatus
{
    [Token(Token = "0x4009F45")]
    private const int MAX_CAMORA_INDEX = 6;

    [Token(Token = "0x4009F46")]
    [FieldOffset(Offset = "0x0")]
    public bool StatusChanged;

    [Token(Token = "0x4009F47")]
    [FieldOffset(Offset = "0x4")]
    public int CamoraIndex;

    [Token(Token = "0x4009F48")]
    [FieldOffset(Offset = "0x8")]
    public bool HammerClosed;

    [Token(Token = "0x600B2A7")]
    [Address(RVA = "0x8370C0", Offset = "0x835AC0", VA = "0x1808370C0")]
    public static void Serialize(IBitStream serializer, ref CylinderMagStatus magStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A7 token=0x600B2A7 RVA=0x8370C0");
    }
}
