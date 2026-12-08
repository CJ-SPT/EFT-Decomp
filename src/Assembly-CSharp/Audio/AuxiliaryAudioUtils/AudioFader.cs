// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;

namespace Audio.AuxiliaryAudioUtils;

[Token(Token = "0x2001213")]
public class AudioFader : IDisposable
{
    [Token(Token = "0x4006ED4")]
    [FieldOffset(Offset = "0x10")]
    private float _fadeTime;

    [Token(Token = "0x4006ED5")]
    [FieldOffset(Offset = "0x14")]
    private float _elapsedTime;

    [Token(Token = "0x4006ED6")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private float Volume__BackingField;

    [Token(Token = "0x4006ED7")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private float EndVolume__BackingField;

    [Token(Token = "0x4006ED8")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float StartVolume__BackingField;

    [Token(Token = "0x4006ED9")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private EAudioFadeType FadeType__BackingField;

    [Token(Token = "0x170011FC")]
    public float Volume
    {
        [Token(Token = "0x600765F")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600765F nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Volume__BackingField;
        }
        [Token(Token = "0x6007660")]
        [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007660 nativeRVA=0x8B9AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Volume__BackingField = value;
        }
    }

    [Token(Token = "0x170011FD")]
    public float EndVolume
    {
        [Token(Token = "0x6007661")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007661 nativeRVA=0x8ADD10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EndVolume__BackingField;
        }
        [Token(Token = "0x6007662")]
        [Address(RVA = "0xE16D00", Offset = "0xE15700", VA = "0x180E16D00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007662 nativeRVA=0xE16D00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.EndVolume__BackingField = value;
        }
    }

    [Token(Token = "0x170011FE")]
    public float StartVolume
    {
        [Token(Token = "0x6007663")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007663 nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.StartVolume__BackingField;
        }
        [Token(Token = "0x6007664")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007664 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.StartVolume__BackingField = value;
        }
    }

    [Token(Token = "0x170011FF")]
    public EAudioFadeType FadeType
    {
        [Token(Token = "0x6007665")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007665 nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FadeType__BackingField;
        }
        [Token(Token = "0x6007666")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06007666 nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.FadeType__BackingField = value;
        }
    }

    [Token(Token = "0x17001200")]
    public bool IsFinished
    {
        [Token(Token = "0x6007667")]
        [Address(RVA = "0x222E910", Offset = "0x222D310", VA = "0x18222E910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007667 token=0x6007667 RVA=0x222E910"); }
    }

    [Token(Token = "0x17001201")]
    public bool IsFading
    {
        [Token(Token = "0x6007668")]
        [Address(RVA = "0x222E930", Offset = "0x222D330", VA = "0x18222E930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007668 token=0x6007668 RVA=0x222E930"); }
    }

    [Token(Token = "0x17001202")]
    public bool IsFadingIn
    {
        [Token(Token = "0x6007669")]
        [Address(RVA = "0x222E950", Offset = "0x222D350", VA = "0x18222E950")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007669 token=0x6007669 RVA=0x222E950"); }
    }

    [Token(Token = "0x17001203")]
    public bool IsFadingOut
    {
        [Token(Token = "0x600766A")]
        [Address(RVA = "0x222E980", Offset = "0x222D380", VA = "0x18222E980")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600766A token=0x600766A RVA=0x222E980"); }
    }

    [Token(Token = "0x17001204")]
    public bool IsSilent
    {
        [Token(Token = "0x600766B")]
        [Address(RVA = "0x222E9B0", Offset = "0x222D3B0", VA = "0x18222E9B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600766B token=0x600766B RVA=0x222E9B0"); }
    }

    [Token(Token = "0x600766C")]
    [Address(RVA = "0x222E9D0", Offset = "0x222D3D0", VA = "0x18222E9D0")]
    public void Tick(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600766C token=0x600766C RVA=0x222E9D0");
    }

    [Token(Token = "0x600766D")]
    [Address(RVA = "0x222EA70", Offset = "0x222D470", VA = "0x18222EA70")]
    private float CalculateVolume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600766D token=0x600766D RVA=0x222EA70");
    }

    [Token(Token = "0x600766E")]
    [Address(RVA = "0x222EB10", Offset = "0x222D510", VA = "0x18222EB10")]
    public float GetRemainingFadeTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600766E token=0x600766E RVA=0x222EB10");
    }

    [Token(Token = "0x600766F")]
    [Address(RVA = "0x222EB30", Offset = "0x222D530", VA = "0x18222EB30")]
    public void FadeTo(float target, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600766F token=0x600766F RVA=0x222EB30");
    }

    [Token(Token = "0x6007670")]
    [Address(RVA = "0x121D1B0", Offset = "0x121BBB0", VA = "0x18121D1B0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007670 token=0x6007670 RVA=0x121D1B0");
    }

    [Token(Token = "0x6007671")]
    [Address(RVA = "0x121D1B0", Offset = "0x121BBB0", VA = "0x18121D1B0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007671 token=0x6007671 RVA=0x121D1B0");
    }

    [Token(Token = "0x6007672")]
    [Address(RVA = "0x222EB60", Offset = "0x222D560", VA = "0x18222EB60", Slot = "1")]
    ~AudioFader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007672 token=0x6007672 RVA=0x222EB60");
    }

    [Token(Token = "0x6007673")]
    [Address(RVA = "0x222EBA0", Offset = "0x222D5A0", VA = "0x18222EBA0")]
    public AudioFader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007673 token=0x6007673 RVA=0x222EBA0");
    }
}
