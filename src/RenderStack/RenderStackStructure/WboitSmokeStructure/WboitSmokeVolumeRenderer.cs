// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F8")]
internal sealed class WboitSmokeVolumeRenderer
{
    [Token(Token = "0x40007A7")]
    private const string DEPTH_PREPASS_MARKER = "Depth Prepass";

    [Token(Token = "0x40007A8")]
    private const string CULLING_PASS_PARKER = "Culling Pass";

    [Token(Token = "0x40007A9")]
    private const string DEPTH_MINMAX_PASS_MARKER = "Depth MinMax Pass";

    [Token(Token = "0x40007AA")]
    private const string ACCUMULATION_PASS_MARKER = "Accumulation Pass";

    [Token(Token = "0x40007AB")]
    private const int DEPTH_PREPASS = 0;

    [Token(Token = "0x40007AC")]
    private const int ACCUMULATION_PASS = 1;

    [Token(Token = "0x40007AD")]
    private const int DEPTH_THREAD_GROUP_SIZE = 64;

    [Token(Token = "0x40007AE")]
    private const int DEPTH_MINMAX_THREAD_GROUP_SIZE = 8;

    [Token(Token = "0x40007AF")]
    [FieldOffset(Offset = "0x10")]
    private readonly WboitSmoke _smoke;

    [Token(Token = "0x40007B0")]
    [FieldOffset(Offset = "0x18")]
    private readonly WboitSmokeVolume _volume;

    [Token(Token = "0x40007B1")]
    [FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _context;

    [Token(Token = "0x40007B2")]
    [FieldOffset(Offset = "0x28")]
    private readonly WboitSmokeProfile _profile;

    [Token(Token = "0x40007B3")]
    [FieldOffset(Offset = "0x30")]
    private readonly WboitSmokeSettings _settings;

    [Token(Token = "0x40007B4")]
    [FieldOffset(Offset = "0x38")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x40007B5")]
    [FieldOffset(Offset = "0x40")]
    private readonly WboitBuffer _buffers;

    [Token(Token = "0x40007B6")]
    [FieldOffset(Offset = "0x48")]
    private readonly WboitTargetHandler _targets;

    [Token(Token = "0x40007B7")]
    [FieldOffset(Offset = "0x50")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x40007B8")]
    [FieldOffset(Offset = "0x58")]
    private readonly Plane[] _frustumPlanes;

    [Token(Token = "0x40007B9")]
    [FieldOffset(Offset = "0x60")]
    private readonly int _cullingKernel;

    [Token(Token = "0x40007BA")]
    [FieldOffset(Offset = "0x64")]
    private readonly int _depthMinMaxKernel;

    [Token(Token = "0x40007BB")]
    [FieldOffset(Offset = "0x68")]
    private int _uploadedDataVersion;

    [Token(Token = "0x60006C5")]
    [Address(RVA = "0x4ABD350", Offset = "0x4ABBD50", VA = "0x184ABD350")]
    public WboitSmokeVolumeRenderer(WboitSmoke smoke, WboitSmokeVolume volume, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C5 token=0x60006C5 RVA=0x4ABD350");
    }

    [Token(Token = "0x60006C6")]
    [Address(RVA = "0x4ABDB80", Offset = "0x4ABC580", VA = "0x184ABDB80")]
    public void ClearFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C6 token=0x60006C6 RVA=0x4ABDB80");
    }

    [Token(Token = "0x60006C7")]
    [Address(RVA = "0x4ABDC60", Offset = "0x4ABC660", VA = "0x184ABDC60")]
    public void Cull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C7 token=0x60006C7 RVA=0x4ABDC60");
    }

    [Token(Token = "0x60006C8")]
    [Address(RVA = "0x4ABDCE0", Offset = "0x4ABC6E0", VA = "0x184ABDCE0")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C8 token=0x60006C8 RVA=0x4ABDCE0");
    }

    [Token(Token = "0x60006C9")]
    [Address(RVA = "0x4ABDE10", Offset = "0x4ABC810", VA = "0x184ABDE10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006C9 token=0x60006C9 RVA=0x4ABDE10");
    }

    [Token(Token = "0x60006CA")]
    [Address(RVA = "0x4ABDEC0", Offset = "0x4ABC8C0", VA = "0x184ABDEC0")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CA token=0x60006CA RVA=0x4ABDEC0");
    }

    [Token(Token = "0x60006CB")]
    [Address(RVA = "0x4ABDEE0", Offset = "0x4ABC8E0", VA = "0x184ABDEE0")]
    private void SyncParticles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CB token=0x60006CB RVA=0x4ABDEE0");
    }

    [Token(Token = "0x60006CC")]
    [Address(RVA = "0x4ABE070", Offset = "0x4ABCA70", VA = "0x184ABE070")]
    private bool CanRender(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CC token=0x60006CC RVA=0x4ABE070");
    }

    [Token(Token = "0x60006CD")]
    [Address(RVA = "0x4ABE5C0", Offset = "0x4ABCFC0", VA = "0x184ABE5C0")]
    private bool IsVisibleFromCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CD token=0x60006CD RVA=0x4ABE5C0");
    }

    [Token(Token = "0x60006CE")]
    [Address(RVA = "0x4ABE780", Offset = "0x4ABD180", VA = "0x184ABE780")]
    private void DepthPrepassPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CE token=0x60006CE RVA=0x4ABE780");
    }

    [Token(Token = "0x60006CF")]
    [Address(RVA = "0x4ABEB30", Offset = "0x4ABD530", VA = "0x184ABEB30")]
    private void CullingPass(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006CF token=0x60006CF RVA=0x4ABEB30");
    }

    [Token(Token = "0x60006D0")]
    [Address(RVA = "0x4ABFCB0", Offset = "0x4ABE6B0", VA = "0x184ABFCB0")]
    private void DepthMinMaxPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D0 token=0x60006D0 RVA=0x4ABFCB0");
    }

    [Token(Token = "0x60006D1")]
    [Address(RVA = "0x4AC0420", Offset = "0x4ABEE20", VA = "0x184AC0420")]
    private void AccumulationPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D1 token=0x60006D1 RVA=0x4AC0420");
    }

    [Token(Token = "0x60006D2")]
    [Address(RVA = "0x4AC08A0", Offset = "0x4ABF2A0", VA = "0x184AC08A0")]
    private void ApplyAccumulationProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D2 token=0x60006D2 RVA=0x4AC08A0");
    }

    [Token(Token = "0x60006D3")]
    [Address(RVA = "0x4AC1350", Offset = "0x4ABFD50", VA = "0x184AC1350")]
    private void ApplyParticleAnimationProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D3 token=0x60006D3 RVA=0x4AC1350");
    }

    [Token(Token = "0x60006D4")]
    [Address(RVA = "0x4AC1820", Offset = "0x4AC0220", VA = "0x184AC1820")]
    private float GetMaxDistance(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D4 token=0x60006D4 RVA=0x4AC1820");
    }

    [Token(Token = "0x60006D5")]
    [Address(RVA = "0x4AC1A70", Offset = "0x4AC0470", VA = "0x184AC1A70")]
    private float GetRenderTargetScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006D5 token=0x60006D5 RVA=0x4AC1A70");
    }
}
