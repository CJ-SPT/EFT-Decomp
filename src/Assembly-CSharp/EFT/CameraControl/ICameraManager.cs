// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.Hideout;
using EFT.NextObservedPlayer;
using EFT.Settings.Graphics;
using Il2CppDummyDll;
using Prism.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.CameraControl;

[Token(Token = "0x2003481")]
public interface ICameraManager
{
    [Token(Token = "0x1700341F")]
    Camera Camera
    {
        [Token(Token = "0x6013E0A")]
        get;
    }

    [Token(Token = "0x17003420")]
    bool IsActive
    {
        [Token(Token = "0x6013E0B")]
        get;
        [Token(Token = "0x6013E0C")]
        set;
    }

    [Token(Token = "0x17003421")]
    float Fov
    {
        [Token(Token = "0x6013E0D")]
        get;
        [Token(Token = "0x6013E0E")]
        set;
    }

    [Token(Token = "0x17003422")]
    bool IsOcclusionCullingAllowed
    {
        [Token(Token = "0x6013E0F")]
        get;
    }

    [Token(Token = "0x17003423")]
    IOpticCameraManager OpticCameraManager
    {
        [Token(Token = "0x6013E10")]
        get;
    }

    [Token(Token = "0x17003424")]
    IEffectsController EffectsController
    {
        [Token(Token = "0x6013E11")]
        get;
    }

    [Token(Token = "0x17003425")]
    float LaserBeamFovFactor
    {
        [Token(Token = "0x6013E12")]
        get;
        [Token(Token = "0x6013E13")]
        set;
    }

    [Token(Token = "0x17003426")]
    IHideoutCameraFlashlight Flashlight
    {
        [Token(Token = "0x6013E14")]
        get;
    }

    [Token(Token = "0x17003427")]
    IReflexController ReflexController
    {
        [Token(Token = "0x6013E15")]
        get;
    }

    [Token(Token = "0x17003428")]
    IGradingPostFx PostFX
    {
        [Token(Token = "0x6013E16")]
        get;
    }

    [Token(Token = "0x17003429")]
    ICrosshairEffectController CrosshairEffectController
    {
        [Token(Token = "0x6013E17")]
        get;
    }

    [Token(Token = "0x140003EF")]
    event Action<int> FoVUpdateAction;

    [Token(Token = "0x140003F0")]
    event Action<Coroutine> ChangeFovCoroutineStarted;

    [Token(Token = "0x140003F1")]
    event Action<float> OnFovChanged;

    [Token(Token = "0x140003F2")]
    event Action OnCameraChanged;

    [Token(Token = "0x140003F3")]
    event Action<bool, bool> OnDepthOfFieldChanged;

    [Token(Token = "0x140003F4")]
    event Action<bool> OnChromaticAberrationChanged;

    [Token(Token = "0x140003F5")]
    event Action OnGraphicsSettingsChanged;

    [Token(Token = "0x6013E26")]
    void SetSpectatingTarget(ObservedPlayerView target);

    [Token(Token = "0x6013E27")]
    void SetOcclusionCullingEnabled(bool? value);

    [Token(Token = "0x6013E28")]
    float Distance(Vector3 position);

    [Token(Token = "0x6013E29")]
    float SqrDistance(Vector3 position);

    [Token(Token = "0x6013E2A")]
    void SetCameraFromPrefab([Optional] GameObject cameraPrefab, [Optional] PrismPreset prismPreset);

    [Token(Token = "0x6013E2B")]
    void SetSuperSampling(float value);

    [Token(Token = "0x6013E2C")]
    void SetFov(float x, float time, bool applyFovOnCamera = true);

    [Token(Token = "0x6013E2D")]
    void SetFov(float targetValue);

    [Token(Token = "0x6013E2E")]
    float SqrDistanceWithZero(Vector3 position);

    [Token(Token = "0x6013E2F")]
    void ForceSetPosition(Vector3 position);

    [Token(Token = "0x6013E30")]
    void Dispose();

    [Token(Token = "0x6013E31")]
    void SetCameraFromSettings(LevelSettings settings);

    [Token(Token = "0x6013E32")]
    void SetPlayer(Player player);

    [Token(Token = "0x6013E33")]
    float IncreaseStreamingMipMapBias(float value);

    [Token(Token = "0x6013E34")]
    void Blur(bool isActive, float time = 0.5f);

    [Token(Token = "0x6013E35")]
    void UpdateUseOcclusionCulling();

    [Token(Token = "0x6013E36")]
    void GetVRamUsage(out ulong totalVRam, out ulong localBudget, out ulong localCurrentUsage);

    [Token(Token = "0x6013E37")]
    void SetCamera(Camera camera);

    [Token(Token = "0x6013E38")]
    bool GetSSREnabled();

    [Token(Token = "0x6013E39")]
    void EnableAutoExposure(bool flag);

    [Token(Token = "0x6013E3A")]
    void SetOverallVisibility(float distance);

    [Token(Token = "0x6013E3B")]
    void SetSSR(ESSRMode value);

    [Token(Token = "0x6013E3C")]
    bool UsesDLSSUpscaler();

    [Token(Token = "0x6013E3D")]
    Vector3 RemapToHiRes(Vector3 lowRes);

    [Token(Token = "0x6013E3E")]
    RenderTargetIdentifier GetTargetRt();
}
