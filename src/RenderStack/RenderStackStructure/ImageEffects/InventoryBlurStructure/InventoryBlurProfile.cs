// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.InventoryBlurStructure;

[Token(Token = "0x200006E")]
[CreateAssetMenu(menuName = "RenderStack/Image Effects/Inventory Blur")]
public class InventoryBlurProfile : ImageEffectProfile<InventoryBlur>
{
    [Token(Token = "0x200006F")]
    public enum Dimensions
    {
        [Token(Token = "0x400034A")]
        _128 = 0x80,

        [Token(Token = "0x400034B")]
        _256 = 0x100,

        [Token(Token = "0x400034C")]
        _512 = 0x200,

        [Token(Token = "0x400034D")]
        _1024 = 0x400,

        [Token(Token = "0x400034E")]
        _2048 = 0x800,
    }

    [Token(Token = "0x4000345")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _material;

    [Token(Token = "0x4000346")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Dimensions _upsampleTexDimension = Dimensions._512;

    [Token(Token = "0x4000347")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Dimensions _downsampleTexDimension = Dimensions._256;

    [Token(Token = "0x4000348")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Range(1f, 8f)]
    private int _blurCount = 4;

    [Token(Token = "0x1700012D")]
    public Material Material
    {
        [Token(Token = "0x60002D4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060002D4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x1700012E")]
    public Dimensions UpsampleTexDimension
    {
        [Token(Token = "0x60002D5")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x060002D5 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._upsampleTexDimension;
        }
    }

    [Token(Token = "0x1700012F")]
    public Dimensions DownsampleTexDimension
    {
        [Token(Token = "0x60002D6")]
        [Address(RVA = "0x70EAD0", Offset = "0x70D4D0", VA = "0x18070EAD0")]
        get
        {
            // Reimplemented token=0x060002D6 nativeRVA=0x70EAD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsampleTexDimension;
        }
    }

    [Token(Token = "0x17000130")]
    public int BlurCount
    {
        [Token(Token = "0x60002D7")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x060002D7 nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurCount;
        }
    }

    [Token(Token = "0x60002D8")]
    [Address(RVA = "0x4A19510", Offset = "0x4A17F10", VA = "0x184A19510", Slot = "6")]
    protected override InventoryBlur CreateInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060002D8; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        return new InventoryBlur(this);
    }

    [Token(Token = "0x60002D9")]
    [Address(RVA = "0x4A195C0", Offset = "0x4A17FC0", VA = "0x184A195C0")]
    public InventoryBlurProfile()
    {
        // Reimplemented token=0x060002D9; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
    }
}
