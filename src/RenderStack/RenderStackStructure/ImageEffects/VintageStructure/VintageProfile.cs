// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VintageStructure;

[Token(Token = "0x200002C")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Vintage")]
public class VintageProfile : ImageEffectProfile<Vintage>
{
    [Token(Token = "0x40000FE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40000FF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture2D _lookupTexture;

    [Token(Token = "0x4000100")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _amount;

    [Token(Token = "0x1700005F")]
    public Shader Shader
    {
        [Token(Token = "0x60000ED")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060000ED nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000060")]
    public Texture2D LookupTexture
    {
        [Token(Token = "0x60000EE")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060000EE nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lookupTexture;
        }
    }

    [Token(Token = "0x17000061")]
    public float Amount
    {
        [Token(Token = "0x60000EF")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x060000EF nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._amount;
        }
    }

    [Token(Token = "0x60000F0")]
    [Address(RVA = "0x49FE280", Offset = "0x49FCC80", VA = "0x1849FE280", Slot = "6")]
    protected override Vintage CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060000F0; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        return new Vintage(context, this);
    }

    [Token(Token = "0x60000F1")]
    [Address(RVA = "0x49FE2F0", Offset = "0x49FCCF0", VA = "0x1849FE2F0")]
    public VintageProfile()
    {
        // Reimplemented token=0x060000F1; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
    }
}
