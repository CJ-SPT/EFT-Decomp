// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.HbaoStructure;

[Token(Token = "0x2000276")]
public class HbaoRenderer : IFeatureRenderer
{
    [Token(Token = "0x40010C4")]
    [FieldOffset(Offset = "0x10")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x40010C5")]
    [FieldOffset(Offset = "0x18")]
    private readonly HbaoFeature _feature;

    [Token(Token = "0x40010C6")]
    [FieldOffset(Offset = "0x20")]
    private readonly HbaoProfile _profile;

    [Token(Token = "0x40010C7")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _downsampledRT;

    [Token(Token = "0x40010C8")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _mainRT;

    [Token(Token = "0x40010C9")]
    [FieldOffset(Offset = "0x38")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x40010CA")]
    [FieldOffset(Offset = "0x40")]
    private Texture2D noiseTex;

    [Token(Token = "0x40010CB")]
    [FieldOffset(Offset = "0x48")]
    private Shader hbaoShader;

    [Token(Token = "0x40010CC")]
    [FieldOffset(Offset = "0x50")]
    private Material _hbaoMaterial;

    [Token(Token = "0x40010CD")]
    [FieldOffset(Offset = "0x58")]
    private Camera _camera;

    [Token(Token = "0x40010CE")]
    [FieldOffset(Offset = "0x60")]
    private RenderTarget _renderTarget;

    [Token(Token = "0x40010CF")]
    private const int NUM_MRTS = 4;

    [Token(Token = "0x40010D0")]
    [FieldOffset(Offset = "0x68")]
    private Vector4[] _jitter;

    [Token(Token = "0x40010D1")]
    [FieldOffset(Offset = "0x70")]
    private Settings _activeSettings;

    [Token(Token = "0x40010D2")]
    [FieldOffset(Offset = "0x78")]
    private Quality _quality;

    [Token(Token = "0x40010D3")]
    [FieldOffset(Offset = "0x7C")]
    private NoiseType _noiseType;

    [Token(Token = "0x40010D4")]
    [FieldOffset(Offset = "0x80")]
    private bool _wasEnabled;

    [Token(Token = "0x40010D5")]
    [FieldOffset(Offset = "0x88")]
    private string[] _hbaoShaderKeywords;

    [Token(Token = "0x40010D6")]
    [FieldOffset(Offset = "0x90")]
    private int[] _numSampleDirections;

    [Token(Token = "0x40010D7")]
    [FieldOffset(Offset = "0x98")]
    private int supportedRenderTargetCount;

    [Token(Token = "0x40010D8")]
    [FieldOffset(Offset = "0x9C")]
    private GeneralSettings generalSettings;

    [Token(Token = "0x40010D9")]
    [FieldOffset(Offset = "0xAC")]
    private AOSettings aoSettings;

    [Token(Token = "0x40010DA")]
    [FieldOffset(Offset = "0xDC")]
    private ColorBleedingSettings colorBleedingSettings;

    [Token(Token = "0x40010DB")]
    [FieldOffset(Offset = "0xF0")]
    private BlurSettings blurSettings;

    [Token(Token = "0x1700069B")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001099")]
        [Address(RVA = "0x4B586C0", Offset = "0x4B570C0", VA = "0x184B586C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001099 token=0x6001099 RVA=0x4B586C0"); }
    }

    [Token(Token = "0x600109A")]
    [Address(RVA = "0x4B58730", Offset = "0x4B57130", VA = "0x184B58730")]
    public HbaoRenderer(FeatureContext featureContext, HbaoFeature feature)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600109A token=0x600109A RVA=0x4B58730");
    }

    [Token(Token = "0x600109B")]
    [Address(RVA = "0x4B58E90", Offset = "0x4B57890", VA = "0x184B58E90", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600109B token=0x600109B RVA=0x4B58E90");
    }

    [Token(Token = "0x600109C")]
    [Address(RVA = "0x4B59420", Offset = "0x4B57E20", VA = "0x184B59420")]
    private void OnQualityChanged(QualityPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600109C token=0x600109C RVA=0x4B59420");
    }

    [Token(Token = "0x600109D")]
    [Address(RVA = "0x4B594E0", Offset = "0x4B57EE0", VA = "0x184B594E0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600109D token=0x600109D RVA=0x4B594E0");
    }

    [Token(Token = "0x600109E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600109E token=0x600109E RVA=0x6C2000");
    }

    [Token(Token = "0x600109F")]
    [Address(RVA = "0x4B59660", Offset = "0x4B58060", VA = "0x184B59660")]
    private bool IsRenderTextureNeedResize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600109F token=0x600109F RVA=0x4B59660");
    }

    [Token(Token = "0x60010A0")]
    [Address(RVA = "0x4B598C0", Offset = "0x4B582C0", VA = "0x184B598C0")]
    private void RecreateRTs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A0 token=0x60010A0 RVA=0x4B598C0");
    }

    [Token(Token = "0x60010A1")]
    [Address(RVA = "0x4B59C10", Offset = "0x4B58610", VA = "0x184B59C10")]
    private void RenderHbao()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A1 token=0x60010A1 RVA=0x4B59C10");
    }

    [Token(Token = "0x60010A2")]
    [Address(RVA = "0x4B5A720", Offset = "0x4B59120", VA = "0x184B5A720")]
    private void DestroyImmediate(UnityEngine.Object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A2 token=0x60010A2 RVA=0x4B5A720");
    }

    [Token(Token = "0x60010A3")]
    [Address(RVA = "0x4B5A7B0", Offset = "0x4B591B0", VA = "0x184B5A7B0")]
    private void CreateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A3 token=0x60010A3 RVA=0x4B5A7B0");
    }

