// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio;

[Token(Token = "0x20010CC")]
[RequireComponent(typeof(BetterSource))]
public class ReverbShaper : MonoBehaviour, IManualUpdated
{
    [Token(Token = "0x4006786")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AnimationCurve _envelope;

    [Token(Token = "0x4006787")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _minReverbDB;

    [Token(Token = "0x4006788")]
    [FieldOffset(Offset = "0x30")]
    private BetterSource _controlledSource;

    [Token(Token = "0x4006789")]
    [FieldOffset(Offset = "0x38")]
    private float _maxReverbDB;

    [Token(Token = "0x400678A")]
    [FieldOffset(Offset = "0x3C")]
    private float _timer;

    [Token(Token = "0x400678B")]
    [FieldOffset(Offset = "0x40")]
    private float _curveDuration;

    [Token(Token = "0x400678C")]
    [FieldOffset(Offset = "0x44")]
    private bool _isPlaying;

    [Token(Token = "0x6006ED5")]
    [Address(RVA = "0x21AD920", Offset = "0x21AC320", VA = "0x1821AD920")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED5 token=0x6006ED5 RVA=0x21AD920");
    }

    [Token(Token = "0x6006ED6")]
    [Address(RVA = "0x21ADB40", Offset = "0x21AC540", VA = "0x1821ADB40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED6 token=0x6006ED6 RVA=0x21ADB40");
    }

    [Token(Token = "0x6006ED7")]
    [Address(RVA = "0x21ADC80", Offset = "0x21AC680", VA = "0x1821ADC80")]
    private void StateChangedHandler(BetterSource betterSource, BetterSource.EPlayBackState playBackState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED7 token=0x6006ED7 RVA=0x21ADC80");
    }

    [Token(Token = "0x6006ED8")]
    [Address(RVA = "0x21ADCD0", Offset = "0x21AC6D0", VA = "0x1821ADCD0", Slot = "4")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED8 token=0x6006ED8 RVA=0x21ADCD0");
    }

    [Token(Token = "0x6006ED9")]
    [Address(RVA = "0x8A8DA0", Offset = "0x8A77A0", VA = "0x1808A8DA0", Slot = "5")]
    public void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006ED9 token=0x6006ED9 RVA=0x8A8DA0");
    }

    [Token(Token = "0x6006EDA")]
    [Address(RVA = "0x21ADE60", Offset = "0x21AC860", VA = "0x1821ADE60")]
    public ReverbShaper()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EDA token=0x6006EDA RVA=0x21ADE60");
    }
}
