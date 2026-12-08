// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio;
using Audio.AuxiliaryAudioUtils;
using CommonAssets.Scripts.Audio;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace EFT.ActiveHeadphones;

[Token(Token = "0x200247F")]
public abstract class BaseActiveHeadphonesMixerDependentComponent : IHeadphonesTemplateComponent
{
    [Token(Token = "0x400CEC0")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<string, float> _prevValues;

    [Token(Token = "0x400CEC1")]
    [FieldOffset(Offset = "0x18")]
    private readonly ClientAudioSettings.ActiveHeadphonesSettings _headphonesSettings;

    [Token(Token = "0x400CEC2")]
    [FieldOffset(Offset = "0x20")]
    private readonly AudioMixer _masterMixer;

    [Token(Token = "0x400CEC3")]
    [FieldOffset(Offset = "0x28")]
    private readonly IAudioMixerFader _fader;

    [Token(Token = "0x600E672")]
    [Address(RVA = "0xCD3B90", Offset = "0xCD2590", VA = "0x180CD3B90")]
    protected BaseActiveHeadphonesMixerDependentComponent(
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E672 token=0x600E672 RVA=0xCD3B90");
    }

    [Token(Token = "0x600E673")]
    [Address(RVA = "0xCD3D70", Offset = "0xCD2770", VA = "0x180CD3D70", Slot = "5")]
    public virtual void Configure(HeadphonesApplyContext context, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E673 token=0x600E673 RVA=0xCD3D70");
    }

    [Token(Token = "0x600E674")]
    protected abstract void ConfigureTemplate(HeadphonesTemplate template, bool doFade = true);

    [Token(Token = "0x600E675")]
    [Address(RVA = "0xCD3D90", Offset = "0xCD2790", VA = "0x180CD3D90")]
    protected void SetMixerFloat(string paramName, float value, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E675 token=0x600E675 RVA=0xCD3D90");
    }

    [Token(Token = "0x600E676")]
    [Address(RVA = "0xCD3F60", Offset = "0xCD2960", VA = "0x180CD3F60")]
    protected bool TryGetMixerFloat(string paramName, out float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E676 token=0x600E676 RVA=0xCD3F60");
    }

    [Token(Token = "0x600E677")]
    [Address(RVA = "0xCD3F80", Offset = "0xCD2980", VA = "0x180CD3F80")]
    private EAudioFadeType GetFadeTypeByValue(string paramName, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E677 token=0x600E677 RVA=0xCD3F80");
    }
}
