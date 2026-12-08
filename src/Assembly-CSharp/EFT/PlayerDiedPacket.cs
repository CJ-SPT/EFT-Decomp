// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001CB3")]
public struct PlayerDiedPacket
{
    [Token(Token = "0x400A78E")]
    [FieldOffset(Offset = "0x0")]
    public string Aggressor;

    [Token(Token = "0x400A78F")]
    [FieldOffset(Offset = "0x8")]
    public string AggressorMainProfileName;

    [Token(Token = "0x400A790")]
    [FieldOffset(Offset = "0x10")]
    public EPlayerSide AggressorSide;

    [Token(Token = "0x400A791")]
    [FieldOffset(Offset = "0x14")]
    public EBodyPartColliderType ColliderType;

    [Token(Token = "0x400A792")]
    [FieldOffset(Offset = "0x18")]
    public string WeaponName;

    [Token(Token = "0x400A793")]
    [FieldOffset(Offset = "0x20")]
    public EMemberCategory MemberCategory;

    [Token(Token = "0x400A794")]
    [FieldOffset(Offset = "0x24")]
    public WildSpawnType Role;

    [Token(Token = "0x400A795")]
    [FieldOffset(Offset = "0x28")]
    public int PrestigeLevel;
}
