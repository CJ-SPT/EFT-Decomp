// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using CommonAssets.Scripts.Audio;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace Audio.Effects;

[Token(Token = "0x2001125")]
public class HearingEffect
{
    [Token(Token = "0x400690E")]
    [FieldOffset(Offset = "0x10")]
    private readonly HearingPreset _preset;

    [Token(Token = "0x400690F")]
    [FieldOffset(Offset = "0x18")]
    private readonly EffectsSettings.HearingFadeSettings _settings;

    [Token(Token = "0x4006910")]
    [FieldOffset(Offset = "0x20")]
    private readonly AudioFader _fader;

    [Token(Token = "0x4006911")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4006912")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float ApplyTime__BackingField;

    [Token(Token = "0x17001111")]
    public bool IsEnabled
    {
        [Token(Token = "0x60070DA")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060070DA nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60070DB")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060070DB nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17001112")]
    protected float ApplyTime
    {
        [Token(Token = "0x60070DC")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060070DC nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ApplyTime__BackingField;
        }
        [Token(Token = "0x60070DD")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060070DD nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ApplyTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001113")]
    protected float Intensity
    {
        [Token(Token = "0x60070DE")]
        [Address(RVA = "0x21CA2F0", Offset = "0x21C8CF0", VA = "0x1821CA2F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070DE token=0x60070DE RVA=0x21CA2F0"); }
    }

    [Token(Token = "0x17001114")]
    protected float Strength
    {
        [Token(Token = "0x60070DF")]
        [Address(RVA = "0x21CA310", Offset = "0x21C8D10", VA = "0x1821CA310")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070DF token=0x60070DF RVA=0x21CA310"); }
    }

    [Token(Token = "0x60070D9")]
    [Address(RVA = "0x21CA150", Offset = "0x21C8B50", VA = "0x1821CA150")]
    public HearingEffect(HearingPreset preset, EffectsSettings.HearingFadeSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D9 token=0x60070D9 RVA=0x21CA150");
    }

    [Token(Token = "0x60070E0")]
    [Address(RVA = "0x21CA340", Offset = "0x21C8D40", VA = "0x1821CA340")]
    public void Enable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E0 token=0x60070E0 RVA=0x21CA340");
    }

    [Token(Token = "0x60070E1")]
    [Address(RVA = "0x21CA370", Offset = "0x21C8D70", VA = "0x1821CA370", Slot = "4")]
    public virtual void Enable(float fadeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E1 token=0x60070E1 RVA=0x21CA370");
    }

    [Token(Token = "0x60070E2")]
    [Address(RVA = "0x21CA530", Offset = "0x21C8F30", VA = "0x1821CA530", Slot = "5")]
    public virtual void ForceApply(float fadeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E2 token=0x60070E2 RVA=0x21CA530");
    }

    [Token(Token = "0x60070E3")]
    [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
    public void SetApplyTime(float applyTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E3 token=0x60070E3 RVA=0x8E9210");
    }

    [Token(Token = "0x60070E4")]
    [Address(RVA = "0x21CA570", Offset = "0x21C8F70", VA = "0x1821CA570", Slot = "6")]
    public virtual void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E4 token=0x60070E4 RVA=0x21CA570");
    }

    [Token(Token = "0x60070E5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E5 token=0x60070E5 RVA=0x6C2000");
    }

    [Token(Token = "0x60070E6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E6 token=0x60070E6 RVA=0x6C2000");
    }

    [Token(Token = "0x60070E7")]
    [Address(RVA = "0x21CA5D0", Offset = "0x21C8FD0", VA = "0x1821CA5D0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E7 token=0x60070E7 RVA=0x21CA5D0");
    }

    [Token(Token = "0x60070E8")]
    [Address(RVA = "0x21CA6D0", Offset = "0x21C90D0", VA = "0x1821CA6D0")]
    public bool Tick(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E8 token=0x60070E8 RVA=0x21CA6D0");
    }

    [Token(Token = "0x60070E9")]
    [Address(RVA = "0x21CA790", Offset = "0x21C9190", VA = "0x1821CA790", Slot = "9")]
    public virtual bool TryGetValue(EHearingMixerParameter parameter, float defaultValue, out float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070E9 token=0x60070E9 RVA=0x21CA790");
    }

    [Token(Token = "0x60070EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void OnTick(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070EA token=0x60070EA RVA=0x6C2000");
    }

    [Token(Token = "0x60070EB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected virtual void OnStopped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070EB token=0x60070EB RVA=0x6C2000");
    }

    [Token(Token = "0x60070EC")]
    [Address(RVA = "0x21CA870", Offset = "0x21C9270", VA = "0x1821CA870")]
    private void StartFade(float target, float fadeTime, EAudioFadeType fadeType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070EC token=0x60070EC RVA=0x21CA870");
    }

    [Token(Token = "0x60070ED")]
    [Address(RVA = "0x21CA8C0", Offset = "0x21C92C0", VA = "0x1821CA8C0")]
    private void Register()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070ED token=0x60070ED RVA=0x21CA8C0");
    }
}
