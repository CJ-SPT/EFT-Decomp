// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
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
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600190D token=0x600190D RVA=0x4A7CC50"); }
    }

    [Token(Token = "0x600190E")]
    [Address(RVA = "0x4A7CDE0", Offset = "0x4A7B7E0", VA = "0x184A7CDE0")]
    public SupersamplingPresenter(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600190E token=0x600190E RVA=0x4A7CDE0");
    }

    [Token(Token = "0x600190F")]
    [Address(RVA = "0x4A7CF00", Offset = "0x4A7B900", VA = "0x184A7CF00")]
    public static bool IsRequired(IUpscaler upscaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600190F token=0x600190F RVA=0x4A7CF00");
    }

    [Token(Token = "0x6001910")]
    [Address(RVA = "0x4A7D060", Offset = "0x4A7BA60", VA = "0x184A7D060", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001910 token=0x6001910 RVA=0x4A7D060");
    }

    [Token(Token = "0x6001911")]
    [Address(RVA = "0x4A7D200", Offset = "0x4A7BC00", VA = "0x184A7D200", Slot = "6")]
    public void SetUpscaler(IUpscaler upscaler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001911 token=0x6001911 RVA=0x4A7D200");
    }

    [Token(Token = "0x6001912")]
    [Address(RVA = "0x4A7D680", Offset = "0x4A7C080", VA = "0x184A7D680", Slot = "7")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001912 token=0x6001912 RVA=0x4A7D680");
    }

    [Token(Token = "0x6001913")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void PostRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001913 token=0x6001913 RVA=0x6C2000");
    }

    [Token(Token = "0x6001914")]
    [Address(RVA = "0x4A7D820", Offset = "0x4A7C220", VA = "0x184A7D820")]
    private void Detach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001914 token=0x6001914 RVA=0x4A7D820");
    }
}
