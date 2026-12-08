// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200115A")]
public sealed class AsyncSoundObstructionCalculator : SoundObstructionCalculator
{
    [Token(Token = "0x4006A67")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<SoundRay> _checkRays;

    [Token(Token = "0x4006A68")]
    [FieldOffset(Offset = "0x30")]
    private readonly AsyncRaycaster _raycaster;

    [Token(Token = "0x4006A69")]
    [FieldOffset(Offset = "0x38")]
    private readonly Vector3 _verticalOffset;

    [Token(Token = "0x4006A6A")]
    [FieldOffset(Offset = "0x44")]
    private float _totalObstructionEffect;

    [Token(Token = "0x4006A6B")]
    [FieldOffset(Offset = "0x48")]
    private bool _isNeedVerticalOcclusion;

    [Token(Token = "0x6007281")]
    [Address(RVA = "0x21E4720", Offset = "0x21E3120", VA = "0x1821E4720")]
    public AsyncSoundObstructionCalculator(SpatialAudioSystem audioSystem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007281 token=0x6007281 RVA=0x21E4720");
    }

    [Token(Token = "0x6007282")]
    [Address(RVA = "0x21E4940", Offset = "0x21E3340", VA = "0x1821E4940", Slot = "11")]
    protected override void OnUpdate(AudioSourceContainer sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007282 token=0x6007282 RVA=0x21E4940");
    }

    [Token(Token = "0x6007283")]
    [Address(RVA = "0x21E4C60", Offset = "0x21E3660", VA = "0x1821E4C60", Slot = "8")]
    public override float GetScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007283 token=0x6007283 RVA=0x21E4C60");
    }

    [Token(Token = "0x6007284")]
    [Address(RVA = "0x21E4CF0", Offset = "0x21E36F0", VA = "0x1821E4CF0")]
    private void FillRaycasterCommandsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007284 token=0x6007284 RVA=0x21E4CF0");
    }

    [Token(Token = "0x6007285")]
    [Address(RVA = "0x21E5020", Offset = "0x21E3A20", VA = "0x1821E5020")]
    private void FillCheckRays(Vector3 soundPos, Vector3 listenerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007285 token=0x6007285 RVA=0x21E5020");
    }

    [Token(Token = "0x6007286")]
    [Address(RVA = "0x21E62F0", Offset = "0x21E4CF0", VA = "0x1821E62F0", Slot = "12")]
    protected override void OnLateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007286 token=0x6007286 RVA=0x21E62F0");
    }

    [Token(Token = "0x6007287")]
    [Address(RVA = "0x21E6380", Offset = "0x21E4D80", VA = "0x1821E6380")]
    private void CastRays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007287 token=0x6007287 RVA=0x21E6380");
    }

    [Token(Token = "0x6007288")]
    [Address(RVA = "0x21E6560", Offset = "0x21E4F60", VA = "0x1821E6560")]
    private void UpdateObstructionEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007288 token=0x6007288 RVA=0x21E6560");
    }

    [Token(Token = "0x6007289")]
    [Address(RVA = "0x21E6710", Offset = "0x21E5110", VA = "0x1821E6710")]
    private float CheckObstacles(RaycastHit[] hits)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007289 token=0x6007289 RVA=0x21E6710");
    }

    [Token(Token = "0x600728A")]
    [Address(RVA = "0x21E6910", Offset = "0x21E5310", VA = "0x1821E6910", Slot = "14")]
    protected override void OnDispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600728A token=0x600728A RVA=0x21E6910");
    }
}
