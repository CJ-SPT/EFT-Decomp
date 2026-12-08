// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.
// Evidence: evidence/renderstack-presenters-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003BC")]
public class EmptyPresenter : IPresenter
{
    [Token(Token = "0x40018B6")]
    [FieldOffset(Offset = "0x10")]
    private readonly Camera _camera;

    [Token(Token = "0x17000928")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x60018FA")]
        [Address(RVA = "0x49F7DF0", Offset = "0x49F67F0", VA = "0x1849F7DF0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060018FA; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            return new Vector2Int(_camera.pixelWidth, _camera.pixelHeight);
        }
    }

    [Token(Token = "0x60018FB")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public EmptyPresenter(Camera camera)
    {
        // Reimplemented token=0x060018FB; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _camera = camera;
    }

    [Token(Token = "0x60018FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x060018FC; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x60018FD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        // Reimplemented token=0x060018FD; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x60018FE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Render()
    {
        // Reimplemented token=0x060018FE; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }

    [Token(Token = "0x60018FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void PostRender()
    {
        // Reimplemented token=0x060018FF; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
    }
}
