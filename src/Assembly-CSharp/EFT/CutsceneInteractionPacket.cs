// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001ADA")]
public struct CutsceneInteractionPacket
{
    [Token(Token = "0x4009D2F")]
    [FieldOffset(Offset = "0x0")]
    public int CutsceneSceneNameHash;

    [Token(Token = "0x4009D30")]
    [FieldOffset(Offset = "0x4")]
    public int CutsceneID;

    [Token(Token = "0x4009D31")]
    [FieldOffset(Offset = "0x8")]
    public bool IsStarted;

    [Token(Token = "0x4009D32")]
    [FieldOffset(Offset = "0xC")]
    public Vector3 TransformPosition;
}
