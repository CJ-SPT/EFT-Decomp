// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E8B")]
[RequireComponent(typeof(Renderer))]
public class RainCondensator : MonoBehaviour
{
    [Token(Token = "0x40059C6")]
    private const float WeaponRippleTexScale = 8f;

    [Token(Token = "0x40059C7")]
    private const float HandRippleTexScale = 0.25f;

    [Token(Token = "0x40059C8")]
    private const string USERAIN = "USERAIN";

    [Token(Token = "0x40059C9")]
    private const string SMAP = "SMap";

    [Token(Token = "0x40059CA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _rippleTexScale;

    [Token(Token = "0x40059CB")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _skinnedMeshMaterial;

    [Token(Token = "0x40059CC")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _localRain;

    [Token(Token = "0x40059CD")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _localRainAverage;

    [Token(Token = "0x40059CE")]
    [FieldOffset(Offset = "0x20")]
    private bool _isSkinnedMeshRenderer;

    [Token(Token = "0x40059CF")]
    [FieldOffset(Offset = "0x28")]
    private MaterialPropertyBlock _materialPropertyBlock;

    [Token(Token = "0x40059D0")]
    [FieldOffset(Offset = "0x30")]
    private List<Material> _materials;

    [Token(Token = "0x40059D1")]
    [FieldOffset(Offset = "0x38")]
    private Renderer _renderer;

    [Token(Token = "0x40059D2")]
    [FieldOffset(Offset = "0x40")]
    private Vector3 _rainDir;

    [Token(Token = "0x60062E4")]
    [Address(RVA = "0x205A3A0", Offset = "0x2058DA0", VA = "0x18205A3A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062E4 token=0x60062E4 RVA=0x205A3A0");
    }

    [Token(Token = "0x60062E5")]
    [Address(RVA = "0x205A900", Offset = "0x2059300", VA = "0x18205A900")]
    public void UpdateValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062E5 token=0x60062E5 RVA=0x205A900");
    }

    [Token(Token = "0x60062E6")]
    [Address(RVA = "0x205AFF0", Offset = "0x20599F0", VA = "0x18205AFF0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062E6 token=0x60062E6 RVA=0x205AFF0");
    }

    [Token(Token = "0x60062E7")]
    [Address(RVA = "0x205B2A0", Offset = "0x2059CA0", VA = "0x18205B2A0")]
    public RainCondensator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062E7 token=0x60062E7 RVA=0x205B2A0");
    }

    [Token(Token = "0x60062E8")]
    [Address(RVA = "0x205B3A0", Offset = "0x2059DA0", VA = "0x18205B3A0")]
    static RainCondensator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062E8 token=0x60062E8 RVA=0x205B3A0");
    }
}
