// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.FSR3;

[Token(Token = "0x2000384")]
[CreateAssetMenu(menuName = "RenderStack/Upscalers/Fsr3 Settings")]
public class Fsr3Settings : UpscalerSettings
{
    [Token(Token = "0x4001794")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Fsr3CommonSettings _commonSettings;

    [Token(Token = "0x4001795")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _jitterSpread;

    [Token(Token = "0x4001796")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _scaleFactor;

    [Token(Token = "0x170008AC")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x60017A9")]
        [Address(RVA = "0xE33790", Offset = "0xE32190", VA = "0x180E33790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017A9 token=0x60017A9 RVA=0xE33790"); }
    }

    [Token(Token = "0x170008AD")]
    public InjectionPoint BeforeAlphaInjectionPoint
    {
        [Token(Token = "0x60017AA")]
        [Address(RVA = "0x1D66080", Offset = "0x1D64A80", VA = "0x181D66080")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017AA token=0x60017AA RVA=0x1D66080"); }
    }

    [Token(Token = "0x170008AE")]
    public InjectionPoint AfterAlphaInjectionPoint
    {
        [Token(Token = "0x60017AB")]
        [Address(RVA = "0xDA7E60", Offset = "0xDA6860", VA = "0x180DA7E60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017AB token=0x60017AB RVA=0xDA7E60"); }
    }

    [Token(Token = "0x170008AF")]
    public ComputeShader AutogenReactiveShader
    {
        [Token(Token = "0x60017AC")]
        [Address(RVA = "0x177A3B0", Offset = "0x1778DB0", VA = "0x18177A3B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017AC token=0x60017AC RVA=0x177A3B0"); }
    }

    [Token(Token = "0x170008B0")]
    public ComputeShader TcrAutogenShader
    {
        [Token(Token = "0x60017AD")]
        [Address(RVA = "0x4A672E0", Offset = "0x4A65CE0", VA = "0x184A672E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017AD token=0x60017AD RVA=0x4A672E0"); }
    }

    [Token(Token = "0x170008B1")]
    public ComputeShader ComputeLuminancePyramidShader
    {
        [Token(Token = "0x60017AE")]
        [Address(RVA = "0x4A67300", Offset = "0x4A65D00", VA = "0x184A67300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017AE token=0x60017AE RVA=0x4A67300"); }
    }

    [Token(Token = "0x170008B2")]
    public ComputeShader ReconstructPreviousDepthShader
    {
        [Token(Token = "0x60017AF")]
        [Address(RVA = "0x4A67320", Offset = "0x4A65D20", VA = "0x184A67320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017AF token=0x60017AF RVA=0x4A67320"); }
    }

    [Token(Token = "0x170008B3")]
    public ComputeShader DepthClipShader
    {
        [Token(Token = "0x60017B0")]
        [Address(RVA = "0x4A67340", Offset = "0x4A65D40", VA = "0x184A67340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B0 token=0x60017B0 RVA=0x4A67340"); }
    }

    [Token(Token = "0x170008B4")]
    public ComputeShader LockShader
    {
        [Token(Token = "0x60017B1")]
        [Address(RVA = "0x4A67360", Offset = "0x4A65D60", VA = "0x184A67360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B1 token=0x60017B1 RVA=0x4A67360"); }
    }

    [Token(Token = "0x170008B5")]
    public ComputeShader AccumulateShader
    {
        [Token(Token = "0x60017B2")]
        [Address(RVA = "0x4A67380", Offset = "0x4A65D80", VA = "0x184A67380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B2 token=0x60017B2 RVA=0x4A67380"); }
    }

    [Token(Token = "0x170008B6")]
    public ComputeShader RcaS2Shader
    {
        [Token(Token = "0x60017B3")]
        [Address(RVA = "0x4A673A0", Offset = "0x4A65DA0", VA = "0x184A673A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B3 token=0x60017B3 RVA=0x4A673A0"); }
    }

    [Token(Token = "0x170008B7")]
    public Material CopyDlssResources
    {
        [Token(Token = "0x60017B4")]
        [Address(RVA = "0x15F3A40", Offset = "0x15F2440", VA = "0x1815F3A40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B4 token=0x60017B4 RVA=0x15F3A40"); }
    }

    [Token(Token = "0x170008B8")]
    public float JitterSpread
    {
        [Token(Token = "0x60017B5")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x060017B5 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._jitterSpread;
        }
    }

    [Token(Token = "0x170008B9")]
    public float ScaleFactor
    {
        [Token(Token = "0x60017B6")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x060017B6 nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scaleFactor;
        }
    }

    [Token(Token = "0x60017B7")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "4")]
    public override bool IsSupported()
    {
        // Reimplemented token=0x060017B7 nativeRVA=0x746A10.
        // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x60017B8")]
    [Address(RVA = "0x4A673C0", Offset = "0x4A65DC0", VA = "0x184A673C0", Slot = "5")]
    public override IUpscaler Create(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B8 token=0x60017B8 RVA=0x4A673C0");
    }

    [Token(Token = "0x60017B9")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public Fsr3Settings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017B9 token=0x60017B9 RVA=0x9624C0");
    }
}
