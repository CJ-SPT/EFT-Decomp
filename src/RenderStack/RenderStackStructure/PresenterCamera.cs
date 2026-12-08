// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.
// Evidence: evidence/renderstack-presenters-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure;

[Token(Token = "0x2000019")]
internal class PresenterCamera
{
    [Token(Token = "0x40000A3")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _presenterCamera;

    [Token(Token = "0x40000A4")]
    [FieldOffset(Offset = "0x18")]
    private readonly CommandBuffer _copyOutputBuffer;

    [Token(Token = "0x17000022")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x6000066")]
        [Address(RVA = "0x49F7DF0", Offset = "0x49F67F0", VA = "0x1849F7DF0")]
        get
        {
            // Reimplemented token=0x06000066; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            return new Vector2Int(_presenterCamera.pixelWidth, _presenterCamera.pixelHeight);
        }
    }

    [Token(Token = "0x6000067")]
    [Address(RVA = "0x49F7F40", Offset = "0x49F6940", VA = "0x1849F7F40")]
    public PresenterCamera(int depth)
    {
        // Reimplemented token=0x06000067; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _copyOutputBuffer = new CommandBuffer { name = "Presenter Copy Output" };
        _presenterCamera = CreatePresenterCamera(depth);
        _presenterCamera.AddCommandBuffer(CameraEvent.BeforeImageEffects, _copyOutputBuffer);
    }

    [Token(Token = "0x6000068")]
    [Address(RVA = "0x49F80D0", Offset = "0x49F6AD0", VA = "0x1849F80D0")]
    public void Dispose()
    {
        // Reimplemented token=0x06000068; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_presenterCamera)
        {
            RenderStackUtils.SafeDestroy(_presenterCamera.gameObject);
        }
        _copyOutputBuffer.Dispose();
    }

    [Token(Token = "0x6000069")]
    [Address(RVA = "0x49F8200", Offset = "0x49F6C00", VA = "0x1849F8200")]
    public void SetActive(bool isActive)
    {
        // Reimplemented token=0x06000069; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_presenterCamera)
        {
            _presenterCamera.enabled = isActive;
        }
    }

    [Token(Token = "0x600006A")]
    [Address(RVA = "0x49F8300", Offset = "0x49F6D00", VA = "0x1849F8300")]
    public void Render(DynamicRenderTarget upscalerOutput)
    {
        // Reimplemented token=0x0600006A; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _copyOutputBuffer.Clear();
        _copyOutputBuffer.Blit((RenderTexture)upscalerOutput, BuiltinRenderTextureType.CameraTarget);
    }

    [Token(Token = "0x600006B")]
    [Address(RVA = "0x49F8410", Offset = "0x49F6E10", VA = "0x1849F8410")]
    private static Camera CreatePresenterCamera(int depth)
    {
        // Reimplemented token=0x0600006B; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        Camera camera = new GameObject("Presenter").AddComponent<Camera>();
        camera.depth = depth;
        camera.clearFlags = CameraClearFlags.Nothing;
        camera.cullingMask = 0;
        camera.farClipPlane = 1f;
        camera.renderingPath = RenderingPath.Forward;
        camera.allowMSAA = false;
        camera.allowHDR = false;
        camera.useOcclusionCulling = false;
        camera.opaqueSortMode = OpaqueSortMode.NoDistanceSort;
        camera.eventMask = 0;
        return camera;
    }
}
