// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-tone-mapping-recovery.json; evidence/renderstack-tone-mapping-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TonemappingStructure;

[Token(Token = "0x200004B")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Tonemapping")]
public class TonemappingProfile : ImageEffectProfile<Tonemapping>
{
    [Token(Token = "0x4000204")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000205")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TonemapType _tonemapType;

    [Token(Token = "0x4000206")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Vector3 _values = new Vector3(-1f, 2.72f, 0.15f);

    [Token(Token = "0x4000207")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector3 _secondaryToneValues = new Vector3(0.59f, 0.14f, 0.14f);

    [Token(Token = "0x4000208")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private Vector4 _shadowToneValues = new Vector4(0.201f, 0.7f, 2f, 0.5f);

    [Token(Token = "0x1700009E")]
    public Shader Shader
    {
        [Token(Token = "0x6000195")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000195 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700009F")]
    public TonemapType TonemapType
    {
        [Token(Token = "0x6000196")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x06000196 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tonemapType;
        }
    }

    [Token(Token = "0x170000A0")]
    public Vector3 Values
    {
        [Token(Token = "0x6000197")]
        [Address(RVA = "0xDC7250", Offset = "0xDC5C50", VA = "0x180DC7250")]
        get
        {
            // Reimplemented token=0x06000197; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            return _values;
        }
    }

    [Token(Token = "0x170000A1")]
    public Vector3 SecondaryToneValues
    {
        [Token(Token = "0x6000198")]
        [Address(RVA = "0x1B05210", Offset = "0x1B03C10", VA = "0x181B05210")]
        get
        {
            // Reimplemented token=0x06000198; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            return _secondaryToneValues;
        }
    }

    [Token(Token = "0x170000A2")]
    public Vector4 ShadowToneValues
    {
        [Token(Token = "0x6000199")]
        [Address(RVA = "0x1F5DD90", Offset = "0x1F5C790", VA = "0x181F5DD90")]
        get
        {
            // Reimplemented token=0x06000199; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            return _shadowToneValues;
        }
    }

    [Token(Token = "0x600019A")]
    [Address(RVA = "0x4A0B520", Offset = "0x4A09F20", VA = "0x184A0B520", Slot = "6")]
    protected override Tonemapping CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x0600019A; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        return new Tonemapping(context, this);
    }

    [Token(Token = "0x600019B")]
    [Address(RVA = "0x4A0B590", Offset = "0x4A09F90", VA = "0x184A0B590")]
    public TonemappingProfile()
    {
        // Reimplemented token=0x0600019B; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
    }
}
