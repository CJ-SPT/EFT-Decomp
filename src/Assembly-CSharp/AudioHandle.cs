// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ABF")]
public readonly struct AudioHandle
{
    [Token(Token = "0x40040C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly BetterSource _source;

    [Token(Token = "0x40040C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private readonly uint _generation;

    [Token(Token = "0x17000BD6")]
    public static AudioHandle Invalid
    {
        [Token(Token = "0x6004B68")]
        [Address(RVA = "0x1E18F20", Offset = "0x1E17920", VA = "0x181E18F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B68 token=0x6004B68 RVA=0x1E18F20"); }
    }

    [Token(Token = "0x17000BD7")]
    public bool IsValid
    {
        [Token(Token = "0x6004B6A")]
        [Address(RVA = "0x1E19140", Offset = "0x1E17B40", VA = "0x181E19140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B6A token=0x6004B6A RVA=0x1E19140"); }
    }

    [Token(Token = "0x17000BD8")]
    public BetterSource Source
    {
        [Token(Token = "0x6004B6B")]
        [Address(RVA = "0x1E192F0", Offset = "0x1E17CF0", VA = "0x181E192F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B6B token=0x6004B6B RVA=0x1E192F0"); }
    }

    [Token(Token = "0x6004B69")]
    [Address(RVA = "0x1E18F50", Offset = "0x1E17950", VA = "0x181E18F50")]
    internal AudioHandle(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B69 token=0x6004B69 RVA=0x1E18F50");
    }

    [Token(Token = "0x6004B6C")]
    [Address(RVA = "0x1E19320", Offset = "0x1E17D20", VA = "0x181E19320")]
    public void Stop(float fadeOut = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B6C token=0x6004B6C RVA=0x1E19320");
    }

    [Token(Token = "0x6004B6D")]
    [Address(RVA = "0x1E19360", Offset = "0x1E17D60", VA = "0x181E19360")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B6D token=0x6004B6D RVA=0x1E19360");
    }

    [Token(Token = "0x6004B6E")]
    [Address(RVA = "0x1E193B0", Offset = "0x1E17DB0", VA = "0x181E193B0")]
    public void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B6E token=0x6004B6E RVA=0x1E193B0");
    }

    [Token(Token = "0x6004B6F")]
    [Address(RVA = "0x1E19400", Offset = "0x1E17E00", VA = "0x181E19400")]
    public void SetPitch(float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B6F token=0x6004B6F RVA=0x1E19400");
    }

    [Token(Token = "0x6004B70")]
    [Address(RVA = "0x1E19450", Offset = "0x1E17E50", VA = "0x181E19450")]
    public bool FadeIn(float time, [Optional] Action onDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B70 token=0x6004B70 RVA=0x1E19450");
    }

    [Token(Token = "0x6004B71")]
    [Address(RVA = "0x1E194C0", Offset = "0x1E17EC0", VA = "0x181E194C0")]
    public bool FadeOut(float time, [Optional] Action onDone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B71 token=0x6004B71 RVA=0x1E194C0");
    }

    [Token(Token = "0x6004B72")]
    [Address(RVA = "0x1E19530", Offset = "0x1E17F30", VA = "0x181E19530")]
    public void StartTracking(Transform target, [Optional] Vector3 positionOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B72 token=0x6004B72 RVA=0x1E19530");
    }

    [Token(Token = "0x6004B73")]
    [Address(RVA = "0x1E195A0", Offset = "0x1E17FA0", VA = "0x181E195A0")]
    public void StopTracking()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B73 token=0x6004B73 RVA=0x1E195A0");
    }
}
