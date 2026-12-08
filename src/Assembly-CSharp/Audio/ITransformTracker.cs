// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio;

[Token(Token = "0x20010C7")]
public interface ITransformTracker
{
    [Token(Token = "0x170010D5")]
    bool IsPositionTracked
    {
        [Token(Token = "0x6006EAF")]
        get;
    }

    [Token(Token = "0x170010D6")]
    Vector3 Position
    {
        [Token(Token = "0x6006EB0")]
        get;
    }

    [Token(Token = "0x6006EB1")]
    void StartTracking(Transform tracker, [Optional] Vector3 positionOffset);

    [Token(Token = "0x6006EB2")]
    void StopTracking();

    [Token(Token = "0x6006EB3")]
    void UpdatePosition();
}
