// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002D2")]
[CreateAssetMenu(menuName = "RenderStack/Details/Foliage Prototype")]
public sealed class DetailFoliagePrototype : DetailPrototypeAsset, IDetailBillboardPrototype
{
    [Token(Token = "0x40012A2")]
    [FieldOffset(Offset = "0x28")]
    [Header("Surface")]
    [SerializeField]
    private Texture2D _albedo;

    [Token(Token = "0x40012A3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture2D _normalMap;

    [Token(Token = "0x40012A4")]
    [FieldOffset(Offset = "0x38")]
    [Header("Coloring")]
    [SerializeField]
    private Color _healthyColor;

    [Token(Token = "0x40012A5")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private Color _dryColor;

    [Token(Token = "0x40012A6")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _cutoff;

    [Token(Token = "0x40012A7")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Min(0.01f)]
    private float _noiseSpread;

    [Token(Token = "0x40012A8")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _ambientOcclusion;

    [Token(Token = "0x40012A9")]
    [FieldOffset(Offset = "0x64")]
    [Header("Motion")]
    [SerializeField]
    private bool _canMove;

    [Token(Token = "0x40012AA")]
    [FieldOffset(Offset = "0x68")]
    [Header("Wind")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _windIdleSway;

    [Token(Token = "0x40012AB")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _windWaveSway;

    [Token(Token = "0x40012AC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private bool _windWavesOn;

    [Token(Token = "0x40012AD")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _windWaveTint;

    [Token(Token = "0x40012AE")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Color _windWaveTintColor;

    [Token(Token = "0x17000757")]
    public Texture2D Albedo
    {
        [Token(Token = "0x60012EA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060012EA nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x17000758")]
    public Texture2D NormalMap
    {
        [Token(Token = "0x60012EB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060012EB nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._normalMap;
        }
    }

    [Token(Token = "0x17000759")]
    public Color HealthyColor
    {
        [Token(Token = "0x60012EC")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012EC token=0x60012EC RVA=0xF21D40"); }
    }

    [Token(Token = "0x1700075A")]
    public Color DryColor
    {
        [Token(Token = "0x60012ED")]
        [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012ED token=0x60012ED RVA=0x1254FC0"); }
    }

    [Token(Token = "0x1700075B")]
    public float Cutoff
    {
        [Token(Token = "0x60012EE")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x060012EE nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cutoff;
        }
    }

    [Token(Token = "0x1700075C")]
    public float NoiseSpread
    {
        [Token(Token = "0x60012EF")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x060012EF nativeRVA=0xBE6B20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseSpread;
        }
    }

    [Token(Token = "0x1700075D")]
    public float AmbientOcclusion
    {
        [Token(Token = "0x60012F0")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x060012F0 nativeRVA=0xBE6AA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientOcclusion;
        }
    }

    [Token(Token = "0x1700075E")]
    public override bool CanMove
    {
        [Token(Token = "0x60012F1")]
        [Address(RVA = "0xD004F0", Offset = "0xCFEEF0", VA = "0x180D004F0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060012F1 nativeRVA=0xD004F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._canMove;
        }
    }

    [Token(Token = "0x1700075F")]
    public float WindIdleSway
    {
        [Token(Token = "0x60012F2")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x060012F2 nativeRVA=0xBE6AB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._windIdleSway;
        }
    }

    [Token(Token = "0x17000760")]
    public float WindWaveSway
    {
        [Token(Token = "0x60012F3")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x060012F3 nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._windWaveSway;
        }
    }

    [Token(Token = "0x17000761")]
    public bool WindWavesOn
    {
        [Token(Token = "0x60012F4")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        get
        {
            // Reimplemented token=0x060012F4 nativeRVA=0x1194870.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._windWavesOn;
        }
    }

    [Token(Token = "0x17000762")]
    public float WindWaveTint
    {
        [Token(Token = "0x60012F5")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x060012F5 nativeRVA=0xBE6AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._windWaveTint;
        }
    }

    [Token(Token = "0x17000763")]
    public Color WindWaveTintColor
    {
        [Token(Token = "0x60012F6")]
        [Address(RVA = "0x2057BE0", Offset = "0x20565E0", VA = "0x182057BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F6 token=0x60012F6 RVA=0x2057BE0"); }
    }

    [Token(Token = "0x17000764")]
    public override Color TerrainHealthyColor
    {
        [Token(Token = "0x60012F7")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F7 token=0x60012F7 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000765")]
    public override Color TerrainDryColor
    {
        [Token(Token = "0x60012F8")]
        [Address(RVA = "0x1254FC0", Offset = "0x12539C0", VA = "0x181254FC0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012F8 token=0x60012F8 RVA=0x1254FC0"); }
    }

    [Token(Token = "0x17000766")]
    public override Texture2D TerrainTexture
    {
        [Token(Token = "0x60012F9")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "7")]
        get
        {
            // Reimplemented token=0x060012F9 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x17000767")]
    private Texture2D RenderStackStructure_002EDetailsStructure_002EIDetailBillboardPrototype_002EBillboardTexture
    {
        [Token(Token = "0x60012FA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "9")]
        get
        {
            // Reimplemented token=0x060012FA nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x17000768")]
    private Color RenderStackStructure_002EDetailsStructure_002EIDetailBillboardPrototype_002EBillboardTint
    {
        [Token(Token = "0x60012FB")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FB token=0x60012FB RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000769")]
    private float RenderStackStructure_002EDetailsStructure_002EIDetailBillboardPrototype_002EBillboardCutoff
    {
        [Token(Token = "0x60012FC")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40", Slot = "11")]
        get
        {
            // Reimplemented token=0x060012FC nativeRVA=0x927B40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cutoff;
        }
    }

    [Token(Token = "0x60012FD")]
    [Address(RVA = "0x4B7CC90", Offset = "0x4B7B690", VA = "0x184B7CC90", Slot = "8")]
    protected override void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FD token=0x60012FD RVA=0x4B7CC90");
    }

    [Token(Token = "0x60012FE")]
    [Address(RVA = "0x4B7CCD0", Offset = "0x4B7B6D0", VA = "0x184B7CCD0")]
    public DetailFoliagePrototype()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060012FE token=0x60012FE RVA=0x4B7CCD0");
    }
}
