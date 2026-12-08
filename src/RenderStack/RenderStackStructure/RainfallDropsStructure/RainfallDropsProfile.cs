// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.RainfallDropsStructure;

[Token(Token = "0x200017D")]
[CreateAssetMenu(menuName = "RenderStack/Features/Rainfall Drops")]
public class RainfallDropsProfile : FeatureProfile<RainfallDrops>
{
    [Token(Token = "0x4000BA8")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000BA9")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _intensityThreshold;

    [Token(Token = "0x4000BAA")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Range(128f, 16384f)]
    private int _count;

    [Token(Token = "0x4000BAB")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    [SerializeField]
    private Vector2 _minSize;

    [Token(Token = "0x4000BAC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Vector2 _maxSize;

    [Token(Token = "0x4000BAD")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector2 _sizeAdjustment;

    [Token(Token = "0x4000BAE")]
    [FieldOffset(Offset = "0x48")]
    [Space]
    [SerializeField]
    private Vector2 _minMaxSideSpeed;

    [Token(Token = "0x4000BAF")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private Vector2 _minMaxDensity;

    [Token(Token = "0x4000BB0")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _dropsAlphaClose;

    [Token(Token = "0x4000BB1")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    private float _minAmbient;

    [Token(Token = "0x4000BB2")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _sideSpeed;

    [Token(Token = "0x1700044A")]
    public Material Material
    {
        [Token(Token = "0x6000A65")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000A65 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x1700044B")]
    public float IntensityThreshold
    {
        [Token(Token = "0x6000A66")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06000A66 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensityThreshold;
        }
    }

    [Token(Token = "0x1700044C")]
    public int Count
    {
        [Token(Token = "0x6000A67")]
        [Address(RVA = "0x871A50", Offset = "0x870450", VA = "0x180871A50")]
        get
        {
            // Reimplemented token=0x06000A67 nativeRVA=0x871A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._count;
        }
    }

    [Token(Token = "0x1700044D")]
    public Vector2 MinSize
    {
        [Token(Token = "0x6000A68")]
        [Address(RVA = "0x12244B0", Offset = "0x1222EB0", VA = "0x1812244B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A68 token=0x6000A68 RVA=0x12244B0"); }
    }

    [Token(Token = "0x1700044E")]
    public Vector2 MaxSize
    {
        [Token(Token = "0x6000A69")]
        [Address(RVA = "0xE83410", Offset = "0xE81E10", VA = "0x180E83410")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A69 token=0x6000A69 RVA=0xE83410"); }
    }

    [Token(Token = "0x1700044F")]
    public Vector2 SizeAdjustment
    {
        [Token(Token = "0x6000A6A")]
        [Address(RVA = "0xE83440", Offset = "0xE81E40", VA = "0x180E83440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6A token=0x6000A6A RVA=0xE83440"); }
    }

    [Token(Token = "0x17000450")]
    public Vector2 MinMaxSideSpeed
    {
        [Token(Token = "0x6000A6B")]
        [Address(RVA = "0xE83470", Offset = "0xE81E70", VA = "0x180E83470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6B token=0x6000A6B RVA=0xE83470"); }
    }

    [Token(Token = "0x17000451")]
    public Vector2 MinMaxDensity
    {
        [Token(Token = "0x6000A6C")]
        [Address(RVA = "0xEE3F90", Offset = "0xEE2990", VA = "0x180EE3F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A6C token=0x6000A6C RVA=0xEE3F90"); }
    }

    [Token(Token = "0x17000452")]
    public float DropsAlphaClose
    {
        [Token(Token = "0x6000A6D")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06000A6D nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._dropsAlphaClose;
        }
    }

    [Token(Token = "0x17000453")]
    public float MinAmbient
    {
        [Token(Token = "0x6000A6E")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06000A6E nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minAmbient;
        }
    }

    [Token(Token = "0x17000454")]
    public float SideSpeed
    {
        [Token(Token = "0x6000A6F")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06000A6F nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sideSpeed;
        }
    }

    [Token(Token = "0x6000A70")]
    [Address(RVA = "0x4B00D00", Offset = "0x4AFF700", VA = "0x184B00D00", Slot = "5")]
    protected override RainfallDrops CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A70 token=0x6000A70 RVA=0x4B00D00");
    }

    [Token(Token = "0x6000A71")]
    [Address(RVA = "0x4B00D60", Offset = "0x4AFF760", VA = "0x184B00D60")]
    public RainfallDropsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000A71 token=0x6000A71 RVA=0x4B00D60");
    }
}
