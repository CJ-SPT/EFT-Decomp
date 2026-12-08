// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using uLipSync;
using UnityEngine;

namespace Cutscene;

[Token(Token = "0x200104A")]
public class ULipSyncCurvesPlayer : MonoBehaviour
{
    [Token(Token = "0x4006525")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private uLipSyncBakedDataPlayer _player;

    [Token(Token = "0x4006526")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private uLipSyncBlendShape _blendShape;

    [Token(Token = "0x4006527")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Animator _animator;

    [Token(Token = "0x4006528")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _minCurvesDuration;

    [Token(Token = "0x4006529")]
    [FieldOffset(Offset = "0x40")]
    private SkinnedMeshRenderer _skinnedMeshRenderer;

    [Token(Token = "0x400652A")]
    [FieldOffset(Offset = "0x48")]
    private BakedData _lastBakedData;

    [Token(Token = "0x400652B")]
    [FieldOffset(Offset = "0x50")]
    private BakedDataWithCurves.CurveData[] _curves;

    [Token(Token = "0x400652C")]
    [FieldOffset(Offset = "0x58")]
    private readonly Dictionary<string, int> _paramHashes;

    [Token(Token = "0x400652D")]
    [FieldOffset(Offset = "0x60")]
    private bool _isPlaying;

    [Token(Token = "0x1700108C")]
    public float Volume
    {
        [Token(Token = "0x6006CA8")]
        [Address(RVA = "0x21880F0", Offset = "0x2186AF0", VA = "0x1821880F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA8 token=0x6006CA8 RVA=0x21880F0"); }
        [Token(Token = "0x6006CA9")]
        [Address(RVA = "0x2188110", Offset = "0x2186B10", VA = "0x182188110")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CA9 token=0x6006CA9 RVA=0x2188110"); }
    }

    [Token(Token = "0x6006CAA")]
    [Address(RVA = "0x2188130", Offset = "0x2186B30", VA = "0x182188130")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CAA token=0x6006CAA RVA=0x2188130");
    }

    [Token(Token = "0x6006CAB")]
    [Address(RVA = "0x2188260", Offset = "0x2186C60", VA = "0x182188260")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CAB token=0x6006CAB RVA=0x2188260");
    }

    [Token(Token = "0x6006CAC")]
    [Address(RVA = "0x2188420", Offset = "0x2186E20", VA = "0x182188420")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CAC token=0x6006CAC RVA=0x2188420");
    }

    [Token(Token = "0x6006CAD")]
    [Address(RVA = "0x2188990", Offset = "0x2187390", VA = "0x182188990")]
    public void Play(BakedData bakedData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CAD token=0x6006CAD RVA=0x2188990");
    }

    [Token(Token = "0x6006CAE")]
    [Address(RVA = "0x2188AF0", Offset = "0x21874F0", VA = "0x182188AF0")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CAE token=0x6006CAE RVA=0x2188AF0");
    }

    [Token(Token = "0x6006CAF")]
    [Address(RVA = "0x2188BE0", Offset = "0x21875E0", VA = "0x182188BE0")]
    private void CacheCurves(BakedData bakedData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CAF token=0x6006CAF RVA=0x2188BE0");
    }

    [Token(Token = "0x6006CB0")]
    [Address(RVA = "0x2188E90", Offset = "0x2187890", VA = "0x182188E90")]
    private void ApplyCurves(float normalizedTime, float duration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB0 token=0x6006CB0 RVA=0x2188E90");
    }

    [Token(Token = "0x6006CB1")]
    [Address(RVA = "0x2189010", Offset = "0x2187A10", VA = "0x182189010")]
    private void ResetCurves()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB1 token=0x6006CB1 RVA=0x2189010");
    }

    [Token(Token = "0x6006CB2")]
    [Address(RVA = "0x21890F0", Offset = "0x2187AF0", VA = "0x1821890F0")]
    private int GetHash(string param)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB2 token=0x6006CB2 RVA=0x21890F0");
    }

    [Token(Token = "0x6006CB3")]
    [Address(RVA = "0x2189200", Offset = "0x2187C00", VA = "0x182189200")]
    public ULipSyncCurvesPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006CB3 token=0x6006CB3 RVA=0x2189200");
    }
}
