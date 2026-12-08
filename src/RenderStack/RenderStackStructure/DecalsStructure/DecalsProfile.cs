// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Core.Collections;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.DecalsStructure;

[Token(Token = "0x2000322")]
[CreateAssetMenu(menuName = "RenderStack/Features/Decals")]
public class DecalsProfile : FeatureProfile<Decals>
{
    [Token(Token = "0x40014FE")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _staticDecalsPoint;

    [Token(Token = "0x40014FF")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Min(0f)]
    private float _minPixelSize;

    [Token(Token = "0x4001500")]
    [FieldOffset(Offset = "0x2C")]
    [Header("Texture Array Sampler")]
    [SerializeField]
    private FilterMode _filter;

    [Token(Token = "0x4001501")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private TextureWrapMode _wrap;

    [Token(Token = "0x4001502")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    [Range(0f, 16f)]
    private int _anisoLevel;

    [Token(Token = "0x4001503")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _mipMapBias;

    [Token(Token = "0x170007EC")]
    public InjectionPoint StaticDecalsPoint
    {
        [Token(Token = "0x6001505")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001505 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._staticDecalsPoint;
        }
    }

    [Token(Token = "0x170007ED")]
    public float MinPixelSize
    {
        [Token(Token = "0x6001506")]
        [Address(RVA = "0x4A34350", Offset = "0x4A32D50", VA = "0x184A34350")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001506 token=0x6001506 RVA=0x4A34350"); }
    }

    [Token(Token = "0x170007EE")]
    internal TextureSamplerState SamplerState
    {
        [Token(Token = "0x6001507")]
        [Address(RVA = "0x4A34360", Offset = "0x4A32D60", VA = "0x184A34360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001507 token=0x6001507 RVA=0x4A34360"); }
    }

    [Token(Token = "0x6001508")]
    [Address(RVA = "0x4A343B0", Offset = "0x4A32DB0", VA = "0x184A343B0", Slot = "5")]
    protected override Decals CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001508 token=0x6001508 RVA=0x4A343B0");
    }

    [Token(Token = "0x6001509")]
    [Address(RVA = "0x4A34410", Offset = "0x4A32E10", VA = "0x184A34410")]
    public DecalsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001509 token=0x6001509 RVA=0x4A34410");
    }
}
