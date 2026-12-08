// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.
// Evidence: evidence/renderstack-presenters-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003BF")]
internal sealed class SupersamplingPresenter : IPresenter
{
    [Token(Token = "0x40018BD")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x40018BE")]
    [FieldOffset(Offset = "0x18")]
    private readonly CameraTarget _target;

    [Token(Token = "0x40018BF")]
    [FieldOffset(Offset = "0x20")]
    private PresenterCamera _presenterCamera;

    [Token(Token = "0x40018C0")]
    [FieldOffset(Offset = "0x28")]
    private IUpscaler _upscaler;

    [Token(Token = "0x40018C1")]
    [FieldOffset(Offset = "0x30")]
    private bool _isUpscaling;

    [Token(Token = "0x1700092B")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x600190D")]
        [Address(RVA = "0x4A7CC50", Offset = "0x4A7B650", VA = "0x184A7CC50", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600190D; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            return _isUpscaling ? _presenterCamera.ScreenSize : new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);
        }
    }

    [Token(Token = "0x600190E")]
    [Address(RVA = "0x4A7CDE0", Offset = "0x4A7B7E0", VA = "0x184A7CDE0")]
    public SupersamplingPresenter(Camera camera)
    {
        // Reimplemented token=0x0600190E; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _camera = camera;
        _target = new CameraTarget(camera);
    }

    [Token(Token = "0x600190F")]
    [Address(RVA = "0x4A7CF00", Offset = "0x4A7B900", VA = "0x184A7CF00")]
    public static bool IsRequired(IUpscaler upscaler)
    {
        // Reimplemented token=0x0600190F; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (upscaler.IsEmpty())
        {
            return false;
        }
        Vector2Int low = upscaler.LowResTarget.Size;
        Vector2Int high = upscaler.HighResTarget.Size;
        return low.x > high.x || low.y > high.y;
    }

    [Token(Token = "0x6001910")]
    [Address(RVA = "0x4A7D060", Offset = "0x4A7BA60", VA = "0x184A7D060", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x06001910; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        Detach();
        _presenterCamera?.Dispose();
        _presenterCamera = null;
    }

    [Token(Token = "0x6001911")]
    [Address(RVA = "0x4A7D200", Offset = "0x4A7BC00", VA = "0x184A7D200", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        // Reimplemented token=0x06001911; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        Detach();
        _upscaler = upscaler;
        _isUpscaling = !upscaler.IsEmpty();
        if (_isUpscaling)
        {
            if (_presenterCamera == null)
            {
                float depth = _camera.depth;
                int order = depth >= -2147483648f && depth < 2147483648f ? (int)depth : int.MinValue;
                _presenterCamera = new PresenterCamera(unchecked(order + 1));
            }
            _presenterCamera.SetActive(true);
            Render();
        }
    }

    [Token(Token = "0x6001912")]
    [Address(RVA = "0x4A7D680", Offset = "0x4A7C080", VA = "0x184A7D680", Slot = "7")]
    public void Render()
    {
        // Reimplemented token=0x06001912; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_isUpscaling)
        {
            _target.Set((RenderTexture)_upscaler.LowResTarget);
            _presenterCamera.Render(_upscaler.HighResTarget);
        }
    }

    [Token(Token = "0x6001913")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void PostRender()
    {
        // Reimplemented token=0x06001913; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x6001914")]
    [Address(RVA = "0x4A7D820", Offset = "0x4A7C220", VA = "0x184A7D820")]
    private void Detach()
    {
        // Reimplemented token=0x06001914; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_isUpscaling)
        {
            _isUpscaling = false;
            _presenterCamera.SetActive(false);
            if (_camera)
            {
                _target.Set(null);
            }
        }
    }
}
