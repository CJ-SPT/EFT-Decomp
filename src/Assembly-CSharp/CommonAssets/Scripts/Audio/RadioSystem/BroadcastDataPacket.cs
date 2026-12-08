// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.Audio.RadioSystem;

[Serializable]
[Token(Token = "0x200160B")]
public struct BroadcastDataPacket
{
    [Token(Token = "0x4008469")]
    [FieldOffset(Offset = "0x0")]
    public byte radioStation;

    [Token(Token = "0x400846A")]
    [FieldOffset(Offset = "0x1")]
    public byte broadcastItemType;

    [Token(Token = "0x400846B")]
    [FieldOffset(Offset = "0x4")]
    public int broadcastItemIndex;

    [Token(Token = "0x400846C")]
    [FieldOffset(Offset = "0x8")]
    public float currentClipTime;
}
