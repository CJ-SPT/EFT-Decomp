// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

[Token(Token = "0x2000230")]
public struct DebugEnemyVisionData
{
    [Token(Token = "0x4000AE4")]
    [FieldOffset(Offset = "0x0")]
    public int Id;

    [Token(Token = "0x4000AE5")]
    [FieldOffset(Offset = "0x4")]
    public bool Visible;

    [Token(Token = "0x4000AE6")]
    [FieldOffset(Offset = "0x8")]
    public float VisibilityLevel;

    [Token(Token = "0x4000AE7")]
    [FieldOffset(Offset = "0xC")]
    public EEnemyPartVisibleType VisibleType;

    [Token(Token = "0x4000AE8")]
    [FieldOffset(Offset = "0x10")]
    public bool CanShoot;

    [Token(Token = "0x4000AE9")]
    [FieldOffset(Offset = "0x14")]
    public ELookObstacleType BotToTargetObstacleType;

    [Token(Token = "0x4000AEA")]
    [FieldOffset(Offset = "0x18")]
    public int PartsCount;

    [Token(Token = "0x4000AEB")]
    [FieldOffset(Offset = "0x20")]
    public DebugEnemyPartVisionData[] PartVisions;
}
