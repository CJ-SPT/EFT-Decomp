// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001EA")]
internal sealed class HiZGpuCullingRenderer : IFeatureRenderer, IHiZCameraCulling, IHiZCullRequestHost
{
    [Token(Token = "0x4000E70")]
    [FieldOffset(Offset = "0x10")]
    private readonly HiZGpuCulling _feature;

    [Token(Token = "0x4000E71")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000E72")]
    [FieldOffset(Offset = "0x20")]
    private readonly HiZGpuCullingPyramid _pyramid;

    [Token(Token = "0x4000E73")]
    [FieldOffset(Offset = "0x28")]
    private readonly HiZGpuCullingPyramidData _pyramidData;

    [Token(Token = "0x4000E74")]
    [FieldOffset(Offset = "0x30")]
    private readonly HiZGpuCullingBuildPass _buildPass;

    [Token(Token = "0x4000E75")]
    [FieldOffset(Offset = "0x38")]
    private readonly HiZGpuCullingCullPass _cullPass;

    [Token(Token = "0x4000E76")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<HiZCullingRequest> _requests;

    [Token(Token = "0x4000E77")]
    [FieldOffset(Offset = "0x48")]
    private readonly List<IHiZCullRequest> _customRequests;

    [Token(Token = "0x4000E78")]
    [FieldOffset(Offset = "0x50")]
    private bool _recorded;

    [Token(Token = "0x4000E79")]
    [FieldOffset(Offset = "0x51")]
    private bool _sizeDirty;

    [Token(Token = "0x4000E7A")]
    [FieldOffset(Offset = "0x52")]
    private bool _disposed;

    [Token(Token = "0x170005C2")]
    internal bool IsAlive
    {
        [Token(Token = "0x6000DC2")]
        [Address(RVA = "0x4B32920", Offset = "0x4B31320", VA = "0x184B32920")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC2 token=0x6000DC2 RVA=0x4B32920"); }
    }

    [Token(Token = "0x170005C3")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6000DC3")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC3 token=0x6000DC3 RVA=0xB5B000"); }
    }

    [Token(Token = "0x6000DC4")]
    [Address(RVA = "0x4B32930", Offset = "0x4B31330", VA = "0x184B32930")]
    public HiZGpuCullingRenderer(HiZGpuCulling feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC4 token=0x6000DC4 RVA=0x4B32930");
    }

    [Token(Token = "0x6000DC5")]
    [Address(RVA = "0x4B33260", Offset = "0x4B31C60", VA = "0x184B33260", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC5 token=0x6000DC5 RVA=0x4B33260");
    }

    [Token(Token = "0x6000DC6")]
    [Address(RVA = "0x24667C0", Offset = "0x24651C0", VA = "0x1824667C0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC6 token=0x6000DC6 RVA=0x24667C0");
    }

    [Token(Token = "0x6000DC7")]
    [Address(RVA = "0x4B335C0", Offset = "0x4B31FC0", VA = "0x184B335C0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC7 token=0x6000DC7 RVA=0x4B335C0");
    }

    [Token(Token = "0x6000DC8")]
    [Address(RVA = "0x4B338C0", Offset = "0x4B322C0", VA = "0x184B338C0")]
    public HiZCullingRequest CreateRequest(in HiZCullingRequestDesc desc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC8 token=0x6000DC8 RVA=0x4B338C0");
    }

    [Token(Token = "0x6000DC9")]
    [Address(RVA = "0x4B33C00", Offset = "0x4B32600", VA = "0x184B33C00")]
    private void ClearRecord()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DC9 token=0x6000DC9 RVA=0x4B33C00");
    }

    [Token(Token = "0x6000DCA")]
    [Address(RVA = "0x4B33D20", Offset = "0x4B32720", VA = "0x184B33D20")]
    private void PrepareFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCA token=0x6000DCA RVA=0x4B33D20");
    }

    [Token(Token = "0x6000DCB")]
    [Address(RVA = "0x4B33F50", Offset = "0x4B32950", VA = "0x184B33F50")]
    private void RecordPasses()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCB token=0x6000DCB RVA=0x4B33F50");
    }

    [Token(Token = "0x6000DCC")]
    [Address(RVA = "0x4B340B0", Offset = "0x4B32AB0", VA = "0x184B340B0", Slot = "10")]
    public void Add(IHiZCullRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCC token=0x6000DCC RVA=0x4B340B0");
    }

    [Token(Token = "0x6000DCD")]
    [Address(RVA = "0x4B34270", Offset = "0x4B32C70", VA = "0x184B34270", Slot = "11")]
    public void Remove(IHiZCullRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCD token=0x6000DCD RVA=0x4B34270");
    }

    [Token(Token = "0x6000DCE")]
    [Address(RVA = "0x4B342F0", Offset = "0x4B32CF0", VA = "0x184B342F0", Slot = "12")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCE token=0x6000DCE RVA=0x4B342F0");
    }

    [Token(Token = "0x6000DCF")]
    [Address(RVA = "0x4B34320", Offset = "0x4B32D20", VA = "0x184B34320")]
    internal void UnregisterRequest(HiZCullingRequest request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DCF token=0x6000DCF RVA=0x4B34320");
    }

    [Token(Token = "0x6000DD0")]
    [Address(RVA = "0x4B342F0", Offset = "0x4B32CF0", VA = "0x184B342F0")]
    internal void InvalidateCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD0 token=0x6000DD0 RVA=0x4B342F0");
    }

    [Token(Token = "0x6000DD1")]
    [Address(RVA = "0x4B343A0", Offset = "0x4B32DA0", VA = "0x184B343A0")]
    private void DisposeRequests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD1 token=0x6000DD1 RVA=0x4B343A0");
    }

    [Token(Token = "0x6000DD2")]
    [Address(RVA = "0x4B34590", Offset = "0x4B32F90", VA = "0x184B34590", Slot = "9")]
    private HiZCullingRequest RenderStackStructure_002EHiZGpuCullingStructure_002EIHiZCameraCulling_002ECreateRequest(
        in HiZCullingRequestDesc desc
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD2 token=0x6000DD2 RVA=0x4B34590");
    }
}
