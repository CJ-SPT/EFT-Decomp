// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EE5")]
[ExecuteInEditMode]
public class EditorScreenshoter : MonoBehaviour
{
    [Token(Token = "0x4005C76")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Camera _camera;

    [Token(Token = "0x4005C77")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Vector2 _textureDimensions;

    [Token(Token = "0x4005C78")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture2D _screenshot;

    [Token(Token = "0x4005C79")]
    public const string ScreenshotsDirectory = "/EFT_Screenshots/";

    [Token(Token = "0x6006565")]
    [Address(RVA = "0x2090140", Offset = "0x208EB40", VA = "0x182090140")]
    public static Texture2D MakeScreenshot(Camera camera, int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006565 token=0x6006565 RVA=0x2090140");
    }

    [Token(Token = "0x6006566")]
    [Address(RVA = "0x20908D0", Offset = "0x208F2D0", VA = "0x1820908D0")]
    public void MakeScreenshotAndSave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006566 token=0x6006566 RVA=0x20908D0");
    }

    [Token(Token = "0x6006567")]
    [Address(RVA = "0x2090CB0", Offset = "0x208F6B0", VA = "0x182090CB0")]
    public EditorScreenshoter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006567 token=0x6006567 RVA=0x2090CB0");
    }
}
