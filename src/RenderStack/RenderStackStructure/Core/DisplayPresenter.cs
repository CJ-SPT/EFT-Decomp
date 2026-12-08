// REIMPLEMENTED GAME SOURCE. Native-backed presenter and direct-helper behavior.
// Evidence: evidence/renderstack-presenters-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003BB")]
public class DisplayPresenter : IPresenter
{
    [Token(Token = "0x40018B1")]
    [FieldOffset(Offset = "0x0")]
    // Reimplemented token=0x060018F9 nativeRVA=0x4A7C560; implicit static initializer preserves BeforeFieldInit.
    // Evidence: evidence/renderstack-presenters-recovery.json.
    private static readonly IUpscaler NoUpscaler = new EmptyUpscaler();

    [Token(Token = "0x40018B2")]
    [FieldOffset(Offset = "0x10")]
    private readonly IPresenter _viewport;

    [Token(Token = "0x40018B3")]
    [FieldOffset(Offset = "0x18")]
    private readonly IPresenter _supersampling;

    [Token(Token = "0x40018B4")]
    [FieldOffset(Offset = "0x20")]
    private IPresenter _presenter;

    [Token(Token = "0x40018B5")]
    [FieldOffset(Offset = "0x28")]
    private IUpscaler _upscaler;

    [Token(Token = "0x17000927")]
    public Vector2Int ScreenSize
    {
        [Token(Token = "0x60018F2")]
        [Address(RVA = "0x4A7BB40", Offset = "0x4A7A540", VA = "0x184A7BB40", Slot = "4")]
        get
        {
            // Reimplemented token=0x060018F2; native variants in evidence/renderstack-presenters-native.json.
            // Evidence: evidence/renderstack-presenters-recovery.json.
            return _presenter.ScreenSize;
        }
    }

    [Token(Token = "0x60018F3")]
    [Address(RVA = "0x4A7BB90", Offset = "0x4A7A590", VA = "0x184A7BB90")]
    public DisplayPresenter(Camera camera)
    {
        // Reimplemented token=0x060018F3; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _upscaler = NoUpscaler;
        _viewport = new ViewportPresenter(camera);
        _supersampling = new SupersamplingPresenter(camera);
        _presenter = _viewport;
    }

    [Token(Token = "0x60018F4")]
    [Address(RVA = "0x4A7BFC0", Offset = "0x4A7A9C0", VA = "0x184A7BFC0", Slot = "5")]
    public void Dispose()
    {
        // Reimplemented token=0x060018F4; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _viewport.Dispose();
        _supersampling.Dispose();
    }

    [Token(Token = "0x60018F5")]
    [Address(RVA = "0x4A7C030", Offset = "0x4A7AA30", VA = "0x184A7C030", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        // Reimplemented token=0x060018F5; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        IPresenter presenter = SelectPresenter(upscaler);
        if (!ReferenceEquals(presenter, _presenter))
        {
            _presenter.SetUpscaler(NoUpscaler);
        }
        _upscaler = upscaler;
        _presenter = presenter;
        _presenter.SetUpscaler(upscaler);
    }

    [Token(Token = "0x60018F6")]
    [Address(RVA = "0x4A7C1C0", Offset = "0x4A7ABC0", VA = "0x184A7C1C0", Slot = "7")]
    public void Render()
    {
        // Reimplemented token=0x060018F6; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        _presenter.Render();
    }

    [Token(Token = "0x60018F7")]
    [Address(RVA = "0x4A7C210", Offset = "0x4A7AC10", VA = "0x184A7C210", Slot = "8")]
    public void PostRender()
    {
        // Reimplemented token=0x060018F7; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        if (!ReferenceEquals(SelectPresenter(_upscaler), _presenter))
        {
            SetUpscaler(_upscaler);
        }
        _presenter.PostRender();
    }

    [Token(Token = "0x60018F8")]
    [Address(RVA = "0x4A7C400", Offset = "0x4A7AE00", VA = "0x184A7C400")]
    private IPresenter SelectPresenter(IUpscaler upscaler)
    {
        // Reimplemented token=0x060018F8; native variants in evidence/renderstack-presenters-native.json.
        // Evidence: evidence/renderstack-presenters-recovery.json.
        return SupersamplingPresenter.IsRequired(upscaler) ? _supersampling : _viewport;
    }
}
