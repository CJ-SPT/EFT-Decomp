// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.Interactive.Sound;

[Token(Token = "0x2001557")]
public class BaseLampSoundController : ILampSoundController, IDisposable
{
    [Token(Token = "0x40081D3")]
    private const int MAX_LOOP_SOURCE_ROLLOFF = 20;

    [Token(Token = "0x40081D4")]
    [FieldOffset(Offset = "0x10")]
    protected readonly GameObject LampGo;

    [Token(Token = "0x40081D5")]
    [FieldOffset(Offset = "0x18")]
    protected readonly int Rolloff;

    [Token(Token = "0x40081D6")]
    [FieldOffset(Offset = "0x1C")]
    protected readonly Vector3 LocalPositionOffset;

    [Token(Token = "0x1700142B")]
    public virtual bool Enabled
    {
        [Token(Token = "0x6008A38")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "13")]
        get
        {
            // Reimplemented token=0x06008A38 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x1700142C")]
    public virtual bool IsPlaying
    {
        [Token(Token = "0x6008A39")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "14")]
        get
        {
            // Reimplemented token=0x06008A39 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700142D")]
    public virtual bool IsLoop
    {
        [Token(Token = "0x6008A3A")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "15")]
        get
        {
            // Reimplemented token=0x06008A3A nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6008A37")]
    [Address(RVA = "0x2416540", Offset = "0x2414F40", VA = "0x182416540")]
    public BaseLampSoundController(GameObject lampGo, int rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A37 token=0x6008A37 RVA=0x2416540");
    }

    [Token(Token = "0x6008A3B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "16")]
    public virtual void SetPitch(int seed, float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A3B token=0x6008A3B RVA=0x6C2000");
    }

    [Token(Token = "0x6008A3C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "17")]
    public virtual void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A3C token=0x6008A3C RVA=0x6C2000");
    }

    [Token(Token = "0x6008A3D")]
    [Address(RVA = "0x24165C0", Offset = "0x2414FC0", VA = "0x1824165C0", Slot = "9")]
    public void Play(AudioClip clip, float volume, bool loop = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A3D token=0x6008A3D RVA=0x24165C0");
    }

    [Token(Token = "0x6008A3E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "18")]
    public virtual void ContinuePlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A3E token=0x6008A3E RVA=0x6C2000");
    }

    [Token(Token = "0x6008A3F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "19")]
    public virtual void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A3F token=0x6008A3F RVA=0x6C2000");
    }

    [Token(Token = "0x6008A40")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "20")]
    protected virtual void OnLoopPlay(AudioClip clip, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A40 token=0x6008A40 RVA=0x6C2000");
    }

    [Token(Token = "0x6008A41")]
    [Address(RVA = "0x2416A90", Offset = "0x2415490", VA = "0x182416A90")]
    private void PlayAtPoint(AudioClip clip, Vector3 position, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A41 token=0x6008A41 RVA=0x2416A90");
    }

    [Token(Token = "0x6008A42")]
    [Address(RVA = "0x2416D30", Offset = "0x2415730", VA = "0x182416D30", Slot = "21")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A42 token=0x6008A42 RVA=0x2416D30");
    }
}
