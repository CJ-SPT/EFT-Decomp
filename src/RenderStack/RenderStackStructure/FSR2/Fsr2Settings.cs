// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.FSR2;

[Token(Token = "0x2000387")]
[CreateAssetMenu(menuName = "RenderStack/Upscalers/Fsr2 Settings")]
public class Fsr2Settings : UpscalerSettings
{
    [Token(Token = "0x40017DA")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private FsrCommon2Settings _common2Settings;

    [Token(Token = "0x40017DB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _jitterSpread;

    [Token(Token = "0x40017DC")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _scaleFactor;

    [Token(Token = "0x170008BE")]
    public ComputeShader AutogenReactiveShader
    {
        [Token(Token = "0x60017CE")]
        [Address(RVA = "0x177A3B0", Offset = "0x1778DB0", VA = "0x18177A3B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CE token=0x60017CE RVA=0x177A3B0"); }
    }

    [Token(Token = "0x170008BF")]
    public ComputeShader TcrAutogenShader
    {
        [Token(Token = "0x60017CF")]
        [Address(RVA = "0x4A672E0", Offset = "0x4A65CE0", VA = "0x184A672E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CF token=0x60017CF RVA=0x4A672E0"); }
    }

    [Token(Token = "0x170008C0")]
    public ComputeShader ComputeLuminancePyramidShader
    {
        [Token(Token = "0x60017D0")]
        [Address(RVA = "0x4A67300", Offset = "0x4A65D00", VA = "0x184A67300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D0 token=0x60017D0 RVA=0x4A67300"); }
    }

    [Token(Token = "0x170008C1")]
    public ComputeShader ReconstructPreviousDepthShader
    {
        [Token(Token = "0x60017D1")]
        [Address(RVA = "0x4A67320", Offset = "0x4A65D20", VA = "0x184A67320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D1 token=0x60017D1 RVA=0x4A67320"); }
    }

    [Token(Token = "0x170008C2")]
    public ComputeShader DepthClipShader
    {
        [Token(Token = "0x60017D2")]
        [Address(RVA = "0x4A67340", Offset = "0x4A65D40", VA = "0x184A67340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D2 token=0x60017D2 RVA=0x4A67340"); }
    }

    [Token(Token = "0x170008C3")]
    public ComputeShader LockShader
    {
        [Token(Token = "0x60017D3")]
        [Address(RVA = "0x4A67360", Offset = "0x4A65D60", VA = "0x184A67360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D3 token=0x60017D3 RVA=0x4A67360"); }
    }

    [Token(Token = "0x170008C4")]
    public ComputeShader AccumulateShader
    {
        [Token(Token = "0x60017D4")]
        [Address(RVA = "0x4A67380", Offset = "0x4A65D80", VA = "0x184A67380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D4 token=0x60017D4 RVA=0x4A67380"); }
    }

    [Token(Token = "0x170008C5")]
    public ComputeShader RcaS2Shader
    {
        [Token(Token = "0x60017D5")]
        [Address(RVA = "0x4A673A0", Offset = "0x4A65DA0", VA = "0x184A673A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D5 token=0x60017D5 RVA=0x4A673A0"); }
    }

    [Token(Token = "0x170008C6")]
    public Material CopyDlssResources
    {
        [Token(Token = "0x60017D6")]
        [Address(RVA = "0x15F3A40", Offset = "0x15F2440", VA = "0x1815F3A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D6 token=0x60017D6 RVA=0x15F3A40"); }
    }

    [Token(Token = "0x170008C7")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60017D7")]
        [Address(RVA = "0xE33790", Offset = "0xE32190", VA = "0x180E33790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D7 token=0x60017D7 RVA=0xE33790"); }
    }

    [Token(Token = "0x170008C8")]
    public InjectionPoint BeforeAlphaInjectionPoint
    {
        [Token(Token = "0x60017D8")]
        [Address(RVA = "0x1D66080", Offset = "0x1D64A80", VA = "0x181D66080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D8 token=0x60017D8 RVA=0x1D66080"); }
    }

    [Token(Token = "0x170008C9")]
    public InjectionPoint AfterAlphaInjectionPoint
    {
        [Token(Token = "0x60017D9")]
        [Address(RVA = "0xDA7E60", Offset = "0xDA6860", VA = "0x180DA7E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017D9 token=0x60017D9 RVA=0xDA7E60"); }
    }

    [Token(Token = "0x170008CA")]
    public float JitterSpread
    {
        [Token(Token = "0x60017DA")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x060017DA nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._jitterSpread;
        }
    }

    [Token(Token = "0x170008CB")]
    public float ScaleFactor
    {
        [Token(Token = "0x60017DB")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x060017DB nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scaleFactor;
        }
    }

    [Token(Token = "0x60017DC")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
    public override bool IsSupported()
    {
        // Reimplemented token=0x060017DC nativeRVA=0x746A10.
        // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x60017DD")]
    [Address(RVA = "0x4A6E200", Offset = "0x4A6CC00", VA = "0x184A6E200", Slot = "5")]
    public override IUpscaler Create(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DD token=0x60017DD RVA=0x4A6E200");
    }

    [Token(Token = "0x60017DE")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public Fsr2Settings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017DE token=0x60017DE RVA=0x9624C0");
    }
}
