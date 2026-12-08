// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.CloudsStructure.CloudSystem;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.CloudsStructure.Rendering;

[Token(Token = "0x2000352")]
public class CloudFeatureRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001644")]
    [FieldOffset(Offset = "0x10")]
    private readonly Clouds _clouds;

    [Token(Token = "0x4001645")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4001646")]
    [FieldOffset(Offset = "0x20")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4001647")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _cloudBuffer;

    [Token(Token = "0x4001648")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _shadowBuffer;

    [Token(Token = "0x4001649")]
    [FieldOffset(Offset = "0x38")]
    private CloudCameraState _state;

    [Token(Token = "0x400164A")]
    [FieldOffset(Offset = "0xD8")]
    private bool _recorded;

    [Token(Token = "0x17000840")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001668")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001668 token=0x6001668 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x17000841")]
    private bool BakesShadows
    {
        [Token(Token = "0x6001669")]
        [Address(RVA = "0x4A4EB70", Offset = "0x4A4D570", VA = "0x184A4EB70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001669 token=0x6001669 RVA=0x4A4EB70"); }
    }

    [Token(Token = "0x600166A")]
    [Address(RVA = "0x4A4EC00", Offset = "0x4A4D600", VA = "0x184A4EC00")]
    public CloudFeatureRenderer(Clouds clouds, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166A token=0x600166A RVA=0x4A4EC00");
    }

    [Token(Token = "0x600166B")]
    [Address(RVA = "0x4A4F050", Offset = "0x4A4DA50", VA = "0x184A4F050", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166B token=0x600166B RVA=0x4A4F050");
    }

    [Token(Token = "0x600166C")]
    [Address(RVA = "0x4A4F170", Offset = "0x4A4DB70", VA = "0x184A4F170", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166C token=0x600166C RVA=0x4A4F170");
    }

    [Token(Token = "0x600166D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166D token=0x600166D RVA=0x6C2000");
    }

    [Token(Token = "0x600166E")]
    [Address(RVA = "0x4A4F720", Offset = "0x4A4E120", VA = "0x184A4F720")]
    private void RecordShadows()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166E token=0x600166E RVA=0x4A4F720");
    }

    [Token(Token = "0x600166F")]
    [Address(RVA = "0x4A4F7D0", Offset = "0x4A4E1D0", VA = "0x184A4F7D0")]
    private void ClearRecordedCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600166F token=0x600166F RVA=0x4A4F7D0");
    }

    [Token(Token = "0x6001670")]
    [Address(RVA = "0x4A4F8D0", Offset = "0x4A4E2D0", VA = "0x184A4F8D0")]
    private void RecordCloudDraw(CommandBuffer cmd, CloudCameraState cameraState, CloudsResources resources)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001670 token=0x6001670 RVA=0x4A4F8D0");
    }
}
