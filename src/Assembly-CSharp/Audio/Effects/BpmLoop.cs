// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Token(Token = "0x2001122")]
public sealed class BpmLoop
{
    [Token(Token = "0x2001123")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40068FA")]
        [FieldOffset(Offset = "0x10")]
        public BpmLoop _003C_003E4__this;

        [Token(Token = "0x40068FB")]
        [FieldOffset(Offset = "0x18")]
        public float fadeOutTime;

        [Token(Token = "0x60070D7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D7 token=0x60070D7 RVA=0x6C2000");
        }

        [Token(Token = "0x60070D8")]
        [Address(RVA = "0x21CA0C0", Offset = "0x21C8AC0", VA = "0x1821CA0C0")]
        internal void _003CStartForTime_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D8 token=0x60070D8 RVA=0x21CA0C0");
        }
    }

    [Token(Token = "0x40068F4")]
    [FieldOffset(Offset = "0x10")]
    private readonly LoopedSound _sound;

    [Token(Token = "0x40068F5")]
    [FieldOffset(Offset = "0x18")]
    private readonly AudioClip _clip;

    [Token(Token = "0x40068F6")]
    [FieldOffset(Offset = "0x20")]
    private readonly float _baseBpm;

    [Token(Token = "0x40068F7")]
    [FieldOffset(Offset = "0x24")]
    private float _bpm;

    [Token(Token = "0x40068F8")]
    [FieldOffset(Offset = "0x28")]
    private bool _isStopping;

    [Token(Token = "0x40068F9")]
    [FieldOffset(Offset = "0x30")]
    private Tween _scheduledStop;

    [Token(Token = "0x17001110")]
    private float Pitch
    {
        [Token(Token = "0x60070D4")]
        [Address(RVA = "0x21CA030", Offset = "0x21C8A30", VA = "0x1821CA030")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D4 token=0x60070D4 RVA=0x21CA030"); }
    }

    [Token(Token = "0x60070CF")]
    [Address(RVA = "0x21C9B20", Offset = "0x21C8520", VA = "0x1821C9B20")]
    public BpmLoop(AudioClip clip, float baseBpm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070CF token=0x60070CF RVA=0x21C9B20");
    }

    [Token(Token = "0x60070D0")]
    [Address(RVA = "0x21C9C30", Offset = "0x21C8630", VA = "0x1821C9C30")]
    public void Start(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D0 token=0x60070D0 RVA=0x21C9C30");
    }

    [Token(Token = "0x60070D1")]
    [Address(RVA = "0x21C9CC0", Offset = "0x21C86C0", VA = "0x1821C9CC0")]
    public void StartForTime(float volume, float duration, float fadeOutTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D1 token=0x60070D1 RVA=0x21C9CC0");
    }

    [Token(Token = "0x60070D2")]
    [Address(RVA = "0x21C9EA0", Offset = "0x21C88A0", VA = "0x1821C9EA0")]
    public void Stop(float fadeOutTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D2 token=0x60070D2 RVA=0x21C9EA0");
    }

    [Token(Token = "0x60070D3")]
    [Address(RVA = "0x21C9F90", Offset = "0x21C8990", VA = "0x1821C9F90")]
    public void SetBpm(float bpm)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D3 token=0x60070D3 RVA=0x21C9F90");
    }

    [Token(Token = "0x60070D5")]
    [Address(RVA = "0x21CA050", Offset = "0x21C8A50", VA = "0x1821CA050")]
    private void CancelScheduledStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D5 token=0x60070D5 RVA=0x21CA050");
    }

    [Token(Token = "0x60070D6")]
    [Address(RVA = "0xA81860", Offset = "0xA80260", VA = "0x180A81860")]
    [CompilerGenerated]
    private void _003CStop_003Eb__9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060070D6 token=0x60070D6 RVA=0xA81860");
    }
}
