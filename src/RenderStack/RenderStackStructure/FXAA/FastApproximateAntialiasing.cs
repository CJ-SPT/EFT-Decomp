// RECOVERED GAME SOURCE. Native-backed resampling command/resource behavior with retained reviewed leaves.
// Evidence: evidence/renderstack-resampling-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.FXAA;

[Token(Token = "0x2000397")]
public class FastApproximateAntialiasing : IAntialiasing
{
    [Token(Token = "0x4001855")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DitheringTexId = Shader.PropertyToID("_DitheringTex");

    [Token(Token = "0x4001856")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int DitheringCoordsId = Shader.PropertyToID("_Dithering_Coords");

    [Token(Token = "0x4001857")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int LumaInAlphaId = Shader.PropertyToID("_LumaInAlpha");

    [Token(Token = "0x4001858")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int RenderViewportScaleFactorId = Shader.PropertyToID("_RenderViewportScaleFactor");

    [Token(Token = "0x4001859")]
    private const int ALPHA_LUMINANCE_PASS = 0;

    [Token(Token = "0x400185A")]
    private const int FXAA_PASS = 1;

    [Token(Token = "0x400185B")]
    private const string FXAA = "FXAA";

    [Token(Token = "0x400185C")]
    private const string FXAA_LOW = "FXAA_LOW";

    [Token(Token = "0x400185D")]
    private const string FXAA_KEEP_ALPHA = "FXAA_KEEP_ALPHA";

    [Token(Token = "0x400185E")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastApproximateAntialiasingSettings _settings;

    [Token(Token = "0x400185F")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4001860")]
    [FieldOffset(Offset = "0x20")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001861")]
    [FieldOffset(Offset = "0x28")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4001862")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x4001863")]
    [FieldOffset(Offset = "0x38")]
    private readonly System.Random _random = new System.Random(1234);

    [Token(Token = "0x4001864")]
    [FieldOffset(Offset = "0x40")]
    private int _noiseTextureIndex;

    [Token(Token = "0x170008F2")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001840")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get
        {
            // Reimplemented token=0x06001840; native variants in evidence/renderstack-resampling-native.json.
            // Evidence: evidence/renderstack-resampling-recovery.json.
            return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
        }
    }

    [Token(Token = "0x6001841")]
    [Address(RVA = "0x4A74CA0", Offset = "0x4A736A0", VA = "0x184A74CA0")]
    public FastApproximateAntialiasing(FastApproximateAntialiasingSettings settings, FeatureContext context)
    {
        // Reimplemented token=0x06001841; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _settings = settings;
        _context = context;
        _commandBuffer = new CommandBuffer { name = "FastApproximateAntialiasing" };
        _propertyBlock = new MaterialPropertyBlock();
        _material = new Material(_settings.Shader);
        _context.AddCommandBuffer(_settings.InjectionPoint, _commandBuffer);
    }

    [Token(Token = "0x6001842")]
    [Address(RVA = "0x4A75060", Offset = "0x4A73A60", VA = "0x184A75060", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x06001842; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _context.RemoveCommandBuffer(_settings.InjectionPoint, _commandBuffer);
        _commandBuffer.Dispose();
        RenderStackStructure.Utils.RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x6001843")]
    [Address(RVA = "0x4A750F0", Offset = "0x4A73AF0", VA = "0x184A750F0", Slot = "6")]
    public void PrepareRender(FeatureContext context)
    {
        // Reimplemented token=0x06001843; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        _propertyBlock.SetFloat(RenderViewportScaleFactorId, 1f);
    }

    [Token(Token = "0x6001844")]
    [Address(RVA = "0x4A751C0", Offset = "0x4A73BC0", VA = "0x184A751C0", Slot = "7")]
    public void Render(FeatureContext context)
    {
        // Reimplemented token=0x06001844; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
        RenderTargetIdentifier source = _context.GetCurrentActive(_settings.InjectionPoint);
        RenderTargetIdentifier destination = _context.GetCameraTarget(_settings.InjectionPoint);
        int temporary = context.TargetPool.Get();
        RenderTextureDescriptor descriptor = context.GetActiveTargetDescriptor(_settings.InjectionPoint);
        _commandBuffer.Clear();
        _propertyBlock.SetFloat(LumaInAlphaId, _settings.KeepAlpha ? 0f : 1f);
        _commandBuffer.GetTemporaryRT(temporary, descriptor, FilterMode.Bilinear);
        RenderStackStructure.Utils.RenderStackUtils.BlitFullscreenTriangle(
            _commandBuffer,
            source,
            temporary,
            _material,
            ALPHA_LUMINANCE_PASS,
            _propertyBlock
        );
        Texture2D[] noiseTextures = _settings.BlueNoise64;
        _noiseTextureIndex = unchecked(_noiseTextureIndex + 1);
        if (_noiseTextureIndex >= noiseTextures.Length)
        {
            _noiseTextureIndex = 0;
        }
        float x = (float)_random.NextDouble();
        float y = (float)_random.NextDouble();
        Texture2D noiseTexture = noiseTextures[_noiseTextureIndex];
        _propertyBlock.SetTexture(DitheringTexId, noiseTexture);
        _propertyBlock.SetVector(
            DitheringCoordsId,
            new Vector4((float)descriptor.width / noiseTexture.width, (float)descriptor.height / noiseTexture.height, x, y)
        );
        _commandBuffer.EnableShaderKeyword(_settings.FastMode ? FXAA_LOW : FXAA);
        if (_settings.KeepAlpha)
        {
            _commandBuffer.EnableShaderKeyword(FXAA_KEEP_ALPHA);
        }
        else
        {
            _commandBuffer.DisableShaderKeyword(FXAA_KEEP_ALPHA);
        }
        RenderStackStructure.Utils.RenderStackUtils.BlitFullscreenTriangle(
            _commandBuffer,
            temporary,
            destination,
            _material,
            FXAA_PASS,
            _propertyBlock
        );
        _commandBuffer.ReleaseTemporaryRT(temporary);
    }

    [Token(Token = "0x6001845")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        // Reimplemented token=0x06001845; native variants in evidence/renderstack-resampling-native.json.
        // Evidence: evidence/renderstack-resampling-recovery.json.
    }

    // Original initializer token=0x06001846 nativeRVA=0x4A759B0; field initializers preserve BeforeFieldInit.
}
