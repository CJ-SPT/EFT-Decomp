// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.
// Evidence: evidence/renderstack-resampling-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.SuperSampling;

[Token(Token = "0x2000380")]
[CreateAssetMenu(menuName = "RenderStack/Upscalers/SuperSampling")]
public class SuperSamplingSettings : UpscalerSettings
{
    [Token(Token = "0x4001741")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ESuperSamplingMode _superSamplingMode;

    [Token(Token = "0x4001742")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Shader _bicubicSamplingShader;

    [Token(Token = "0x4001743")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x17000899")]
    public ESuperSamplingMode SuperSamplingMode
    {
        [Token(Token = "0x600177A")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x0600177A nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._superSamplingMode;
        }
    }

    [Token(Token = "0x1700089A")]
    public Shader BicubicSamplingShader
    {
        [Token(Token = "0x600177B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600177B nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._bicubicSamplingShader;
        }
    }

    [Token(Token = "0x1700089B")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600177C")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600177C nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x600177D")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
    public override bool IsSupported()
    {
        // Reimplemented token=0x0600177D nativeRVA=0x746A10.
        // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x600177E")]
    [Address(RVA = "0x4A5FBC0", Offset = "0x4A5E5C0", VA = "0x184A5FBC0", Slot = "5")]
    public override IUpscaler Create(FeatureContext context)
    {
        // Reimplemented token=0x0600177E; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        return new SuperSamplingUpscaler(this, context);
    }

    [Token(Token = "0x600177F")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public SuperSamplingSettings()
    {
        // Reimplemented token=0x0600177F; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
    }
}
