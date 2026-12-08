// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.FSR2;

[Token(Token = "0x2000389")]
public class FsrCommon2Settings : ScriptableObject
{
    [Token(Token = "0x40017E8")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private InjectionPoint _injectionPoint;

    [Token(Token = "0x40017E9")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Copy of the camera target before forward alpha (opaque only) for the auto-reactive mask")]
    [SerializeField]
    private InjectionPoint _beforeAlphaInjectionPoint;

    [Token(Token = "0x40017EA")]
    [FieldOffset(Offset = "0x28")]
    [Tooltip("Copy of the camera target after forward alpha for the auto-reactive mask")]
    [SerializeField]
    private InjectionPoint _afterAlphaInjectionPoint;

    [Token(Token = "0x40017EB")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ComputeShader _autogenReactiveShader;

    [Token(Token = "0x40017EC")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private ComputeShader _tcrAutogenShader;

    [Token(Token = "0x40017ED")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ComputeShader _computeLuminancePyramidShader;

    [Token(Token = "0x40017EE")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private ComputeShader _reconstructPreviousDepthShader;

    [Token(Token = "0x40017EF")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private ComputeShader _depthClipShader;

    [Token(Token = "0x40017F0")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private ComputeShader _lockShader;

    [Token(Token = "0x40017F1")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private ComputeShader _accumulateShader;

    [Token(Token = "0x40017F2")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private ComputeShader _rcaS2Shader;

    [Token(Token = "0x40017F3")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private Material _copyDlssResources;

    [Token(Token = "0x170008D0")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60017E9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060017E9 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._injectionPoint;
        }
    }

    [Token(Token = "0x170008D1")]
    public InjectionPoint BeforeAlphaInjectionPoint
    {
        [Token(Token = "0x60017EA")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060017EA nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._beforeAlphaInjectionPoint;
        }
    }

    [Token(Token = "0x170008D2")]
    public InjectionPoint AfterAlphaInjectionPoint
    {
        [Token(Token = "0x60017EB")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060017EB nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._afterAlphaInjectionPoint;
        }
    }

    [Token(Token = "0x170008D3")]
    public ComputeShader AutogenReactiveShader
    {
        [Token(Token = "0x60017EC")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060017EC nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._autogenReactiveShader;
        }
    }

    [Token(Token = "0x170008D4")]
    public ComputeShader TcrAutogenShader
    {
        [Token(Token = "0x60017ED")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060017ED nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._tcrAutogenShader;
        }
    }

    [Token(Token = "0x170008D5")]
    public ComputeShader ComputeLuminancePyramidShader
    {
        [Token(Token = "0x60017EE")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060017EE nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._computeLuminancePyramidShader;
        }
    }

    [Token(Token = "0x170008D6")]
    public ComputeShader ReconstructPreviousDepthShader
    {
        [Token(Token = "0x60017EF")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x060017EF nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._reconstructPreviousDepthShader;
        }
    }

    [Token(Token = "0x170008D7")]
    public ComputeShader DepthClipShader
    {
        [Token(Token = "0x60017F0")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x060017F0 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthClipShader;
        }
    }

    [Token(Token = "0x170008D8")]
    public ComputeShader LockShader
    {
        [Token(Token = "0x60017F1")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x060017F1 nativeRVA=0x722750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lockShader;
        }
    }

    [Token(Token = "0x170008D9")]
    public ComputeShader AccumulateShader
    {
        [Token(Token = "0x60017F2")]
        [Address(RVA = "0x7227C0", Offset = "0x7211C0", VA = "0x1807227C0")]
        get
        {
            // Reimplemented token=0x060017F2 nativeRVA=0x7227C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._accumulateShader;
        }
    }

    [Token(Token = "0x170008DA")]
    public ComputeShader RcaS2Shader
    {
        [Token(Token = "0x60017F3")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x060017F3 nativeRVA=0x722830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._rcaS2Shader;
        }
    }

    [Token(Token = "0x170008DB")]
    public Material CopyDlssResources
    {
        [Token(Token = "0x60017F4")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x060017F4 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._copyDlssResources;
        }
    }

    [Token(Token = "0x60017F5")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public FsrCommon2Settings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F5 token=0x60017F5 RVA=0x9624C0");
    }
}
