// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GradingPostFxStructure;

[Token(Token = "0x2000080")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/GradingPostFx")]
public class GradingPostFxProfile : ImageEffectProfile<GradingPostFx>
{
    [Token(Token = "0x40003E6")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40003E7")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _weatherDesaturate;

    [Token(Token = "0x40003E8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ColorBlindConnector[] _colorBlindTextures;

    [Token(Token = "0x40003E9")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private FilterConnector[] _filteres;

    [Token(Token = "0x40003EA")]
    [FieldOffset(Offset = "0x48")]
    [Header("Defaults")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _clarity;

    [Token(Token = "0x40003EB")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _brightness;

    [Token(Token = "0x40003EC")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _lumaSharpen;

    [Token(Token = "0x40003ED")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _adaptiveSharpen;

    [Token(Token = "0x40003EE")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Filter _filter;

    [Token(Token = "0x40003EF")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _filterAmount;

    [Token(Token = "0x40003F0")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _saturation;

    [Token(Token = "0x40003F1")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colourfulness;

    [Token(Token = "0x40003F2")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private ColorBlindMode _colorBlindMode;

    [Token(Token = "0x40003F3")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _colorBlindAmount;

    [Token(Token = "0x17000161")]
    public Shader Shader
    {
        [Token(Token = "0x600034D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600034D nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000162")]
    public IReadOnlyList<ColorBlindConnector> ColorBlindTextures
    {
        [Token(Token = "0x600034E")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034E token=0x600034E RVA=0x72C150"); }
    }

    [Token(Token = "0x17000163")]
    public IReadOnlyList<FilterConnector> Filteres
    {
        [Token(Token = "0x600034F")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034F token=0x600034F RVA=0x7397A0"); }
    }

    [Token(Token = "0x17000164")]
    public float WeatherDesaturate
    {
        [Token(Token = "0x6000350")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x06000350 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._weatherDesaturate;
        }
    }

    [Token(Token = "0x17000165")]
    public float Clarity
    {
        [Token(Token = "0x6000351")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06000351 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._clarity;
        }
    }

    [Token(Token = "0x17000166")]
    public float Brightness
    {
        [Token(Token = "0x6000352")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000352 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x17000167")]
    public float LumaSharpen
    {
        [Token(Token = "0x6000353")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06000353 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lumaSharpen;
        }
    }

    [Token(Token = "0x17000168")]
    public float AdaptiveSharpen
    {
        [Token(Token = "0x6000354")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x06000354 nativeRVA=0x927B30.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._adaptiveSharpen;
        }
    }

    [Token(Token = "0x17000169")]
    public Filter Filter
    {
        [Token(Token = "0x6000355")]
        [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
        get
        {
            // Reimplemented token=0x06000355 nativeRVA=0xCB3470.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._filter;
        }
    }

    [Token(Token = "0x1700016A")]
    public float FilterAmount
    {
        [Token(Token = "0x6000356")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x06000356 nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._filterAmount;
        }
    }

    [Token(Token = "0x1700016B")]
    public float Saturation
    {
        [Token(Token = "0x6000357")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x06000357 nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._saturation;
        }
    }

    [Token(Token = "0x1700016C")]
    public float Colourfulness
    {
        [Token(Token = "0x6000358")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x06000358 nativeRVA=0x78D420.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colourfulness;
        }
    }

    [Token(Token = "0x1700016D")]
    public ColorBlindMode ColorBlindMode
    {
        [Token(Token = "0x6000359")]
        [Address(RVA = "0x739D10", Offset = "0x738710", VA = "0x180739D10")]
        get
        {
            // Reimplemented token=0x06000359 nativeRVA=0x739D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorBlindMode;
        }
    }

    [Token(Token = "0x1700016E")]
    public float ColorBlindAmount
    {
        [Token(Token = "0x600035A")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x0600035A nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorBlindAmount;
        }
    }

    [Token(Token = "0x600035B")]
    [Address(RVA = "0x4A1F8D0", Offset = "0x4A1E2D0", VA = "0x184A1F8D0", Slot = "6")]
    protected override GradingPostFx CreateInternal(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035B token=0x600035B RVA=0x4A1F8D0");
    }

    [Token(Token = "0x600035C")]
    [Address(RVA = "0x4A1F940", Offset = "0x4A1E340", VA = "0x184A1F940")]
    public GradingPostFxProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600035C token=0x600035C RVA=0x4A1F940");
    }
}