    [Token(Token = "0x60010A4")]
    [Address(RVA = "0x4B5A9C0", Offset = "0x4B593C0", VA = "0x184B5A9C0", Slot = "9")]
    protected virtual void UpdateShaderProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A4 token=0x60010A4 RVA=0x4B5A9C0");
    }

    [Token(Token = "0x60010A5")]
    [Address(RVA = "0x4B5BA50", Offset = "0x4B5A450", VA = "0x184B5BA50")]
    protected void UpdateShaderKeywords()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A5 token=0x60010A5 RVA=0x4B5BA50");
    }

    [Token(Token = "0x60010A6")]
    [Address(RVA = "0x4B5BC20", Offset = "0x4B5A620", VA = "0x184B5BC20", Slot = "10")]
    protected virtual void CheckParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A6 token=0x60010A6 RVA=0x4B5BC20");
    }

    [Token(Token = "0x60010A7")]
    [Address(RVA = "0x4B5BC70", Offset = "0x4B5A670", VA = "0x184B5BC70")]
    protected bool IsDeferredShading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A7 token=0x60010A7 RVA=0x4B5BC70");
    }

    [Token(Token = "0x60010A8")]
    [Address(RVA = "0x4B5BD10", Offset = "0x4B5A710", VA = "0x184B5BD10")]
    protected int GetDeinterleavingFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A8 token=0x60010A8 RVA=0x4B5BD10");
    }

    [Token(Token = "0x60010A9")]
    [Address(RVA = "0x4B5BD40", Offset = "0x4B5A740", VA = "0x184B5BD40")]
    protected int GetAoPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010A9 token=0x60010A9 RVA=0x4B5BD40");
    }

    [Token(Token = "0x60010AA")]
    [Address(RVA = "0x4B5BDA0", Offset = "0x4B5A7A0", VA = "0x184B5BDA0")]
    protected int GetAoDeinterleavedPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AA token=0x60010AA RVA=0x4B5BDA0");
    }

    [Token(Token = "0x60010AB")]
    [Address(RVA = "0x4B5BE00", Offset = "0x4B5A800", VA = "0x184B5BE00")]
    protected int GetBlurXPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AB token=0x60010AB RVA=0x4B5BE00");
    }

    [Token(Token = "0x60010AC")]
    [Address(RVA = "0x4B5BE60", Offset = "0x4B5A860", VA = "0x184B5BE60")]
    protected int GetBlurYPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AC token=0x60010AC RVA=0x4B5BE60");
    }

    [Token(Token = "0x60010AD")]
    [Address(RVA = "0x4B5BEC0", Offset = "0x4B5A8C0", VA = "0x184B5BEC0")]
    protected int GetFinalPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AD token=0x60010AD RVA=0x4B5BEC0");
    }

    [Token(Token = "0x60010AE")]
    [Address(RVA = "0x4B5BF50", Offset = "0x4B5A950", VA = "0x184B5BF50")]
    private void CreateRandomTexture(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060010AE token=0x60010AE RVA=0x4B5BF50");
    }
}
