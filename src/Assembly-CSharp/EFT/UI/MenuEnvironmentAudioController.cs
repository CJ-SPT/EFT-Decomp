// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003826")]
public sealed class MenuEnvironmentAudioController
{
    [Token(Token = "0x40120CC")]
    [FieldOffset(Offset = "0x10")]
    private GUISounds _sounds;

    [Token(Token = "0x40120CD")]
    [FieldOffset(Offset = "0x18")]
    private MenuEnvironmentAudioCatalog _catalog;

    [Token(Token = "0x40120CE")]
    [FieldOffset(Offset = "0x20")]
    private EEnvironmentUIType _type;

    [Token(Token = "0x40120CF")]
    [FieldOffset(Offset = "0x24")]
    private bool _hasType;

    [Token(Token = "0x40120D0")]
    [FieldOffset(Offset = "0x25")]
    private bool _visible;

    [Token(Token = "0x40120D1")]
    [FieldOffset(Offset = "0x26")]
    private bool _browserVisible;

    [Token(Token = "0x40120D2")]
    [FieldOffset(Offset = "0x27")]
    private bool _isAmbientPlay;

    [Token(Token = "0x40120D3")]
    [FieldOffset(Offset = "0x28")]
    private AudioClip _ambientClip;

    [Token(Token = "0x40120D4")]
    [FieldOffset(Offset = "0x30")]
    private MenuEnvironmentAudioSet _appliedSet;

    [Token(Token = "0x40120D5")]
    [FieldOffset(Offset = "0x38")]
    private bool _musicApplied;

    [Token(Token = "0x40120D6")]
    [FieldOffset(Offset = "0x39")]
    private bool _started;

    [Token(Token = "0x40120D7")]
    [FieldOffset(Offset = "0x3C")]
    private EEftScreenType _screenType;

    [Token(Token = "0x40120D8")]
    [FieldOffset(Offset = "0x40")]
    private Action _unsubscribeBrowser;

    [Token(Token = "0x60157D1")]
    [Address(RVA = "0x14E9CD0", Offset = "0x14E86D0", VA = "0x1814E9CD0")]
    public void Set(EEnvironmentUIType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D1 token=0x60157D1 RVA=0x14E9CD0");
    }

    [Token(Token = "0x60157D2")]
    [Address(RVA = "0x14E9D20", Offset = "0x14E8720", VA = "0x1814E9D20")]
    public void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D2 token=0x60157D2 RVA=0x14E9D20");
    }

    [Token(Token = "0x60157D3")]
    [Address(RVA = "0x14EA070", Offset = "0x14E8A70", VA = "0x1814EA070")]
    public void Initialize(GUISounds sounds, MenuEnvironmentAudioCatalog catalog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D3 token=0x60157D3 RVA=0x14EA070");
    }

    [Token(Token = "0x60157D4")]
    [Address(RVA = "0x14EA4A0", Offset = "0x14E8EA0", VA = "0x1814EA4A0")]
    public void PlayCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D4 token=0x60157D4 RVA=0x14EA4A0");
    }

    [Token(Token = "0x60157D5")]
    [Address(RVA = "0x14EA4B0", Offset = "0x14E8EB0", VA = "0x1814EA4B0")]
    public void RestartCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D5 token=0x60157D5 RVA=0x14EA4B0");
    }

    [Token(Token = "0x60157D6")]
    [Address(RVA = "0x14EA560", Offset = "0x14E8F60", VA = "0x1814EA560")]
    public void StopCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D6 token=0x60157D6 RVA=0x14EA560");
    }

    [Token(Token = "0x60157D7")]
    [Address(RVA = "0x14EA6B0", Offset = "0x14E90B0", VA = "0x1814EA6B0")]
    private void OnScreenChanged(EEftScreenType screenType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D7 token=0x60157D7 RVA=0x14EA6B0");
    }

    [Token(Token = "0x60157D8")]
    [Address(RVA = "0x14EA6C0", Offset = "0x14E90C0", VA = "0x1814EA6C0")]
    private void OnBrowserVisibilityChanged(BrowserVisibilityChangedEvent visibilityEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D8 token=0x60157D8 RVA=0x14EA6C0");
    }

    [Token(Token = "0x60157D9")]
    [Address(RVA = "0x14EA750", Offset = "0x14E9150", VA = "0x1814EA750")]
    private void Apply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157D9 token=0x60157D9 RVA=0x14EA750");
    }

    [Token(Token = "0x60157DA")]
    [Address(RVA = "0x14EA770", Offset = "0x14E9170", VA = "0x1814EA770")]
    private void ApplyMusic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157DA token=0x60157DA RVA=0x14EA770");
    }

    [Token(Token = "0x60157DB")]
    [Address(RVA = "0x14EAC90", Offset = "0x14E9690", VA = "0x1814EAC90")]
    private void ApplyAmbient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157DB token=0x60157DB RVA=0x14EAC90");
    }

    [Token(Token = "0x60157DC")]
    [Address(RVA = "0x14EAFD0", Offset = "0x14E99D0", VA = "0x1814EAFD0")]
    private AudioClip CurrentAmbient(out bool muteOnOtherScreens)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157DC token=0x60157DC RVA=0x14EAFD0");
    }

    [Token(Token = "0x60157DD")]
    [Address(RVA = "0x14EB270", Offset = "0x14E9C70", VA = "0x1814EB270")]
    private void StopAmbient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157DD token=0x60157DD RVA=0x14EB270");
    }

    [Token(Token = "0x60157DE")]
    [Address(RVA = "0x14EB310", Offset = "0x14E9D10", VA = "0x1814EB310")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157DE token=0x60157DE RVA=0x14EB310");
    }

    [Token(Token = "0x60157DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MenuEnvironmentAudioController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157DF token=0x60157DF RVA=0x6C2000");
    }
}
