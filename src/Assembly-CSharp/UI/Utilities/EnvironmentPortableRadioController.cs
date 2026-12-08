// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio;
using EFT.GlobalEvents;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Utilities;

[Token(Token = "0x2000FC3")]
public sealed class EnvironmentPortableRadioController : MonoBehaviour
{
    [Token(Token = "0x4006265")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimationEventLocalSoundPlayer _soundPlayer;

    [Token(Token = "0x4006266")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Animator[] _animators;

    [Token(Token = "0x4006267")]
    [FieldOffset(Offset = "0x30")]
    private EEftScreenType _screenType;

    [Token(Token = "0x4006268")]
    [FieldOffset(Offset = "0x34")]
    private bool _browserVisible;

    [Token(Token = "0x4006269")]
    [FieldOffset(Offset = "0x35")]
    private bool _animationStarted;

    [Token(Token = "0x400626A")]
    [FieldOffset(Offset = "0x38")]
    private Action _unsubscribeBrowserVisibility;

    [Token(Token = "0x6006A5C")]
    [Address(RVA = "0x2136A40", Offset = "0x2135440", VA = "0x182136A40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A5C token=0x6006A5C RVA=0x2136A40");
    }

    [Token(Token = "0x6006A5D")]
    [Address(RVA = "0x2136A50", Offset = "0x2135450", VA = "0x182136A50")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A5D token=0x6006A5D RVA=0x2136A50");
    }

    [Token(Token = "0x6006A5E")]
    [Address(RVA = "0x2136C30", Offset = "0x2135630", VA = "0x182136C30")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A5E token=0x6006A5E RVA=0x2136C30");
    }

    [Token(Token = "0x6006A5F")]
    [Address(RVA = "0x2136D50", Offset = "0x2135750", VA = "0x182136D50")]
    private void OnScreenChanged(EEftScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A5F token=0x6006A5F RVA=0x2136D50");
    }

    [Token(Token = "0x6006A60")]
    [Address(RVA = "0x2136D60", Offset = "0x2135760", VA = "0x182136D60")]
    private void OnBrowserVisibilityChanged(BrowserVisibilityChangedEvent visibilityEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A60 token=0x6006A60 RVA=0x2136D60");
    }

    [Token(Token = "0x6006A61")]
    [Address(RVA = "0x2136D90", Offset = "0x2135790", VA = "0x182136D90")]
    private void ApplyPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A61 token=0x6006A61 RVA=0x2136D90");
    }

    [Token(Token = "0x6006A62")]
    [Address(RVA = "0x2137040", Offset = "0x2135A40", VA = "0x182137040")]
    private void SetAnimatorsEnabled(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A62 token=0x6006A62 RVA=0x2137040");
    }

    [Token(Token = "0x6006A63")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EnvironmentPortableRadioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A63 token=0x6006A63 RVA=0x6C3700");
    }
}
