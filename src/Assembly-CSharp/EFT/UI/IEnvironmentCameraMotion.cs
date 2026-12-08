// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003822")]
public interface IEnvironmentCameraMotion
{
    [Token(Token = "0x170037F6")]
    Transform CameraContainer
    {
        [Token(Token = "0x60157C8")]
        get;
    }

    [Token(Token = "0x60157C9")]
    void SetMain(bool isMain);

    [Token(Token = "0x60157CA")]
    void MoveSecondary();

    [Token(Token = "0x60157CB")]
    void ResetMotion();
}
