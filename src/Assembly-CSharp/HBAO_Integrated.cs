// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000DAC")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/HBAO Integrated")]
[RequireComponent(typeof(Camera))]
public class HBAO_Integrated : HBAO_Core
{
    [Token(Token = "0x400532B")]
    [FieldOffset(Offset = "0xF0")]
    private CommandBuffer _hbaoCommandBuffer;

    [Token(Token = "0x400532C")]
    [FieldOffset(Offset = "0xF8")]
    private IntegrationStage _integrationStage;

    [Token(Token = "0x400532D")]
    [FieldOffset(Offset = "0xFC")]
    private Resolution _resolution;

    [Token(Token = "0x400532E")]
    [FieldOffset(Offset = "0x100")]
    private DisplayMode _displayMode;

    [Token(Token = "0x400532F")]
    [FieldOffset(Offset = "0x104")]
    private RenderingPath _renderingPath;

    [Token(Token = "0x4005330")]
    [FieldOffset(Offset = "0x108")]
    private bool _hdr;

    [Token(Token = "0x4005331")]
    [FieldOffset(Offset = "0x10C")]
    private int _width;

    [Token(Token = "0x4005332")]
    [FieldOffset(Offset = "0x110")]
    private int _height;

    [Token(Token = "0x4005333")]
    [FieldOffset(Offset = "0x114")]
    private Quality _aoQuality;

    [Token(Token = "0x4005334")]
    [FieldOffset(Offset = "0x118")]
    private Deinterleaving _deinterleaving;

    [Token(Token = "0x4005335")]
    [FieldOffset(Offset = "0x11C")]
    private bool _useMultiBounce;

    [Token(Token = "0x4005336")]
    [FieldOffset(Offset = "0x11D")]
    private bool _colorBleedingEnabled;

    [Token(Token = "0x4005337")]
    [FieldOffset(Offset = "0x120")]
    private Blur _blurAmount;

    [Token(Token = "0x4005338")]
    [FieldOffset(Offset = "0x124")]
    private bool _prepareInitialCommandBuffer;

    [Token(Token = "0x6005D58")]
    [Address(RVA = "0x1FB37F0", Offset = "0x1FB21F0", VA = "0x181FB37F0", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D58 token=0x6005D58 RVA=0x1FB37F0");
    }

    [Token(Token = "0x6005D59")]
    [Address(RVA = "0x1FB3920", Offset = "0x1FB2320", VA = "0x181FB3920", Slot = "6")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D59 token=0x6005D59 RVA=0x1FB3920");
    }

    [Token(Token = "0x6005D5A")]
    [Address(RVA = "0x1FB3940", Offset = "0x1FB2340", VA = "0x181FB3940", Slot = "8")]
    protected override void CheckParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D5A token=0x6005D5A RVA=0x1FB3940");
    }

    [Token(Token = "0x6005D5B")]
    [Address(RVA = "0x1FB3A70", Offset = "0x1FB2470", VA = "0x181FB3A70")]
    private void OnPreRender()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D5B token=0x6005D5B RVA=0x1FB3A70");
    }

    [Token(Token = "0x6005D5C")]
    [Address(RVA = "0x1FB3FB0", Offset = "0x1FB29B0", VA = "0x181FB3FB0")]
    private void PrepareCommandBufferHBAO(CameraEvent cameraEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D5C token=0x6005D5C RVA=0x1FB3FB0");
    }

    [Token(Token = "0x6005D5D")]
    [Address(RVA = "0x1FB4700", Offset = "0x1FB3100", VA = "0x181FB4700")]
    private void PrepareCommandBufferHBAODeinterleaved2x(CameraEvent cameraEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D5D token=0x6005D5D RVA=0x1FB4700");
    }

    [Token(Token = "0x6005D5E")]
    [Address(RVA = "0x1FB5D70", Offset = "0x1FB4770", VA = "0x181FB5D70")]
    private void PrepareCommandBufferHBAODeinterleaved4x(CameraEvent cameraEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D5E token=0x6005D5E RVA=0x1FB5D70");
    }

    [Token(Token = "0x6005D5F")]
    [Address(RVA = "0x1FB72B0", Offset = "0x1FB5CB0", VA = "0x181FB72B0")]
    private void RenderHBAO(CameraEvent cameraEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D5F token=0x6005D5F RVA=0x1FB72B0");
    }

    [Token(Token = "0x6005D60")]
    [Address(RVA = "0x1FB9750", Offset = "0x1FB8150", VA = "0x181FB9750")]
    private void ClearCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D60 token=0x6005D60 RVA=0x1FB9750");
    }

    [Token(Token = "0x6005D61")]
    [Address(RVA = "0x1FB9900", Offset = "0x1FB8300", VA = "0x181FB9900")]
    private CameraEvent GetCameraEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D61 token=0x6005D61 RVA=0x1FB9900");
    }

    [Token(Token = "0x6005D62")]
    [Address(RVA = "0x1FB9950", Offset = "0x1FB8350", VA = "0x181FB9950")]
    public HBAO_Integrated()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D62 token=0x6005D62 RVA=0x1FB9950");
    }
}
