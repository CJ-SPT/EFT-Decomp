// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.UnditheringStructure;

[Token(Token = "0x200012B")]
[CreateAssetMenu(menuName = "RenderStack/Features/Undithering")]
public class UnditheringProfile : FeatureProfile<Undithering>
{
    [Token(Token = "0x400094E")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x400094F")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x4000950")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _distortion;

    [Token(Token = "0x1700036C")]
    public Shader Shader
    {
        [Token(Token = "0x600081C")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600081C nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x1700036D")]
    public bool Distortion
    {
        [Token(Token = "0x600081D")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x0600081D nativeRVA=0x70EAC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._distortion;
        }
    }

    [Token(Token = "0x1700036E")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600081E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600081E nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x600081F")]
    [Address(RVA = "0x4ADCE30", Offset = "0x4ADB830", VA = "0x184ADCE30", Slot = "5")]
    protected override Undithering CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600081F token=0x600081F RVA=0x4ADCE30");
    }

    [Token(Token = "0x6000820")]
    [Address(RVA = "0x4ADCEC0", Offset = "0x4ADB8C0", VA = "0x184ADCEC0")]
    public UnditheringProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000820 token=0x6000820 RVA=0x4ADCEC0");
    }
}
