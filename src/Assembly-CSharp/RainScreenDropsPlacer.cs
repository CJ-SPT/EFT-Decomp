// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E96")]
public class RainScreenDropsPlacer
{
    [Token(Token = "0x4005A66")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x4005A67")]
    [FieldOffset(Offset = "0x18")]
    private RenderTexture _dropsTexture;

    [Token(Token = "0x4005A68")]
    [FieldOffset(Offset = "0x20")]
    private float _rainDropsDelay;

    [Token(Token = "0x4005A69")]
    [FieldOffset(Offset = "0x24")]
    private Vector2 _dropsScale;

    [Token(Token = "0x4005A6A")]
    [FieldOffset(Offset = "0x2C")]
    private float _dropLifetime;

    [Token(Token = "0x4005A6B")]
    [FieldOffset(Offset = "0x30")]
    private float _dropLifetimeWihtoutGlass;

    [Token(Token = "0x4005A6C")]
    [FieldOffset(Offset = "0x34")]
    private int _maxDropsAtOnce;

    [Token(Token = "0x4005A6D")]
    private const float AmountScale = 1.2f;

    [Token(Token = "0x4005A6E")]
    [FieldOffset(Offset = "0x38")]
    private bool _invertLifetime;

    [Token(Token = "0x4005A6F")]
    [FieldOffset(Offset = "0x40")]
    private readonly Queue<SingleDrop> _freeDrops;

    [Token(Token = "0x4005A70")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<SingleDrop> _dropsInUse;

    [Token(Token = "0x4005A71")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<SingleDrop> _pendingForRemovalList;

    [Token(Token = "0x4005A72")]
    [FieldOffset(Offset = "0x58")]
    private Transform _cameraTransform;

    [Token(Token = "0x4005A73")]
    [FieldOffset(Offset = "0x60")]
    private Camera _targetCamera;

    [Token(Token = "0x4005A74")]
    [FieldOffset(Offset = "0x68")]
    private Material _dropMaterial;

    [Token(Token = "0x4005A75")]
    private const float _intensityThreshold = 0.15f;

    [Token(Token = "0x4005A76")]
    [FieldOffset(Offset = "0x70")]
    private float _timer;

    [Token(Token = "0x4005A77")]
    [FieldOffset(Offset = "0x74")]
    private bool enabled;

    [Token(Token = "0x4005A78")]
    [FieldOffset(Offset = "0x78")]
    private float _offGlassScaleMultiplier;

    [Token(Token = "0x4005A79")]
    [FieldOffset(Offset = "0x7C")]
    private float _currentScaleMultiplier;

    [Token(Token = "0x4005A7A")]
    [FieldOffset(Offset = "0x80")]
    private float _currentDropLifetime;

    [Token(Token = "0x17000F55")]
    public float Intensity
    {
        [Token(Token = "0x6006339")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006339 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x600633A")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600633A nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x600633B")]
    [Address(RVA = "0x2061380", Offset = "0x205FD80", VA = "0x182061380")]
    public RainScreenDropsPlacer(
        AnimationCurve scaleCurve,
        RenderTexture dropsTexture,
        int dropsAmount,
        float rainDropsDelay,
        Vector2 dropsScale,
        float dropLifetime,
        float dropLifetimeWithoutGlass,
        int maxDropsAtOnce,
        Camera targetCamera,
        Material dropMaterial,
        float offGlassScaleMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600633B token=0x600633B RVA=0x2061380");
    }

    [Token(Token = "0x600633C")]
    [Address(RVA = "0x20615E0", Offset = "0x205FFE0", VA = "0x1820615E0")]
    public void UpdateValues(
        AnimationCurve scaleCurve,
        RenderTexture dropsTexture,
        int dropsAmount,
        float rainDropsDelay,
        Vector2 dropsScale,
        float dropLifetime,
        float dropLifetimeWithoutGlass,
        int maxDropsAtOnce,
        Camera targetCamera,
        Material dropMaterial,
        float offGlassScaleMultiplier
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600633C token=0x600633C RVA=0x20615E0");
    }

    [Token(Token = "0x600633D")]
    [Address(RVA = "0x2061AC0", Offset = "0x20604C0", VA = "0x182061AC0")]
    public void Update(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600633D token=0x600633D RVA=0x2061AC0");
    }

    [Token(Token = "0x600633E")]
    [Address(RVA = "0x2061E20", Offset = "0x2060820", VA = "0x182061E20")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600633E token=0x600633E RVA=0x2061E20");
    }

    [Token(Token = "0x600633F")]
    [Address(RVA = "0x2061EF0", Offset = "0x20608F0", VA = "0x182061EF0")]
    private void UpdateAndDrawDrops(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600633F token=0x600633F RVA=0x2061EF0");
    }

    [Token(Token = "0x6006340")]
    [Address(RVA = "0x2062350", Offset = "0x2060D50", VA = "0x182062350")]
    private void SpawnDrop(float amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006340 token=0x6006340 RVA=0x2062350");
    }

    [Token(Token = "0x6006341")]
    [Address(RVA = "0x2062710", Offset = "0x2061110", VA = "0x182062710")]
    private void BackDropCallback(SingleDrop drop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006341 token=0x6006341 RVA=0x2062710");
    }

    [Token(Token = "0x6006342")]
    [Address(RVA = "0x2062790", Offset = "0x2061190", VA = "0x182062790")]
    public void ChangeGlassState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006342 token=0x6006342 RVA=0x2062790");
    }
}
