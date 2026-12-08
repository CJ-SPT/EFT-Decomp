// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace MaskAndShadowStructure;

[Token(Token = "0x2000017")]
[CreateAssetMenu(menuName = "RenderStack/Features/Mask And Shadow")]
public class MaskAndShadowProfile : FeatureProfile<MaskAndShadow>
{
    [Token(Token = "0x4000090")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _beforeImageEffectsOpaque;

    [Token(Token = "0x4000091")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _beforeGBuffer;

    [Token(Token = "0x4000092")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000093")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [CanBeNull]
    private Texture2D _mask;

    [Token(Token = "0x4000094")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector2 _shadowShift;

    [Token(Token = "0x4000095")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private int _shadowBlurIterations;

    [Token(Token = "0x4000096")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _shadowBlurStrength;

    [Token(Token = "0x4000097")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _shadowStrength;

    [Token(Token = "0x17000019")]
    public InjectionPoint BeforeImageEffectsOpaque
    {
        [Token(Token = "0x6000055")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000055 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beforeImageEffectsOpaque;
        }
    }

    [Token(Token = "0x1700001A")]
    public InjectionPoint BeforeGBuffer
    {
        [Token(Token = "0x6000056")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000056 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beforeGBuffer;
        }
    }

    [Token(Token = "0x1700001B")]
    public Shader Shader
    {
        [Token(Token = "0x6000057")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000057 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700001C")]
    public Texture2D Mask
    {
        [Token(Token = "0x6000058")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000058 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._mask;
        }
    }

    [Token(Token = "0x1700001D")]
    public Vector2 ShadowShift
    {
        [Token(Token = "0x6000059")]
        [Address(RVA = "0xE83440", Offset = "0xE81E40", VA = "0x180E83440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0xE83440"); }
    }

    [Token(Token = "0x1700001E")]
    public int ShadowBlurIterations
    {
        [Token(Token = "0x600005A")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x0600005A nativeRVA=0xBE6A50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowBlurIterations;
        }
    }

    [Token(Token = "0x1700001F")]
    public float ShadowBlurStrength
    {
        [Token(Token = "0x600005B")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get
        {
            // Reimplemented token=0x0600005B nativeRVA=0xE486D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowBlurStrength;
        }
    }

    [Token(Token = "0x17000020")]
    public float ShadowStrength
    {
        [Token(Token = "0x600005C")]
        [Address(RVA = "0x8613C0", Offset = "0x85FDC0", VA = "0x1808613C0")]
        get
        {
            // Reimplemented token=0x0600005C nativeRVA=0x8613C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shadowStrength;
        }
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x49F6120", Offset = "0x49F4B20", VA = "0x1849F6120", Slot = "5")]
    protected override MaskAndShadow CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x49F6120");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x49F61B0", Offset = "0x49F4BB0", VA = "0x1849F61B0")]
    public MaskAndShadowProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x49F61B0");
    }
}
