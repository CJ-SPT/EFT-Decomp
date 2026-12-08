// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.CameraControl;

[Token(Token = "0x20034CF")]
public interface IScopeCameraData
{
    [Token(Token = "0x170034C2")]
    bool IsAdjustableOptic
    {
        [Token(Token = "0x6014162")]
        get;
    }

    [Token(Token = "0x170034C3")]
    float NearClipPlane
    {
        [Token(Token = "0x6014163")]
        get;
    }

    [Token(Token = "0x170034C4")]
    float FarClipPlane
    {
        [Token(Token = "0x6014164")]
        get;
    }

    [Token(Token = "0x170034C5")]
    bool OpticCullingMask
    {
        [Token(Token = "0x6014165")]
        get;
    }

    [Token(Token = "0x170034C6")]
    float OpticCullingMaskScale
    {
        [Token(Token = "0x6014166")]
        get;
    }

    [Token(Token = "0x170034C7")]
    bool CameraLodBiasController
    {
        [Token(Token = "0x6014167")]
        get;
    }

    [Token(Token = "0x170034C8")]
    float LodBiasFactor
    {
        [Token(Token = "0x6014168")]
        get;
    }

    [Token(Token = "0x170034C9")]
    float DepthBias
    {
        [Token(Token = "0x6014169")]
        get;
    }
}
