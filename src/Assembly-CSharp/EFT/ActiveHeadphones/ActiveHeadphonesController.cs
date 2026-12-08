// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio;
using Audio.AuxiliaryAudioUtils;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace EFT.ActiveHeadphones;

[Token(Token = "0x2002479")]
public class ActiveHeadphonesController : IDisposable
{
    [Token(Token = "0x400CE8B")]
    [FieldOffset(Offset = "0x10")]
    private readonly IAudioMixerFader _mixerFader;

    [Token(Token = "0x400CE8C")]
    [FieldOffset(Offset = "0x18")]
    private readonly IActiveHeadphones _headphones;

    [Token(Token = "0x400CE8D")]
    [FieldOffset(Offset = "0x20")]
    private readonly HeadphonesApplyContext _defaultContext;

    [Token(Token = "0x400CE8E")]
    [FieldOffset(Offset = "0x30")]
    private HeadphonesApplyContext _currentContext;

    [Token(Token = "0x400CE8F")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x1700214E")]
    public bool Enabled
    {
        [Token(Token = "0x600E659")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E659 nativeRVA=0x756830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x600E65A")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600E65A nativeRVA=0x756840.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700214F")]
    public HeadphonesApplyContext CurrentContext
    {
        [Token(Token = "0x600E65B")]
        [Address(RVA = "0xCD24C0", Offset = "0xCD0EC0", VA = "0x180CD24C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E65B token=0x600E65B RVA=0xCD24C0"); }
    }

    [Token(Token = "0x17002150")]
    public HeadphonesTemplate CurrentTemplate
    {
        [Token(Token = "0x600E65C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E65C token=0x600E65C RVA=0x72C150"); }
    }

    [Token(Token = "0x600E658")]
    [Address(RVA = "0xCD2260", Offset = "0xCD0C60", VA = "0x180CD2260")]
    public ActiveHeadphonesController(
        HeadphonesApplyContext defaultContext,
        IActiveHeadphonesFactory headphonesFactory,
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E658 token=0x600E658 RVA=0xCD2260");
    }

    [Token(Token = "0x600E65D")]
    [Address(RVA = "0xCD24D0", Offset = "0xCD0ED0", VA = "0x180CD24D0")]
    public void ApplyTemplate(HeadphonesApplyContext context, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E65D token=0x600E65D RVA=0xCD24D0");
    }

    [Token(Token = "0x600E65E")]
    [Address(RVA = "0xCD2550", Offset = "0xCD0F50", VA = "0x180CD2550")]
    public void EnabledHeadphones(bool enabled, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E65E token=0x600E65E RVA=0xCD2550");
    }

    [Token(Token = "0x600E65F")]
    [Address(RVA = "0xCD2590", Offset = "0xCD0F90", VA = "0x180CD2590", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E65F token=0x600E65F RVA=0xCD2590");
    }

    [Token(Token = "0x600E660")]
    [Address(RVA = "0xCD2610", Offset = "0xCD1010", VA = "0x180CD2610")]
    public void ResetTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E660 token=0x600E660 RVA=0xCD2610");
    }

    [Token(Token = "0x600E661")]
    [Address(RVA = "0xCD26C0", Offset = "0xCD10C0", VA = "0x180CD26C0")]
    private void Configure(HeadphonesApplyContext context, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E661 token=0x600E661 RVA=0xCD26C0");
    }
}
