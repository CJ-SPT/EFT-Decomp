// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.FSR3;

[Token(Token = "0x2000383")]
public class Fsr3CommonSettings : ScriptableObject
{
    [Token(Token = "0x4001788")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x4001789")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Copy of the camera target before forward alpha (opaque only) for the auto-reactive mask")]
    [SerializeField]
    private InjectionPoint _beforeAlphaInjectionPoint;

    [Token(Token = "0x400178A")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Copy of the camera target after forward alpha for the auto-reactive mask")]
    [SerializeField]
    private InjectionPoint _afterAlphaInjectionPoint;

    [Token(Token = "0x400178B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ComputeShader _autogenReactiveShader;

    [Token(Token = "0x400178C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ComputeShader _tcrAutogenShader;

    [Token(Token = "0x400178D")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ComputeShader _computeLuminancePyramidShader;

    [Token(Token = "0x400178E")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private ComputeShader _reconstructPreviousDepthShader;

    [Token(Token = "0x400178F")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private ComputeShader _depthClipShader;

    [Token(Token = "0x4001790")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private ComputeShader _lockShader;

    [Token(Token = "0x4001791")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private ComputeShader _accumulateShader;

    [Token(Token = "0x4001792")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private ComputeShader _rcaS2Shader;

    [Token(Token = "0x4001793")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Material _copyDlssResources;

    [Token(Token = "0x170008A0")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600179C")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600179C nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170008A1")]
    public InjectionPoint BeforeAlphaInjectionPoint
    {
        [Token(Token = "0x600179D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600179D nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beforeAlphaInjectionPoint;
        }
    }

    [Token(Token = "0x170008A2")]
    public InjectionPoint AfterAlphaInjectionPoint
    {
        [Token(Token = "0x600179E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600179E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._afterAlphaInjectionPoint;
        }
    }

    [Token(Token = "0x170008A3")]
    public ComputeShader AutogenReactiveShader
    {
        [Token(Token = "0x600179F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600179F nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._autogenReactiveShader;
        }
    }

    [Token(Token = "0x170008A4")]
    public ComputeShader TcrAutogenShader
    {
        [Token(Token = "0x60017A0")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060017A0 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tcrAutogenShader;
        }
    }

    [Token(Token = "0x170008A5")]
    public ComputeShader ComputeLuminancePyramidShader
    {
        [Token(Token = "0x60017A1")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060017A1 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._computeLuminancePyramidShader;
        }
    }

    [Token(Token = "0x170008A6")]
    public ComputeShader ReconstructPreviousDepthShader
    {
        [Token(Token = "0x60017A2")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060017A2 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._reconstructPreviousDepthShader;
        }
    }

    [Token(Token = "0x170008A7")]
    public ComputeShader DepthClipShader
    {
        [Token(Token = "0x60017A3")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x060017A3 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthClipShader;
        }
    }

    [Token(Token = "0x170008A8")]
    public ComputeShader LockShader
    {
        [Token(Token = "0x60017A4")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060017A4 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lockShader;
        }
    }

    [Token(Token = "0x170008A9")]
    public ComputeShader AccumulateShader
    {
        [Token(Token = "0x60017A5")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060017A5 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._accumulateShader;
        }
    }

    [Token(Token = "0x170008AA")]
    public ComputeShader RcaS2Shader
    {
        [Token(Token = "0x60017A6")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x060017A6 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rcaS2Shader;
        }
    }

    [Token(Token = "0x170008AB")]
    public Material CopyDlssResources
    {
        [Token(Token = "0x60017A7")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x060017A7 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._copyDlssResources;
        }
    }

    [Token(Token = "0x60017A8")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public Fsr3CommonSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A8 token=0x60017A8 RVA=0x9624C0");
    }
}
