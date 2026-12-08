// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using CommonAssets.Scripts.Interactive.Sound;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200355C")]
public class LampSound
{
    [Token(Token = "0x401115C")]
    [FieldOffset(Offset = "0x10")]
    private readonly LampController _lampController;

    [Token(Token = "0x401115D")]
    [FieldOffset(Offset = "0x18")]
    private readonly ILampSoundController _soundController;

    [Token(Token = "0x401115E")]
    [FieldOffset(Offset = "0x20")]
    private bool _readyToFlick;

    [Token(Token = "0x601476F")]
    [Address(RVA = "0x1387D20", Offset = "0x1386720", VA = "0x181387D20")]
    public LampSound(LampController lampController, int seed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601476F token=0x601476F RVA=0x1387D20");
    }

    [Token(Token = "0x6014770")]
    [Address(RVA = "0x1387FF0", Offset = "0x13869F0", VA = "0x181387FF0")]
    public void PlayFlickeringSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014770 token=0x6014770 RVA=0x1387FF0");
    }

    [Token(Token = "0x6014771")]
    [Address(RVA = "0x13880F0", Offset = "0x1386AF0", VA = "0x1813880F0")]
    public void ProcessTurnOnFlickering(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014771 token=0x6014771 RVA=0x13880F0");
    }

    [Token(Token = "0x6014772")]
    [Address(RVA = "0x13881A0", Offset = "0x1386BA0", VA = "0x1813881A0")]
    public void PlayTurnOffClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014772 token=0x6014772 RVA=0x13881A0");
    }

    [Token(Token = "0x6014773")]
    [Address(RVA = "0x13882F0", Offset = "0x1386CF0", VA = "0x1813882F0")]
    public void PlayAudio([CanBeNull] AudioClip clip, bool loop = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014773 token=0x6014773 RVA=0x13882F0");
    }

    [Token(Token = "0x6014774")]
    [Address(RVA = "0x1388400", Offset = "0x1386E00", VA = "0x181388400")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014774 token=0x6014774 RVA=0x1388400");
    }

    [Token(Token = "0x6014775")]
    [Address(RVA = "0x1388450", Offset = "0x1386E50", VA = "0x181388450")]
    public void StopAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014775 token=0x6014775 RVA=0x1388450");
    }

    [Token(Token = "0x6014776")]
    [Address(RVA = "0x13884A0", Offset = "0x1386EA0", VA = "0x1813884A0")]
    public void ReleaseAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014776 token=0x6014776 RVA=0x13884A0");
    }

    [Token(Token = "0x6014777")]
    [Address(RVA = "0x13884F0", Offset = "0x1386EF0", VA = "0x1813884F0")]
    public void ContinuePlay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014777 token=0x6014777 RVA=0x13884F0");
    }
}
