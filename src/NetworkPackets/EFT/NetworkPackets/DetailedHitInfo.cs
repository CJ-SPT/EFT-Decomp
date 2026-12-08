// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x200000C")]
public struct DetailedHitInfo
{
    [Token(Token = "0x400003D")]
    [FieldOffset(Offset = "0x0")]
    public EDamageType DamageType;

    [Token(Token = "0x400003E")]
    [FieldOffset(Offset = "0x4")]
    public int Damage;

    [Token(Token = "0x400003F")]
    [FieldOffset(Offset = "0x8")]
    public int Absorbed;

    [Token(Token = "0x4000040")]
    [FieldOffset(Offset = "0xC")]
    public EBodyPart Part;

    [Token(Token = "0x4000041")]
    [FieldOffset(Offset = "0x10")]
    public EHitSpecial Special;

    [Token(Token = "0x4000042")]
    [FieldOffset(Offset = "0x14")]
    public int StaminaLoss;
}
