// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Reflection;
using Il2CppDummyDll;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003245")]
[Obfuscation(Exclude = true)]
public struct SpawnPointParams
{
    [Token(Token = "0x401049C")]
    [FieldOffset(Offset = "0x0")]
    public string Id;

    [Token(Token = "0x401049D")]
    [FieldOffset(Offset = "0x8")]
    public ClassVector3 Position;

    [Token(Token = "0x401049E")]
    [FieldOffset(Offset = "0x10")]
    public float Rotation;

    [Token(Token = "0x401049F")]
    [FieldOffset(Offset = "0x14")]
    public EPlayerSideMask Sides;

    [Token(Token = "0x40104A0")]
    [FieldOffset(Offset = "0x18")]
    public ESpawnCategoryMask Categories;

    [Token(Token = "0x40104A1")]
    [FieldOffset(Offset = "0x20")]
    public string Infiltration;

    [Token(Token = "0x40104A2")]
    [FieldOffset(Offset = "0x28")]
    public string BotZoneName;

    [Token(Token = "0x40104A3")]
    [FieldOffset(Offset = "0x30")]
    public float DelayToCanSpawnSec;

    [Token(Token = "0x40104A4")]
    [FieldOffset(Offset = "0x38")]
    public ISpawnColliderParams ColliderParams;

    [Token(Token = "0x40104A5")]
    [FieldOffset(Offset = "0x40")]
    public int CorePointId;
}
