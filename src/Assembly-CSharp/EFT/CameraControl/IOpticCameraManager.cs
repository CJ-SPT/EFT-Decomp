// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BSG.CameraEffects;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x2003482")]
public interface IOpticCameraManager
{
    [Token(Token = "0x1700342A")]
    Camera Camera
    {
        [Token(Token = "0x6013E3F")]
        get;
    }

    [Token(Token = "0x1700342B")]
    OpticSight CurrentOpticSight
    {
        [Token(Token = "0x6013E40")]
        get;
    }

    [Token(Token = "0x1700342C")]
    int OpticRenderResolution
    {
        [Token(Token = "0x6013E41")]
        get;
    }

    [Token(Token = "0x1700342D")]
    OpticComponentUpdater Updater
    {
        [Token(Token = "0x6013E42")]
        get;
    }

    [Token(Token = "0x1700342E")]
    IScopeOverlayController ScopeOverlayController
    {
        [Token(Token = "0x6013E43")]
        get;
    }

    [Token(Token = "0x1700342F")]
    ICrosshairOpticController CrosshairOpticController
    {
        [Token(Token = "0x6013E44")]
        get;
    }

    [Token(Token = "0x17003430")]
    INightVision NightVision
    {
        [Token(Token = "0x6013E45")]
        get;
    }

    [Token(Token = "0x17003431")]
    IThermalVision ThermalVision
    {
        [Token(Token = "0x6013E46")]
        get;
    }

    [Token(Token = "0x17003432")]
    RenderTexture RenderTarget
    {
        [Token(Token = "0x6013E47")]
        get;
    }

    [Token(Token = "0x140003F6")]
    event Action OnOpticManagerInitialized;

    [Token(Token = "0x140003F7")]
    event Action OnOpticDisabled;

    [Token(Token = "0x140003F8")]
    event Action OnOpticEnabled;

    [Token(Token = "0x6013E4E")]
    void AttachToCamera(Camera camera);
}
