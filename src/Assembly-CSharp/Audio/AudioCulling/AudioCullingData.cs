// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AudioCulling;

[Token(Token = "0x2001223")]
internal struct AudioCullingData<T>
    where T : Behaviour
{
    [Token(Token = "0x4006F0F")]
    [FieldOffset(Offset = "0x0")]
    public EntityId entityId;

    [Token(Token = "0x4006F10")]
    [FieldOffset(Offset = "0x0")]
    public T cullingObject;

    [Token(Token = "0x4006F11")]
    [FieldOffset(Offset = "0x0")]
    public bool wasInRange;
}
