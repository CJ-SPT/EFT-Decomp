// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

namespace EFT;

[Token(Token = "0x2001B8B")]
public class TacticalRangeFinderController : MonoBehaviour
{
    [Token(Token = "0x2001B8C")]
    private enum DistanceOutputFormat
    {
        [Token(Token = "0x400A043")]
        FourDigits,

        [Token(Token = "0x400A044")]
        ThreeDigitsAndDot,
    }

    [Token(Token = "0x400A036")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private DistanceOutputFormat _distanceOutputFormat;

    [Token(Token = "0x400A037")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _noDistanceText;

    [Token(Token = "0x400A038")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _delayInSecsBetweenCasts;

    [Token(Token = "0x400A039")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Canvas _canvas;

    [Token(Token = "0x400A03A")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TMP_Text _textOnDisplay;

    [Token(Token = "0x400A03B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Transform _boneToCastRay;

    [Token(Token = "0x400A03C")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _rayStartOffset;

    [Token(Token = "0x400A03D")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _maxCastDistance;

    [Token(Token = "0x400A03E")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _cullDistance;

    [Token(Token = "0x400A03F")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private LayerMask _mask;

    [Token(Token = "0x400A040")]
    [FieldOffset(Offset = "0x60")]
    private float _timeSinceLastDelay;

    [Token(Token = "0x400A041")]
    [FieldOffset(Offset = "0x68")]
    private readonly CustomSampler _profiler;

    [Token(Token = "0x600B44E")]
    [Address(RVA = "0x861730", Offset = "0x860130", VA = "0x180861730")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B44E token=0x600B44E RVA=0x861730");
    }

    [Token(Token = "0x600B44F")]
    [Address(RVA = "0x8618A0", Offset = "0x8602A0", VA = "0x1808618A0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B44F token=0x600B44F RVA=0x8618A0");
    }

    [Token(Token = "0x600B450")]
    [Address(RVA = "0x861990", Offset = "0x860390", VA = "0x180861990")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B450 token=0x600B450 RVA=0x861990");
    }

    [Token(Token = "0x600B451")]
    [Address(RVA = "0x861C20", Offset = "0x860620", VA = "0x180861C20")]
    private void MeasureDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B451 token=0x600B451 RVA=0x861C20");
    }

    [Token(Token = "0x600B452")]
    [Address(RVA = "0x862080", Offset = "0x860A80", VA = "0x180862080")]
    public TacticalRangeFinderController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B452 token=0x600B452 RVA=0x862080");
    }
}
