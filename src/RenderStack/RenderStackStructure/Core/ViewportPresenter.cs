// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C0")]
internal sealed class ViewportPresenter : IPresenter
{
    [Token(Token = "0x40018C2")]
    [MetadataOffset(Offset = "0x1C3745")]
    private const CameraEvent PresentEvent = default(CameraEvent);

    [Token(Token = "0x40018C3")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Rect FullViewport;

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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001915 token=0x6001915 RVA=0x4A7D930"); }
    }

    [Token(Token = "0x6001916")]
    [Address(RVA = "0x4A7D9E0", Offset = "0x4A7C3E0", VA = "0x184A7D9E0")]
    public ViewportPresenter(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001916 token=0x6001916 RVA=0x4A7D9E0");
    }

    [Token(Token = "0x6001917")]
    [Address(RVA = "0x4A7DB40", Offset = "0x4A7C540", VA = "0x184A7DB40", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001917 token=0x6001917 RVA=0x4A7DB40");
    }

    [Token(Token = "0x6001918")]
    [Address(RVA = "0x4A7DB70", Offset = "0x4A7C570", VA = "0x184A7DB70", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001918 token=0x6001918 RVA=0x4A7DB70");
    }

    [Token(Token = "0x6001919")]
    [Address(RVA = "0x4A7DCF0", Offset = "0x4A7C6F0", VA = "0x184A7DCF0", Slot = "7")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001919 token=0x6001919 RVA=0x4A7DCF0");
    }

    [Token(Token = "0x600191A")]
    [Address(RVA = "0x4A7DE60", Offset = "0x4A7C860", VA = "0x184A7DE60", Slot = "8")]
    public void PostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191A token=0x600191A RVA=0x4A7DE60");
    }

    [Token(Token = "0x600191B")]
    [Address(RVA = "0x26CA8E0", Offset = "0x26C92E0", VA = "0x1826CA8E0")]
    private static Vector2Int GetDisplaySize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191B token=0x600191B RVA=0x26CA8E0");
    }

    [Token(Token = "0x600191C")]
    [Address(RVA = "0x4A7DE70", Offset = "0x4A7C870", VA = "0x184A7DE70")]
    private bool IsRenderingToDisplay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191C token=0x600191C RVA=0x4A7DE70");
    }

    [Token(Token = "0x600191D")]
    [Address(RVA = "0x4A7DEA0", Offset = "0x4A7C8A0", VA = "0x184A7DEA0")]
    private void Present()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191D token=0x600191D RVA=0x4A7DEA0");
    }

    [Token(Token = "0x600191E")]
    [Address(RVA = "0x4A7E090", Offset = "0x4A7CA90", VA = "0x184A7E090")]
    private void ApplyViewport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191E token=0x600191E RVA=0x4A7E090");
    }

    [Token(Token = "0x600191F")]
    [Address(RVA = "0x4A7E370", Offset = "0x4A7CD70", VA = "0x184A7E370")]
    private void Detach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600191F token=0x600191F RVA=0x4A7E370");
    }

    [Token(Token = "0x6001920")]
    [Address(RVA = "0x4A7E550", Offset = "0x4A7CF50", VA = "0x184A7E550")]
    static ViewportPresenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001920 token=0x6001920 RVA=0x4A7E550");
    }
}
