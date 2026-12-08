// REIMPLEMENTED GAME SOURCE. Native-backed temporal antialiasing and jitter behavior.
// Evidence: evidence/renderstack-taa-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.TAA;

[Token(Token = "0x2000394")]
public class TemporalAntialiasing : IAntialiasing
{
    [Token(Token = "0x2000395")]
    private enum Pass
    {
        [Token(Token = "0x400184C")]
        SolverDilate,

        [Token(Token = "0x400184D")]
        SolverNoDilate,
    }

    [Token(Token = "0x4001837")]
    [FieldOffset(Offset = "0x10")]
    private readonly TemporalAntialiasingSettings _settings;

    [Token(Token = "0x4001838")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4001839")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int JitterId = Shader.PropertyToID("_Jitter");

    [Token(Token = "0x400183A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int SharpnessId = Shader.PropertyToID("_Sharpness");

    [Token(Token = "0x400183B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int MoveSpeedId = Shader.PropertyToID("_MoveSpeed");

    [Token(Token = "0x400183C")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int FinalBlendParametersId = Shader.PropertyToID("_FinalBlendParameters");

    [Token(Token = "0x400183D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int HistoryTexId = Shader.PropertyToID("_HistoryTex");

    [Token(Token = "0x400183E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int JitterOffsetsId = Shader.PropertyToID("_JitterOffsets");

    [Token(Token = "0x400183F")]
    private const string HistoryNamePrefix = "Temporal Anti-aliasing History id #";

    [Token(Token = "0x4001840")]
    private const int HistoryTexturesCount = 2;

    [Token(Token = "0x4001841")]
    private const float MotionAmplification = 6000f;

    [Token(Token = "0x4001842")]
    [FieldOffset(Offset = "0x20")]
    private readonly JitterMath _jitterMath;

    [Token(Token = "0x4001843")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture[] _historyTextures;

    [Token(Token = "0x4001844")]
    [FieldOffset(Offset = "0x30")]
    private int _historyPingPong;

    [Token(Token = "0x4001845")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderTargetIdentifier[] _renderResults = new RenderTargetIdentifier[2];

    [Token(Token = "0x4001846")]
    [FieldOffset(Offset = "0x40")]
    private bool _doResetHistory = true;

    [Token(Token = "0x4001847")]
    [FieldOffset(Offset = "0x48")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4001848")]
    [FieldOffset(Offset = "0x50")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001849")]
    [FieldOffset(Offset = "0x58")]
    private readonly Material _material;

    [Token(Token = "0x400184A")]
    [FieldOffset(Offset = "0x60")]
    private readonly Material _copyMaterial;

    [Token(Token = "0x170008EA")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600182C")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600182C; native variants in evidence/renderstack-taa-native.json.
            // Evidence: evidence/renderstack-taa-recovery.json.
            return DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
        }
    }

    [Token(Token = "0x600182D")]
    [Address(RVA = "0x4A728A0", Offset = "0x4A712A0", VA = "0x184A728A0")]
    public bool IsSupported()
    {
        // Reimplemented token=0x0600182D; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        return SystemInfo.supportedRenderTargetCount >= 2 && SystemInfo.supportsMotionVectors;
    }

    [Token(Token = "0x600182E")]
    [Address(RVA = "0x4A72930", Offset = "0x4A71330", VA = "0x184A72930")]
    public TemporalAntialiasing(TemporalAntialiasingSettings settings, FeatureContext context)
    {
        // Reimplemented token=0x0600182E; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        _settings = settings;
        _context = context;
        _jitterMath = new JitterMath(settings.JitterSpread);
        _commandBuffer = new CommandBuffer { name = "TemporalAntialiasing" };
        _propertyBlock = new MaterialPropertyBlock();
        _material = new Material(settings.Shader);
        _copyMaterial = new Material(settings.CopyShader);
        _context.AddCommandBuffer(_settings.InjectionPoint, _commandBuffer);
    }

    [Token(Token = "0x600182F")]
    [Address(RVA = "0x4A72DD0", Offset = "0x4A717D0", VA = "0x184A72DD0", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x0600182F; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        _context.RemoveCommandBuffer(_settings.InjectionPoint, _commandBuffer);
        if (_historyTextures != null)
        {
            for (int i = 0; i < _historyTextures.Length; i++)
            {
                if (_historyTextures[i])
                {
                    RenderTexture.ReleaseTemporary(_historyTextures[i]);
                    _historyTextures[i] = null;
                }
            }
        }
        _commandBuffer.Dispose();
        RenderStackUtils.SafeDestroy(_material);
        RenderStackUtils.SafeDestroy(_copyMaterial);
    }

    [Token(Token = "0x6001830")]
    [Address(RVA = "0x4A72FC0", Offset = "0x4A719C0", VA = "0x184A72FC0", Slot = "6")]
    public void PrepareRender(FeatureContext context)
    {
        // Reimplemented token=0x06001830; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        Shader.SetGlobalFloat("_RenderViewportScaleFactor", 1f);
        bool mainCamera = Application.isPlaying && context.Camera.gameObject.CompareTag("MainCamera");
        bool opticCamera = Application.isPlaying && context.Camera.gameObject.CompareTag("OpticCamera");
        if (mainCamera)
        {
            _material.EnableKeyword("MAINCAMERA");
            _material.DisableKeyword("OPTICCAMERA");
        }
        else if (opticCamera)
        {
            _material.DisableKeyword("MAINCAMERA");
            _material.EnableKeyword("OPTICCAMERA");
        }
        else
        {
            _material.DisableKeyword("MAINCAMERA");
            _material.DisableKeyword("OPTICCAMERA");
        }
        Camera camera = context.Camera;
        camera.projectionMatrix = _jitterMath.CalculateJitteredProjectionMatrix(camera, out Vector2 jitter);
        context.Camera.useJitteredProjectionMatrixForTransparentRendering = true;
        Shader.SetGlobalVector(JitterOffsetsId, RenderStackUtils.GetJitterPerspectiveOffsetsUV(context.Camera, jitter));
    }

    [Token(Token = "0x6001831")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        // Reimplemented token=0x06001831; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
    }

    [Token(Token = "0x6001832")]
    [Address(RVA = "0x4A735C0", Offset = "0x4A71FC0", VA = "0x184A735C0", Slot = "7")]
    public void Render(FeatureContext context)
    {
        // Reimplemented token=0x06001832; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        RenderTargetIdentifier source = _context.GetCurrentActive(_settings.InjectionPoint);
        RenderTargetIdentifier destination = _context.GetCameraTarget(_settings.InjectionPoint);
        RenderTextureDescriptor descriptor = _context.GetActiveTargetDescriptor(_settings.InjectionPoint);
        int temporary = context.TargetPool.Get();
        int pass = context.Camera.orthographic ? (int)Pass.SolverNoDilate : (int)Pass.SolverDilate;
        _commandBuffer.Clear();
        GrabHistoryTextures(out RenderTexture historyRead, out RenderTexture historyWrite);
        _propertyBlock.SetVector(JitterId, _jitterMath.Jitter);
        _propertyBlock.SetFloat(SharpnessId, _settings.Sharpness);
        _propertyBlock.SetFloat(MoveSpeedId, context.Camera.velocity.magnitude);
        _propertyBlock.SetVector(
            FinalBlendParametersId,
            new Vector4(_settings.StationaryBlending, _settings.MotionBlending, MotionAmplification, 0f)
        );
        _propertyBlock.SetTexture(HistoryTexId, historyRead);
        _renderResults[0] = new RenderTargetIdentifier(temporary);
        _renderResults[1] = new RenderTargetIdentifier(historyWrite);
        _commandBuffer.GetTemporaryRT(temporary, descriptor, FilterMode.Bilinear);
        _commandBuffer.BlitFullscreenTriangle(
            source,
            _renderResults,
            new RenderTargetIdentifier(temporary),
            _material,
            _propertyBlock,
            pass,
            false,
            null
        );
        _commandBuffer.Blit(new RenderTargetIdentifier(temporary), destination);
        _commandBuffer.ReleaseTemporaryRT(temporary);
        _doResetHistory = false;
    }

    [Token(Token = "0x6001833")]
    [Address(RVA = "0x4A74190", Offset = "0x4A72B90", VA = "0x184A74190")]
    private void GrabHistoryTextures(out RenderTexture historyRead, out RenderTexture historyWrite)
    {
        // Reimplemented token=0x06001833; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        int pingPong = _historyPingPong;
        historyRead = CheckHistory(unchecked(pingPong + 1) % HistoryTexturesCount);
        historyWrite = CheckHistory(unchecked(pingPong + 2) % HistoryTexturesCount);
        _historyPingPong = unchecked(pingPong + 3) % HistoryTexturesCount;
    }

    [Token(Token = "0x6001834")]
    [Address(RVA = "0x4A742B0", Offset = "0x4A72CB0", VA = "0x184A742B0")]
    private RenderTexture CheckHistory(int id)
    {
        // Reimplemented token=0x06001834; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        RenderTargetIdentifier source = _context.GetCurrentActive(_settings.InjectionPoint);
        Vector2Int size = _context.GetOutputSize(_settings.InjectionPoint);
        RenderTextureDescriptor descriptor = _context.GetActiveTargetDescriptor(_settings.InjectionPoint);
        if (_historyTextures == null)
        {
            _historyTextures = new RenderTexture[HistoryTexturesCount];
        }
        RenderTexture history = _historyTextures[id];
        if (_doResetHistory || !history || !history.IsCreated())
        {
            RenderTexture.ReleaseTemporary(history);
            RenderTexture replacement = RenderTexture.GetTemporary(descriptor);
            replacement.name = HistoryNamePrefix + id;
            replacement.filterMode = FilterMode.Bilinear;
            _historyTextures[id] = replacement;
            BlitFullscreenTriangle(source, new RenderTargetIdentifier(replacement));
        }
        else if (history.width != size.x || history.height != size.y)
        {
            RenderTexture replacement = RenderTexture.GetTemporary(descriptor);
            replacement.name = HistoryNamePrefix + id;
            replacement.filterMode = FilterMode.Bilinear;
            _historyTextures[id] = replacement;
            BlitFullscreenTriangle(new RenderTargetIdentifier(history), new RenderTargetIdentifier(replacement));
            RenderTexture.ReleaseTemporary(history);
        }
        return _historyTextures[id];
    }

    [Token(Token = "0x6001835")]
    [Address(RVA = "0x4A748A0", Offset = "0x4A732A0", VA = "0x184A748A0")]
    private void BlitFullscreenTriangle(RenderTargetIdentifier source, RenderTargetIdentifier destination)
    {
        // Reimplemented token=0x06001835; native variants in evidence/renderstack-taa-native.json.
        // Evidence: evidence/renderstack-taa-recovery.json.
        _commandBuffer.SetGlobalTexture(Shader.PropertyToID("_MainTex"), source, RenderTextureSubElement.Default);
        _commandBuffer.SetRenderTarget(destination, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
        _commandBuffer.DrawMesh(RenderStackUtils.fullscreenTriangle, Matrix4x4.identity, _copyMaterial, 0, 0, null);
    }

    // Original initializer token=0x06001836 nativeRVA=0x4A74AB0; field initializers preserve BeforeFieldInit.
}
