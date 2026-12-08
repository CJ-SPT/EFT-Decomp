// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.
// Evidence: evidence/renderstack-presenters-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003BE")]
public class RenderToTexturePresenter : IPresenter
{
    [Token(Token = "0x40018B7")]
    [FieldOffset(Offset = "0x10")]
    private readonly RenderTexture _target;

    [Token(Token = "0x40018B8")]
    [FieldOffset(Offset = "0x18")]
    private readonly Camera _camera;

    [Token(Token = "0x40018B9")]
    [FieldOffset(Offset = "0x20")]
    private readonly CameraTarget _cameraTarget;

    [Token(Token = "0x40018BA")]
    [FieldOffset(Offset = "0x28")]
    private CommandBuffer _finalBlitBuffer;

    [Token(Token = "0x40018BB")]
    [FieldOffset(Offset = "0x30")]
    private bool _isUpscaling;

    [Token(Token = "0x40018BC")]
    [FieldOffset(Offset = "0x38")]
    private IUpscaler _upscaler;

    [Token(Token = "0x1700092A")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x6001905")]
        [Address(RVA = "0x4A76550", Offset = "0x4A74F50", VA = "0x184A76550", Slot = "4")]
        get
        {
            // Reimplemented token=0x06001905; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            return new Vector2Int(_target.width, _target.height);
        }
    }

    [Token(Token = "0x6001906")]
    [Address(RVA = "0x4A7C610", Offset = "0x4A7B010", VA = "0x184A7C610")]
    public RenderToTexturePresenter(Camera camera, RenderTexture target)
    {
        // Reimplemented token=0x06001906; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _target = target;
        _camera = camera;
        _cameraTarget = new CameraTarget(camera);
    }

    [Token(Token = "0x6001907")]
    [Address(RVA = "0x4A7C790", Offset = "0x4A7B190", VA = "0x184A7C790", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x06001907; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        RemoveCommandBuffer();
    }

    [Token(Token = "0x6001908")]
    [Address(RVA = "0x4A7C7A0", Offset = "0x4A7B1A0", VA = "0x184A7C7A0", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        // Reimplemented token=0x06001908; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _upscaler = upscaler;
        _isUpscaling = !upscaler.IsEmpty();
        if (_isUpscaling)
        {
            CreateCommandBuffer();
        }
        else
        {
            RemoveCommandBuffer();
            _cameraTarget.Set(_target);
        }
    }

    [Token(Token = "0x6001909")]
    [Address(RVA = "0x4A7C890", Offset = "0x4A7B290", VA = "0x184A7C890", Slot = "7")]
    public void Render()
    {
        // Reimplemented token=0x06001909; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _cameraTarget.Set(_isUpscaling ? (RenderTexture)_upscaler.LowResTarget : _target);
    }

    [Token(Token = "0x600190A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void PostRender()
    {
        // Reimplemented token=0x0600190A; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x600190B")]
    [Address(RVA = "0x4A7C910", Offset = "0x4A7B310", VA = "0x184A7C910")]
    private void CreateCommandBuffer()
    {
        // Reimplemented token=0x0600190B; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _finalBlitBuffer = new CommandBuffer { name = "Grab Upscaler Result" };
        _finalBlitBuffer.Blit((RenderTexture)_upscaler.HighResTarget, _target);
        _camera.AddCommandBuffer(CameraEvent.AfterImageEffects, _finalBlitBuffer);
    }

    [Token(Token = "0x600190C")]
    [Address(RVA = "0x4A7CAF0", Offset = "0x4A7B4F0", VA = "0x184A7CAF0")]
    private void RemoveCommandBuffer()
    {
        // Reimplemented token=0x0600190C; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (_finalBlitBuffer != null)
        {
            if (_camera)
            {
                _camera.RemoveCommandBuffer(CameraEvent.AfterImageEffects, _finalBlitBuffer);
            }
            _finalBlitBuffer?.Dispose();
            _finalBlitBuffer = null;
        }
    }
}
