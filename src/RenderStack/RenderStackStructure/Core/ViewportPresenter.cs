// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.
// Evidence: evidence/renderstack-presenters-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C0")]
internal sealed class ViewportPresenter : IPresenter
{
    [Token(Token = "0x40018C2")]
    [MetadataOffset(Offset = "0x1C3745")]
    private const CameraEvent PresentEvent = CameraEvent.AfterImageEffects;

    [Token(Token = "0x40018C3")]
    [FieldOffset(Offset = "0x0")]
    // Reimplemented token=0x06001920 nativeRVA=0x4A7E550; implicit static initializer preserves BeforeFieldInit.
    // Evidence: evidence/renderstack-presenters-recovery.json.
    private static readonly Rect FullViewport = new Rect(0f, 0f, 1f, 1f);

    [Token(Token = "0x40018C4")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x40018C5")]
    [FieldOffset(Offset = "0x18")]
    private readonly CommandBuffer _presentBuffer;

    [Token(Token = "0x40018C6")]
    [FieldOffset(Offset = "0x20")]
    private IUpscaler _upscaler;

    [Token(Token = "0x40018C7")]
    [FieldOffset(Offset = "0x28")]
    private Vector2Int _screenSize;

    [Token(Token = "0x40018C8")]
    [FieldOffset(Offset = "0x30")]
    private bool _isUpscaling;

    [Token(Token = "0x40018C9")]
    [FieldOffset(Offset = "0x31")]
    private bool _isPresenting;

    [Token(Token = "0x1700092C")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x6001915")]
        [Address(RVA = "0x4A7D930", Offset = "0x4A7C330", VA = "0x184A7D930", Slot = "4")]
        get
        {
            // Reimplemented token=0x06001915; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            if (_isUpscaling)
            {
                return IsRenderingToDisplay() ? GetDisplaySize() : _screenSize;
            }
            return new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);
        }
    }

    [Token(Token = "0x6001916")]
    [Address(RVA = "0x4A7D9E0", Offset = "0x4A7C3E0", VA = "0x184A7D9E0")]
    public ViewportPresenter(Camera camera)
    {
        // Reimplemented token=0x06001916; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _camera = camera;
        _presentBuffer = new CommandBuffer { name = "[rs] Present" };
    }

    [Token(Token = "0x6001917")]
    [Address(RVA = "0x4A7DB40", Offset = "0x4A7C540", VA = "0x184A7DB40", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x06001917; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        Detach();
        _presentBuffer.Dispose();
    }

    [Token(Token = "0x6001918")]
    [Address(RVA = "0x4A7DB70", Offset = "0x4A7C570", VA = "0x184A7DB70", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        // Reimplemented token=0x06001918; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _screenSize = ScreenSize;
        Detach();
        _upscaler = upscaler;
        _isUpscaling = !upscaler.IsEmpty();
        if (_isUpscaling)
        {
            _camera.AddCommandBuffer(PresentEvent, _presentBuffer);
            ApplyViewport();
        }
    }

    [Token(Token = "0x6001919")]
    [Address(RVA = "0x4A7DCF0", Offset = "0x4A7C6F0", VA = "0x184A7DCF0", Slot = "7")]
    public void Render()
    {
        // Reimplemented token=0x06001919; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_isUpscaling)
        {
            _presentBuffer.Clear();
            _isPresenting = _camera.targetTexture == null;
            if (_isPresenting)
            {
                Present();
            }
        }
    }

    [Token(Token = "0x600191A")]
    [Address(RVA = "0x4A7DE60", Offset = "0x4A7C860", VA = "0x184A7DE60", Slot = "8")]
    public void PostRender()
    {
        // Reimplemented token=0x0600191A; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_isPresenting)
        {
            ApplyViewport();
        }
    }

    [Token(Token = "0x600191B")]
    [Address(RVA = "0x26CA8E0", Offset = "0x26C92E0", VA = "0x1826CA8E0")]
    private static Vector2Int GetDisplaySize()
    {
        // Reimplemented token=0x0600191B; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        return new Vector2Int(Screen.width, Screen.height);
    }

    [Token(Token = "0x600191C")]
    [Address(RVA = "0x4A7DE70", Offset = "0x4A7C870", VA = "0x184A7DE70")]
    private bool IsRenderingToDisplay()
    {
        // Reimplemented token=0x0600191C; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        return _isPresenting && ReferenceEquals(Camera.current, _camera);
    }

    [Token(Token = "0x600191D")]
    [Address(RVA = "0x4A7DEA0", Offset = "0x4A7C8A0", VA = "0x184A7DEA0")]
    private void Present()
    {
        // Reimplemented token=0x0600191D; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _screenSize = GetDisplaySize();
        _presentBuffer.SetRenderTarget(BuiltinRenderTextureType.CameraTarget);
        _presentBuffer.SetViewport(new Rect(0f, 0f, _screenSize.x, _screenSize.y));
        _presentBuffer.Blit((RenderTexture)_upscaler.HighResTarget, BuiltinRenderTextureType.CurrentActive);
    }

    [Token(Token = "0x600191E")]
    [Address(RVA = "0x4A7E090", Offset = "0x4A7CA90", VA = "0x184A7E090")]
    private void ApplyViewport()
    {
        // Reimplemented token=0x0600191E; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        Vector2Int size = _upscaler.LowResTarget.Size;
        float width = (float)size.x / _screenSize.x;
        float height = (float)size.y / _screenSize.y;
        Rect viewport = new Rect(0f, 0f, width, height);
        Rect current = _camera.rect;
        if (current.x != 0f || current.y != 0f || current.width != width || current.height != height)
        {
            _camera.rect = viewport;
        }
    }

    [Token(Token = "0x600191F")]
    [Address(RVA = "0x4A7E370", Offset = "0x4A7CD70", VA = "0x184A7E370")]
    private void Detach()
    {
        // Reimplemented token=0x0600191F; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_isUpscaling && _camera)
        {
            _camera.RemoveCommandBuffer(PresentEvent, _presentBuffer);
            _camera.rect = FullViewport;
        }
        _isUpscaling = false;
        _isPresenting = false;
    }
}
