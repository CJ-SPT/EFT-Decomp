// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000514")]
public struct BotMoveByMiddleGraphPathResult
{
    [Token(Token = "0x4001BE7")]
    [FieldOffset(Offset = "0x0")]
    public bool Success;

    [Token(Token = "0x4001BE8")]
    [FieldOffset(Offset = "0x8")]
    public MiddleGraphPoint StartGraphPoint;

    [Token(Token = "0x4001BE9")]
    [FieldOffset(Offset = "0x10")]
    public MiddleGraphPoint TargetGraphPoint;

    [Token(Token = "0x4001BEA")]
    [FieldOffset(Offset = "0x18")]
    public MiddleGraphPoint[] DirectGraphPath;

    [Token(Token = "0x4001BEB")]
    [FieldOffset(Offset = "0x20")]
    public MiddleGraphPoint[] DetourGraphPath;

    [Token(Token = "0x4001BEC")]
    [FieldOffset(Offset = "0x28")]
    public Vector3[] NavMeshWaypoints;

    [Token(Token = "0x4001BED")]
    [FieldOffset(Offset = "0x30")]
    public string FailReason;
}
