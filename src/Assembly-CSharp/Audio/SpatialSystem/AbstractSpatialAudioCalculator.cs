// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001158")]
public abstract class AbstractSpatialAudioCalculator : ISpatialAudioCalculator, IDisposable
{
    [Token(Token = "0x4006A58")]
    protected const float MAX_OCCLUSION_SCORE = 1f;

    [Token(Token = "0x4006A59")]
    protected const float MIN_OCCLUSION_SCORE = 0f;

    [Token(Token = "0x4006A5A")]
    [FieldOffset(Offset = "0x10")]
    protected readonly SpatialAudioSystem _audioSystem;

    [Token(Token = "0x4006A5B")]
    [FieldOffset(Offset = "0x18")]
    private bool _isDisposed;

    [Token(Token = "0x4006A5C")]
    [FieldOffset(Offset = "0x19")]
    [CompilerGenerated]
    private bool ScoreUpdated__BackingField;

    [Token(Token = "0x17001158")]
    public virtual bool ScoreUpdated
    {
        [Token(Token = "0x600726B")]
        [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0", Slot = "6")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600726B nativeRVA=0x10BAFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ScoreUpdated__BackingField;
        }
        [Token(Token = "0x600726C")]
        [Address(RVA = "0x8709A0", Offset = "0x86F3A0", VA = "0x1808709A0", Slot = "7")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600726C nativeRVA=0x8709A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ScoreUpdated__BackingField = value;
        }
    }

    [Token(Token = "0x6007268")]
    [Address(RVA = "0x21E3B50", Offset = "0x21E2550", VA = "0x1821E3B50")]
    protected AbstractSpatialAudioCalculator(SpatialAudioSystem audioSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007268 token=0x6007268 RVA=0x21E3B50");
    }

    [Token(Token = "0x6007269")]
    [Address(RVA = "0x21E3BB0", Offset = "0x21E25B0", VA = "0x1821E3BB0")]
    public void ManualUpdate(AudioSourceContainer sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007269 token=0x6007269 RVA=0x21E3BB0");
    }

    [Token(Token = "0x600726A")]
    [Address(RVA = "0x21E3BF0", Offset = "0x21E25F0", VA = "0x1821E3BF0")]
    public void ManualLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600726A token=0x600726A RVA=0x21E3BF0");
    }

    [Token(Token = "0x600726D")]
    public abstract float GetScore();

    [Token(Token = "0x600726E")]
    [Address(RVA = "0x7D5FC0", Offset = "0x7D49C0", VA = "0x1807D5FC0", Slot = "9")]
    public virtual float CalculateScore(Vector3 listenerPosition, AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600726E token=0x600726E RVA=0x7D5FC0");
    }

    [Token(Token = "0x600726F")]
    [Address(RVA = "0x117FE70", Offset = "0x117E870", VA = "0x18117FE70")]
    public void WarmUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600726F token=0x600726F RVA=0x117FE70");
    }

    [Token(Token = "0x6007270")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    protected virtual void OnWarmUp()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007270 token=0x6007270 RVA=0x6C2000");
    }

    [Token(Token = "0x6007271")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    protected virtual void OnUpdate(AudioSourceContainer sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007271 token=0x6007271 RVA=0x6C2000");
    }

    [Token(Token = "0x6007272")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    protected virtual void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007272 token=0x6007272 RVA=0x6C2000");
    }

    [Token(Token = "0x6007273")]
    [Address(RVA = "0x21E3C10", Offset = "0x21E2610", VA = "0x1821E3C10", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007273 token=0x6007273 RVA=0x21E3C10");
    }

    [Token(Token = "0x6007274")]
    [Address(RVA = "0x21E3C30", Offset = "0x21E2630", VA = "0x1821E3C30")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007274 token=0x6007274 RVA=0x21E3C30");
    }

    [Token(Token = "0x6007275")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "13")]
    protected virtual void OnReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007275 token=0x6007275 RVA=0x6C2000");
    }

    [Token(Token = "0x6007276")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "14")]
    protected virtual void OnDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007276 token=0x6007276 RVA=0x6C2000");
    }

    [Token(Token = "0x6007277")]
    [Address(RVA = "0x21E3C50", Offset = "0x21E2650", VA = "0x1821E3C50", Slot = "1")]
    ~AbstractSpatialAudioCalculator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007277 token=0x6007277 RVA=0x21E3C50");
    }
}
