// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.RainScreenDropsStructure;

[Token(Token = "0x2000059")]
public class RainScreenDropsPlacer
{
    [Token(Token = "0x400027F")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x4000280")]
    [FieldOffset(Offset = "0x18")]
    private RenderTexture _dropsTexture;

    [Token(Token = "0x4000281")]
    [FieldOffset(Offset = "0x20")]
    private float _rainDropsDelay;

    [Token(Token = "0x4000282")]
    [FieldOffset(Offset = "0x24")]
    private Vector2 _dropsScale;

    [Token(Token = "0x4000283")]
    [FieldOffset(Offset = "0x2C")]
    private float _dropLifetime;

    [Token(Token = "0x4000284")]
    [FieldOffset(Offset = "0x30")]
    private float _dropLifetimeWihtoutGlass;

    [Token(Token = "0x4000285")]
    [FieldOffset(Offset = "0x34")]
    private int _maxDropsAtOnce;

    [Token(Token = "0x4000286")]
    private const float AmountScale = 1.2f;

    [Token(Token = "0x4000287")]
    [FieldOffset(Offset = "0x38")]
    private bool _invertLifetime;

    [Token(Token = "0x4000288")]
    [FieldOffset(Offset = "0x40")]
    private readonly Queue<SingleDrop> _freeDrops;

    [Token(Token = "0x4000289")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<SingleDrop> _dropsInUse;

    [Token(Token = "0x400028A")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<SingleDrop> _pendingForRemovalList;

    [Token(Token = "0x400028B")]
    [FieldOffset(Offset = "0x58")]
    private Transform _cameraTransform;

    [Token(Token = "0x400028C")]
    [FieldOffset(Offset = "0x60")]
    private Camera _targetCamera;

    [Token(Token = "0x400028D")]
    [FieldOffset(Offset = "0x68")]
    private Material _dropMaterial;

    [Token(Token = "0x400028E")]
    private const float _intensityThreshold = 0.15f;

    [Token(Token = "0x400028F")]
    [FieldOffset(Offset = "0x70")]
    private float _timer;

    [Token(Token = "0x4000290")]
    [FieldOffset(Offset = "0x74")]
    private float _offGlassScaleMultiplier;

    [Token(Token = "0x4000291")]
    [FieldOffset(Offset = "0x78")]
    private float _currentScaleMultiplier;

    [Token(Token = "0x4000292")]
    [FieldOffset(Offset = "0x7C")]
    private float _currentDropLifetime;

    [Token(Token = "0x4000293")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private bool IsCameraUnderRain__BackingField;

    [Token(Token = "0x170000CF")]
    public float Intensity
    {
        [Token(Token = "0x6000200")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000200 nativeRVA=0x7262B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x6000201")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000201 nativeRVA=0x7262C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x170000D0")]
    public bool IsCameraUnderRain
    {
        [Token(Token = "0x6000202")]
        [Address(RVA = "0xA53B50", Offset = "0xA52550", VA = "0x180A53B50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000202 nativeRVA=0xA53B50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsCameraUnderRain__BackingField;
        }
        [Token(Token = "0x6000203")]
        [Address(RVA = "0xA53B60", Offset = "0xA52560", VA = "0x180A53B60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000203 nativeRVA=0xA53B60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsCameraUnderRain__BackingField = value;
        }
    }

    [Token(Token = "0x6000204")]
    [Address(RVA = "0x4A0FDA0", Offset = "0x4A0E7A0", VA = "0x184A0FDA0")]
    public RainScreenDropsPlacer(RenderTexture dropsTexture, Camera targetCamera, RainScreenDropsProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000204 token=0x6000204 RVA=0x4A0FDA0");
    }

    [Token(Token = "0x6000205")]
    [Address(RVA = "0x4A104E0", Offset = "0x4A0EEE0", VA = "0x184A104E0")]
    public void Update(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000205 token=0x6000205 RVA=0x4A104E0");
    }

    [Token(Token = "0x6000206")]
    [Address(RVA = "0x4A10770", Offset = "0x4A0F170", VA = "0x184A10770")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000206 token=0x6000206 RVA=0x4A10770");
    }

    [Token(Token = "0x6000207")]
    [Address(RVA = "0x4A10840", Offset = "0x4A0F240", VA = "0x184A10840")]
    private void UpdateAndDrawDrops(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000207 token=0x6000207 RVA=0x4A10840");
    }

    [Token(Token = "0x6000208")]
    [Address(RVA = "0x4A10CA0", Offset = "0x4A0F6A0", VA = "0x184A10CA0")]
    private void SpawnDrop(float amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000208 token=0x6000208 RVA=0x4A10CA0");
    }

    [Token(Token = "0x6000209")]
    [Address(RVA = "0x4A11060", Offset = "0x4A0FA60", VA = "0x184A11060")]
    private void BackDropCallback(SingleDrop drop)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000209 token=0x6000209 RVA=0x4A11060");
    }

    [Token(Token = "0x600020A")]
    [Address(RVA = "0x4A110E0", Offset = "0x4A0FAE0", VA = "0x184A110E0")]
    public void ChangeGlassState(bool hasGlasses)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600020A token=0x600020A RVA=0x4A110E0");
    }
}
