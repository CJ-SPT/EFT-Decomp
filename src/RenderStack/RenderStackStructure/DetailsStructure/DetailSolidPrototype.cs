// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002D7")]
[CreateAssetMenu(menuName = "RenderStack/Details/Solid Prototype")]
public sealed class DetailSolidPrototype : DetailPrototypeAsset, IDetailBillboardPrototype
{
    [Token(Token = "0x40012B9")]
    [FieldOffset(Offset = "0x28")]
    [Header("Surface")]
    [SerializeField]
    private Texture2D _albedo;

    [Token(Token = "0x40012BA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture2D _normalMap;

    [Token(Token = "0x40012BB")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Color _tint;

    [Token(Token = "0x40012BC")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _cutoff;

    [Token(Token = "0x40012BD")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _smoothness;

    [Token(Token = "0x40012BE")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _metallic;

    [Token(Token = "0x17000770")]
    public Texture2D Albedo
    {
        [Token(Token = "0x6001310")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001310 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x17000771")]
    public Texture2D NormalMap
    {
        [Token(Token = "0x6001311")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06001311 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._normalMap;
        }
    }

    [Token(Token = "0x17000772")]
    public Color Tint
    {
        [Token(Token = "0x6001312")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001312 token=0x6001312 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000773")]
    public float Cutoff
    {
        [Token(Token = "0x6001313")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06001313 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cutoff;
        }
    }

    [Token(Token = "0x17000774")]
    public float Smoothness
    {
        [Token(Token = "0x6001314")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06001314 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._smoothness;
        }
    }

    [Token(Token = "0x17000775")]
    public float Metallic
    {
        [Token(Token = "0x6001315")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06001315 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._metallic;
        }
    }

    [Token(Token = "0x17000776")]
    public override Color TerrainHealthyColor
    {
        [Token(Token = "0x6001316")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001316 token=0x6001316 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000777")]
    public override Color TerrainDryColor
    {
        [Token(Token = "0x6001317")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001317 token=0x6001317 RVA=0xF21D40"); }
    }

    [Token(Token = "0x17000778")]
    public override Texture2D TerrainTexture
    {
        [Token(Token = "0x6001318")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "7")]
        get
        {
            // Reimplemented token=0x06001318 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x17000779")]
    private Texture2D RenderStackStructure_002EDetailsStructure_002EIDetailBillboardPrototype_002EBillboardTexture
    {
        [Token(Token = "0x6001319")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "9")]
        get
        {
            // Reimplemented token=0x06001319 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._albedo;
        }
    }

    [Token(Token = "0x1700077A")]
    private Color RenderStackStructure_002EDetailsStructure_002EIDetailBillboardPrototype_002EBillboardTint
    {
        [Token(Token = "0x600131A")]
        [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600131A token=0x600131A RVA=0xF21D40"); }
    }

    [Token(Token = "0x1700077B")]
    private float RenderStackStructure_002EDetailsStructure_002EIDetailBillboardPrototype_002EBillboardCutoff
    {
        [Token(Token = "0x600131B")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0", Slot = "11")]
        get
        {
            // Reimplemented token=0x0600131B nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._cutoff;
        }
    }

    [Token(Token = "0x600131C")]
    [Address(RVA = "0x4B7D500", Offset = "0x4B7BF00", VA = "0x184B7D500", Slot = "8")]
    protected override void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600131C token=0x600131C RVA=0x4B7D500");
    }

    [Token(Token = "0x600131D")]
    [Address(RVA = "0x4B7D560", Offset = "0x4B7BF60", VA = "0x184B7D560")]
    public DetailSolidPrototype()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600131D token=0x600131D RVA=0x4B7D560");
    }
}
