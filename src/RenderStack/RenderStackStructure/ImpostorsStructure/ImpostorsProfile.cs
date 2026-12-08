// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.ImpostorsStructure;

[Token(Token = "0x20001D3")]
[CreateAssetMenu(menuName = "RenderStack/Features/Impostors")]
public sealed class ImpostorsProfile : FeatureProfile<Impostors>
{
    [Token(Token = "0x4000DF6")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _drawPoint;

    [Token(Token = "0x4000DF7")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000DF8")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ImpostorsResourcesAsset _resources;

    [Token(Token = "0x4000DF9")]
    [FieldOffset(Offset = "0x38")]
    [Header("Rendering")]
    [SerializeField]
    [Range(1f, 32f)]
    private float _minPixelSize;

    [Token(Token = "0x4000DFA")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _crossFade;

    [Token(Token = "0x4000DFB")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Range(0f, 256f)]
    private float _singleFrameSize;

    [Token(Token = "0x4000DFC")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private bool _parallax;

    [Token(Token = "0x4000DFD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Range(-2f, 2f)]
    [Tooltip("Atlas mip offset for color and normals. Lower is sharper, higher shimmers less.")]
    private float _mipBias;

    [Token(Token = "0x4000DFE")]
    [FieldOffset(Offset = "0x4C")]
    [Header("Shadows")]
    [SerializeField]
    [Min(0f)]
    [Tooltip("Pushes impostor shadow casters away from the sun, in meters.")]
    private float _shadowBias;

    [Token(Token = "0x4000DFF")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 1f)]
    [Tooltip("Random depth spread of cascade shadow casters, as a share of impostor depth. 0 uses baked depth only.")]
    private float _shadowDepthJitter;

    [Token(Token = "0x1700057A")]
    public InjectionPoint DrawPoint
    {
        [Token(Token = "0x6000D0F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000D0F nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawPoint;
        }
    }

    [Token(Token = "0x1700057B")]
    public Shader Shader
    {
        [Token(Token = "0x6000D10")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000D10 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700057C")]
    public ImpostorsResourcesAsset Resources
    {
        [Token(Token = "0x6000D11")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000D11 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._resources;
        }
    }

    [Token(Token = "0x1700057D")]
    public float MinPixelSize
    {
        [Token(Token = "0x6000D12")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x06000D12 nativeRVA=0x715F00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._minPixelSize;
        }
    }

    [Token(Token = "0x1700057E")]
    public float CrossFade
    {
        [Token(Token = "0x6000D13")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x06000D13 nativeRVA=0x715F20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._crossFade;
        }
    }

    [Token(Token = "0x1700057F")]
    public float SingleFrameSize
    {
        [Token(Token = "0x6000D14")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06000D14 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._singleFrameSize;
        }
    }

    [Token(Token = "0x17000580")]
    public bool Parallax
    {
        [Token(Token = "0x6000D15")]
        [Address(RVA = "0x8A8D90", Offset = "0x8A7790", VA = "0x1808A8D90")]
        get
        {
            // Reimplemented token=0x06000D15 nativeRVA=0x8A8D90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._parallax;
        }
    }

    [Token(Token = "0x17000581")]
    public float MipBias
    {
        [Token(Token = "0x6000D16")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get
        {
            // Reimplemented token=0x06000D16 nativeRVA=0xCCD1F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mipBias;
        }
    }

    [Token(Token = "0x17000582")]
    public float ShadowBias
    {
        [Token(Token = "0x6000D17")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x06000D17 nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowBias;
        }
    }

    [Token(Token = "0x17000583")]
    public float ShadowDepthJitter
    {
        [Token(Token = "0x6000D18")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x06000D18 nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowDepthJitter;
        }
    }

    [Token(Token = "0x6000D19")]
    [Address(RVA = "0x4B2A320", Offset = "0x4B28D20", VA = "0x184B2A320", Slot = "5")]
    protected override Impostors CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D19 token=0x6000D19 RVA=0x4B2A320");
    }

    [Token(Token = "0x6000D1A")]
    [Address(RVA = "0x4B2A660", Offset = "0x4B29060", VA = "0x184B2A660")]
    public ImpostorsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D1A token=0x6000D1A RVA=0x4B2A660");
    }
}
