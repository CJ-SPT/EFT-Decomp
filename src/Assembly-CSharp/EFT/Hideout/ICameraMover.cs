// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20026A1")]
public interface ICameraMover : IDisposable
{
    [Token(Token = "0x600F243")]
    void Move(Vector3 direction);

    [Token(Token = "0x600F244")]
    void Rotate();

    [Token(Token = "0x600F245")]
    void MoveAccordingMousePosition();

    [Token(Token = "0x600F246")]
    void SuppressEdgePan();

    [Token(Token = "0x600F247")]
    void SetPosition(object position);
}
