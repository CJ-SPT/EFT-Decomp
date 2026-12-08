// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.ThermalVisionStructure.Controllers;
using UnityEngine;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x200012F")]
[CreateAssetMenu(menuName = "RenderStack/Features/Thermal Vision")]
public class ThermalVisionProfile : FeatureProfile<ThermalVision>
{
    [Token(Token = "0x400095A")]
    [FieldOffset(Offset = "0x20")]
    [Header("Shader State")]
    [SerializeField]
    private InjectionPoint _shaderStateBeforeGBuffer;

    [Token(Token = "0x400095B")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _shaderStateCleanup;

    [Token(Token = "0x400095C")]
    [FieldOffset(Offset = "0x30")]
    [Header("Thermal Vision")]
    [SerializeField]
    private InjectionPoint _drawThermalVision;

    [Token(Token = "0x400095D")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private InjectionPoint _drawThermalCopyGBuffer;

    [Token(Token = "0x400095E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Shader _shader;

    [Token(Token = "0x400095F")]
    [FieldOffset(Offset = "0x48")]
    [Header("Noise")]
    [SerializeField]
    [CanBeNull]
    private InjectionPoint _drawThermalNoise;

    [Token(Token = "0x4000960")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [CanBeNull]
    private CameraPurpose _noiseCameraPurpose;

    [Token(Token = "0x4000961")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private ThermalVisionUtilities _thermalVisionUtilities;

    [Token(Token = "0x4000962")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private StuckFPSUtilities _stuckFpsUtilities;

    [Token(Token = "0x4000963")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private MotionBlurUtilities _motionBlurUtilities;

    [Token(Token = "0x4000964")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GlitchUtilities _glitchUtilities;

    [Token(Token = "0x4000965")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private PixelationUtilities _pixelationUtilities;

    [Token(Token = "0x4000966")]
    [FieldOffset(Offset = "0x80")]
    [Space]
    [SerializeField]
    private float _chromaticAberrationThermalShift;

    [Token(Token = "0x4000967")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _unsharpRadiusBlur;

    [Token(Token = "0x4000968")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _unsharpBias;

    [Token(Token = "0x17000371")]
    public InjectionPoint ShaderStateBeforeGBuffer
    {
        [Token(Token = "0x600083D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600083D nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shaderStateBeforeGBuffer;
        }
    }

    [Token(Token = "0x17000372")]
    public InjectionPoint ShaderStateCleanup
    {
        [Token(Token = "0x600083E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600083E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shaderStateCleanup;
        }
    }

    [Token(Token = "0x17000373")]
    public InjectionPoint DrawThermalVision
    {
        [Token(Token = "0x600083F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600083F nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawThermalVision;
        }
    }

    [Token(Token = "0x17000374")]
    public InjectionPoint DrawThermalCopyGBuffer
    {
        [Token(Token = "0x6000840")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000840 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawThermalCopyGBuffer;
        }
    }

    [Token(Token = "0x17000375")]
    public InjectionPoint DrawThermalNoise
    {
        [Token(Token = "0x6000841")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000841 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._drawThermalNoise;
        }
    }

    [Token(Token = "0x17000376")]
    public CameraPurpose NoiseCameraPurpose
    {
        [Token(Token = "0x6000842")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000842 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._noiseCameraPurpose;
        }
    }

    [Token(Token = "0x17000377")]
    public ThermalVisionUtilities ThermalVisionUtilities
    {
        [Token(Token = "0x6000843")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x06000843 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._thermalVisionUtilities;
        }
    }

    [Token(Token = "0x17000378")]
    public StuckFPSUtilities StuckFpsUtilities
    {
        [Token(Token = "0x6000844")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x06000844 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._stuckFpsUtilities;
        }
    }

    [Token(Token = "0x17000379")]
    public MotionBlurUtilities MotionBlurUtilities
    {
        [Token(Token = "0x6000845")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06000845 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._motionBlurUtilities;
        }
    }

    [Token(Token = "0x1700037A")]
    public GlitchUtilities GlitchUtilities
    {
        [Token(Token = "0x6000846")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x06000846 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._glitchUtilities;
        }
    }

    [Token(Token = "0x1700037B")]
    public PixelationUtilities PixelationUtilities
    {
        [Token(Token = "0x6000847")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06000847 nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._pixelationUtilities;
        }
    }

    [Token(Token = "0x1700037C")]
    public float ChromaticAberrationThermalShift
    {
        [Token(Token = "0x6000848")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x06000848 nativeRVA=0xBE6B00.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._chromaticAberrationThermalShift;
        }
    }

    [Token(Token = "0x1700037D")]
    public float UnsharpRadiusBlur
    {
        [Token(Token = "0x6000849")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x06000849 nativeRVA=0x8612B0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._unsharpRadiusBlur;
        }
    }

    [Token(Token = "0x1700037E")]
    public float UnsharpBias
    {
        [Token(Token = "0x600084A")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get
        {
            // Reimplemented token=0x0600084A nativeRVA=0x8094C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._unsharpBias;
        }
    }

    [Token(Token = "0x1700037F")]
    public Shader Shader
    {
        [Token(Token = "0x600084B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600084B nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._shader;
        }
    }

    [Token(Token = "0x600084C")]
    [Address(RVA = "0x4ADDE30", Offset = "0x4ADC830", VA = "0x184ADDE30", Slot = "5")]
    protected override ThermalVision CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084C token=0x600084C RVA=0x4ADDE30");
    }

    [Token(Token = "0x600084D")]
    [Address(RVA = "0x4ADDEC0", Offset = "0x4ADC8C0", VA = "0x184ADDEC0")]
    public ThermalVisionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084D token=0x600084D RVA=0x4ADDEC0");
    }
}
