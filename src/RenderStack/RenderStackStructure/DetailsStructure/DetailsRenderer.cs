// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.HiZGpuCullingStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x2000305")]
internal sealed class DetailsRenderer : IFeatureRenderer
{
    [Token(Token = "0x400142A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Details _feature;

    [Token(Token = "0x400142B")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x400142C")]
    [FieldOffset(Offset = "0x20")]
    private readonly IHiZCullRequestHost _culling;

    [Token(Token = "0x400142D")]
    [FieldOffset(Offset = "0x28")]
    private readonly CommandBuffer _cmd;

    [Token(Token = "0x400142E")]
    [FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _motionCmd;

    [Token(Token = "0x400142F")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x4001430")]
    [FieldOffset(Offset = "0x40")]
    private readonly RenderTargetIdentifier[] _mrtMotion;

    [Token(Token = "0x4001431")]
    [FieldOffset(Offset = "0x48")]
    private readonly Material _motionComposite;

    [Token(Token = "0x4001432")]
    [FieldOffset(Offset = "0x50")]
    private readonly MaterialPropertyBlock _motionBlock;

    [Token(Token = "0x4001433")]
    [FieldOffset(Offset = "0x58")]
    private readonly float _maxDrawDistance;

    [Token(Token = "0x4001434")]
    [FieldOffset(Offset = "0x5C")]
    private readonly bool _hasMotion;

    [Token(Token = "0x4001435")]
    [FieldOffset(Offset = "0x60")]
    private RenderTexture _motionTarget;

    [Token(Token = "0x4001436")]
    [FieldOffset(Offset = "0x68")]
    private GraphicsBuffer _args;

    [Token(Token = "0x4001437")]
    [FieldOffset(Offset = "0x70")]
    private GraphicsBuffer _visible;

    [Token(Token = "0x4001438")]
    [FieldOffset(Offset = "0x78")]
    private int _visibleCapacity;

    [Token(Token = "0x4001439")]
    [FieldOffset(Offset = "0x80")]
    private DetailCullingRequest _request;

    [Token(Token = "0x400143A")]
    [FieldOffset(Offset = "0x88")]
    private bool _writesShadow;

    [Token(Token = "0x400143B")]
    [FieldOffset(Offset = "0x89")]
    private bool _buffersDirty;

    [Token(Token = "0x400143C")]
    [FieldOffset(Offset = "0x8C")]
    private int _requestVersion;

    [Token(Token = "0x400143D")]
    [FieldOffset(Offset = "0x90")]
    private int _recordedVersion;

    [Token(Token = "0x400143E")]
    [FieldOffset(Offset = "0x94")]
    private int _recordedMotionTargetVersion;

    [Token(Token = "0x400143F")]
    [FieldOffset(Offset = "0x98")]
    private int _motionTargetVersion;

    [Token(Token = "0x4001440")]
    [FieldOffset(Offset = "0x9C")]
    private bool _recorded;

    [Token(Token = "0x4001441")]
    [FieldOffset(Offset = "0x9D")]
    private bool _recordedWithMotion;

    [Token(Token = "0x4001442")]
    [FieldOffset(Offset = "0x9E")]
    private bool _motionRecorded;

    [Token(Token = "0x170007CB")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x6001465")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001465 token=0x6001465 RVA=0x6C36F0"); }
    }

    [Token(Token = "0x170007CC")]
    internal Vector3 CameraPosition
    {
        [Token(Token = "0x6001466")]
        [Address(RVA = "0x4B98FC0", Offset = "0x4B979C0", VA = "0x184B98FC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001466 token=0x6001466 RVA=0x4B98FC0"); }
    }

    [Token(Token = "0x170007CD")]
    internal RenderStackStructure.Data.CameraType CameraType
    {
        [Token(Token = "0x6001467")]
        [Address(RVA = "0x498ADF0", Offset = "0x49897F0", VA = "0x18498ADF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001467 token=0x6001467 RVA=0x498ADF0"); }
    }

    [Token(Token = "0x6001468")]
    [Address(RVA = "0x4B990B0", Offset = "0x4B97AB0", VA = "0x184B990B0")]
    public DetailsRenderer(Details feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001468 token=0x6001468 RVA=0x4B990B0");
    }

    [Token(Token = "0x6001469")]
    [Address(RVA = "0x4B99B60", Offset = "0x4B98560", VA = "0x184B99B60", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001469 token=0x6001469 RVA=0x4B99B60");
    }

    [Token(Token = "0x600146A")]
    [Address(RVA = "0x4B99FB0", Offset = "0x4B989B0", VA = "0x184B99FB0")]
    internal bool TryGetVisibility(out DetailVisibility visibility)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146A token=0x600146A RVA=0x4B99FB0");
    }

    [Token(Token = "0x600146B")]
    [Address(RVA = "0x4B9A050", Offset = "0x4B98A50", VA = "0x184B9A050")]
    internal void SyncCulling(DetailsResources resources, bool isShadowSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146B token=0x600146B RVA=0x4B9A050");
    }

    [Token(Token = "0x600146C")]
    [Address(RVA = "0x4B9A530", Offset = "0x4B98F30", VA = "0x184B9A530", Slot = "5")]
    public void Cull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146C token=0x600146C RVA=0x4B9A530");
    }

    [Token(Token = "0x600146D")]
    [Address(RVA = "0x4B9A560", Offset = "0x4B98F60", VA = "0x184B9A560", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146D token=0x600146D RVA=0x4B9A560");
    }

    [Token(Token = "0x600146E")]
    [Address(RVA = "0x4B9A870", Offset = "0x4B99270", VA = "0x184B9A870")]
    private void RecordDraws(DetailsResources resources, bool motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146E token=0x600146E RVA=0x4B9A870");
    }

    [Token(Token = "0x600146F")]
    [Address(RVA = "0x4B9B080", Offset = "0x4B99A80", VA = "0x184B9B080")]
    private void RecordComposite(bool motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600146F token=0x600146F RVA=0x4B9B080");
    }

    [Token(Token = "0x6001470")]
    [Address(RVA = "0x4B9B260", Offset = "0x4B99C60", VA = "0x184B9B260", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001470 token=0x6001470 RVA=0x4B9B260");
    }

    [Token(Token = "0x6001471")]
    [Address(RVA = "0x4B9B2D0", Offset = "0x4B99CD0", VA = "0x184B9B2D0")]
    private bool EnsureVisibility(in DetailCullingInput input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001471 token=0x6001471 RVA=0x4B9B2D0");
    }

    [Token(Token = "0x6001472")]
    [Address(RVA = "0x4B9B510", Offset = "0x4B99F10", VA = "0x184B9B510")]
    private void ReleaseVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001472 token=0x6001472 RVA=0x4B9B510");
    }

    [Token(Token = "0x6001473")]
    [Address(RVA = "0x4B9B600", Offset = "0x4B9A000", VA = "0x184B9B600")]
    private bool EnsureMotionTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001473 token=0x6001473 RVA=0x4B9B600");
    }

    [Token(Token = "0x6001474")]
    [Address(RVA = "0x4B9BAA0", Offset = "0x4B9A4A0", VA = "0x184B9BAA0")]
    private void ClearRecord()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001474 token=0x6001474 RVA=0x4B9BAA0");
    }

    [Token(Token = "0x6001475")]
    [Address(RVA = "0x4B9BB40", Offset = "0x4B9A540", VA = "0x184B9BB40")]
    private void ClearMotionRecord()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001475 token=0x6001475 RVA=0x4B9BB40");
    }
}
