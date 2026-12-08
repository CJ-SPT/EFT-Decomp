// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.AmbientLightStructure;

[Token(Token = "0x200036F")]
[CreateAssetMenu(menuName = "RenderStack/Features/AmbientLight")]
public class AmbientLightProfile : FeatureProfile<AmbientLight>
{
    [Token(Token = "0x40016FC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x40016FD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x40016FE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _ambientBlur;

    [Token(Token = "0x40016FF")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _reflectionIntensity;

    [Token(Token = "0x4001700")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private AnimationCurve _reflectionWettingCurve;

    [Token(Token = "0x4001701")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _reflectionBottomShade;

    [Token(Token = "0x1700087E")]
    public float AmbientBlur
    {
        [Token(Token = "0x600172F")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        get
        {
            // Reimplemented token=0x0600172F nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._ambientBlur;
        }
    }

    [Token(Token = "0x1700087F")]
    public Shader Shader
    {
        [Token(Token = "0x6001730")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001730 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x17000880")]
    public float ReflectionIntensity
    {
        [Token(Token = "0x6001731")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        get
        {
            // Reimplemented token=0x06001731 nativeRVA=0xCE5970.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._reflectionIntensity;
        }
    }

    [Token(Token = "0x17000881")]
    public AnimationCurve ReflectionWettingCurve
    {
        [Token(Token = "0x6001732")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06001732 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._reflectionWettingCurve;
        }
    }

    [Token(Token = "0x17000882")]
    public float ReflectionBottomShade
    {
        [Token(Token = "0x6001733")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06001733 nativeRVA=0x715F40.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._reflectionBottomShade;
        }
    }

    [Token(Token = "0x17000883")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x6001734")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06001734 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x6001735")]
    [Address(RVA = "0x4A5BFE0", Offset = "0x4A5A9E0", VA = "0x184A5BFE0", Slot = "5")]
    protected override AmbientLight CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001735 token=0x6001735 RVA=0x4A5BFE0");
    }

    [Token(Token = "0x6001736")]
    [Address(RVA = "0x4A5C080", Offset = "0x4A5AA80", VA = "0x184A5C080")]
    public AmbientLightProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001736 token=0x6001736 RVA=0x4A5C080");
    }
}
