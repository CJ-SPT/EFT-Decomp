// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x200123D")]
public abstract class BaseRandomAmbientSoundPlayer : BaseAmbientSoundPlayer, ISoundBankChangeable
{
    [Token(Token = "0x200123E")]
    private struct VirtualPlaybackData
    {
        [Token(Token = "0x4006F7E")]
        [FieldOffset(Offset = "0x0")]
        public AudioClip clip;

        [Token(Token = "0x4006F7F")]
        [FieldOffset(Offset = "0x8")]
        public float pitch;

        [Token(Token = "0x4006F80")]
        [FieldOffset(Offset = "0xC")]
        public float startTime;

        [Token(Token = "0x1700122D")]
        public bool IsValid
        {
            [Token(Token = "0x60077AD")]
            [Address(RVA = "0x223D5E0", Offset = "0x223BFE0", VA = "0x18223D5E0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077AD token=0x60077AD RVA=0x223D5E0"); }
        }

        [Token(Token = "0x60077AE")]
        [Address(RVA = "0x223D6B0", Offset = "0x223C0B0", VA = "0x18223D6B0")]
        public void Clear()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077AE token=0x60077AE RVA=0x223D6B0");
        }
    }

    [Token(Token = "0x4006F76")]
    private const float PLAYING_TIME_OFFSET = 0.01f;

    [Token(Token = "0x4006F77")]
    [FieldOffset(Offset = "0xF0")]
    [Header("Random Settings")]
    [Space]
    [SerializeField]
    private Vector2 _randomTimeRange;

    [Token(Token = "0x4006F78")]
    [FieldOffset(Offset = "0xF8")]
    private float _nextPlayTime;

    [Token(Token = "0x4006F79")]
    [FieldOffset(Offset = "0xFC")]
    private float _currentClipEndTime;

    [Token(Token = "0x4006F7A")]
    [FieldOffset(Offset = "0x100")]
    private bool _isPlayingVirtualClip;

    [Token(Token = "0x4006F7B")]
    [FieldOffset(Offset = "0x101")]
    private bool _hasStartedPlayingLogic;

    [Token(Token = "0x4006F7C")]
    [FieldOffset(Offset = "0x108")]
    private VirtualPlaybackData _virtualData;

    [Token(Token = "0x4006F7D")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private Action m_VirtualClipStarted;

    [Token(Token = "0x1700122C")]
    protected abstract SoundBank CurrentBank
    {
        [Token(Token = "0x60077A0")]
        get;
        [Token(Token = "0x60077A1")]
        set;
    }

    [Token(Token = "0x1400013D")]
    public event Action VirtualClipStarted
    {
        [Token(Token = "0x600779E")]
        [Address(RVA = "0x223CB30", Offset = "0x223B530", VA = "0x18223CB30")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600779E token=0x600779E RVA=0x223CB30"); }
        [Token(Token = "0x600779F")]
        [Address(RVA = "0x223CC30", Offset = "0x223B630", VA = "0x18223CC30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600779F token=0x600779F RVA=0x223CC30"); }
    }

    [Token(Token = "0x60077A2")]
    [Address(RVA = "0x223CD30", Offset = "0x223B730", VA = "0x18223CD30", Slot = "24")]
    public override void Play()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A2 token=0x60077A2 RVA=0x223CD30");
    }

    [Token(Token = "0x60077A3")]
    [Address(RVA = "0x223CD60", Offset = "0x223B760", VA = "0x18223CD60", Slot = "25")]
    protected override void OnStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A3 token=0x60077A3 RVA=0x223CD60");
    }

    [Token(Token = "0x60077A4")]
    [Address(RVA = "0x223CD90", Offset = "0x223B790", VA = "0x18223CD90", Slot = "26")]
    protected override void UpdateTimers(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A4 token=0x60077A4 RVA=0x223CD90");
    }

    [Token(Token = "0x60077A5")]
    [Address(RVA = "0x223CDC0", Offset = "0x223B7C0", VA = "0x18223CDC0", Slot = "28")]
    public override void UpdateVirtualTimers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A5 token=0x60077A5 RVA=0x223CDC0");
    }

    [Token(Token = "0x60077A6")]
    [Address(RVA = "0x223CDF0", Offset = "0x223B7F0", VA = "0x18223CDF0")]
    private void UpdateRandomSchedule(bool viaCullingTick)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A6 token=0x60077A6 RVA=0x223CDF0");
    }

    [Token(Token = "0x60077A7")]
    [Address(RVA = "0x223D130", Offset = "0x223BB30", VA = "0x18223D130", Slot = "23")]
    protected override void RestorePlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A7 token=0x60077A7 RVA=0x223D130");
    }

    [Token(Token = "0x60077A8")]
    [Address(RVA = "0x223D230", Offset = "0x223BC30", VA = "0x18223D230")]
    private void StartRealPlayback(AudioClip clip, float pitch, float timeOffset, bool invokePlayedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A8 token=0x60077A8 RVA=0x223D230");
    }

    [Token(Token = "0x60077A9")]
    [Address(RVA = "0x223D420", Offset = "0x223BE20", VA = "0x18223D420", Slot = "37")]
    public virtual void ChangeSoundBank(SoundBank newSoundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077A9 token=0x60077A9 RVA=0x223D420");
    }

    [Token(Token = "0x60077AA")]
    [Address(RVA = "0x223D4A0", Offset = "0x223BEA0", VA = "0x18223D4A0", Slot = "21")]
    protected override AudioClip GetClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077AA token=0x60077AA RVA=0x223D4A0");
    }

    [Token(Token = "0x60077AB")]
    [Address(RVA = "0x223D5C0", Offset = "0x223BFC0", VA = "0x18223D5C0", Slot = "38")]
    protected virtual float GetRandomDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077AB token=0x60077AB RVA=0x223D5C0");
    }

    [Token(Token = "0x60077AC")]
    [Address(RVA = "0x2238080", Offset = "0x2236A80", VA = "0x182238080")]
    protected BaseRandomAmbientSoundPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060077AC token=0x60077AC RVA=0x2238080");
    }
}
