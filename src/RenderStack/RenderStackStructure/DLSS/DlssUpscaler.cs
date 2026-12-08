// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.TAA;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DLSS;

[Token(Token = "0x2000390")]
public class DlssUpscaler : IUpscaler
{
    [Token(Token = "0x400181B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DlssParamsId;

    [Token(Token = "0x400181C")]
    [FieldOffset(Offset = "0x10")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x400181D")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400181E")]
    [FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x400181F")]
    [FieldOffset(Offset = "0x28")]
    private readonly DlssProfile _profile;

    [Token(Token = "0x4001820")]
    [FieldOffset(Offset = "0x30")]
    private readonly JitterMath _jitterMath;

    [Token(Token = "0x4001821")]
    [FieldOffset(Offset = "0x38")]
    private readonly Camera _camera;

    [Token(Token = "0x4001822")]
    [FieldOffset(Offset = "0x40")]
    private DlssRenderer _renderer;

    [Token(Token = "0x4001823")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget HighResTarget__BackingField;

    [Token(Token = "0x4001824")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly DynamicRenderTarget LowResTarget__BackingField;

    [Token(Token = "0x170008E3")]
    public DynamicRenderTarget HighResTarget
    {
        [Token(Token = "0x600180C")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600180C nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.HighResTarget__BackingField;
        }
    }

    [Token(Token = "0x170008E4")]
    public DynamicRenderTarget LowResTarget
    {
        [Token(Token = "0x600180D")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600180D nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LowResTarget__BackingField;
        }
    }

    [Token(Token = "0x170008E5")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600180E")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180E token=0x600180E RVA=0xB5BC10"); }
    }

    [Token(Token = "0x170008E6")]
    public InjectionPoint InjectionPoint
    {
        [Token(Token = "0x600180F")]
        [Address(RVA = "0x214EFA0", Offset = "0x214D9A0", VA = "0x18214EFA0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180F token=0x600180F RVA=0x214EFA0"); }
    }

    [Token(Token = "0x170008E7")]
    private float MipBias
    {
        [Token(Token = "0x6001810")]
        [Address(RVA = "0x4A707A0", Offset = "0x4A6F1A0", VA = "0x184A707A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001810 token=0x6001810 RVA=0x4A707A0"); }
    }

    [Token(Token = "0x6001811")]
    [Address(RVA = "0x4A70890", Offset = "0x4A6F290", VA = "0x184A70890")]
    public DlssUpscaler(FeatureContext featureContext, DlssProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001811 token=0x6001811 RVA=0x4A70890");
    }

    [Token(Token = "0x6001812")]
    [Address(RVA = "0x4A70E60", Offset = "0x4A6F860", VA = "0x184A70E60", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001812 token=0x6001812 RVA=0x4A70E60");
    }

    [Token(Token = "0x6001813")]
    [Address(RVA = "0x4A70FF0", Offset = "0x4A6F9F0", VA = "0x184A70FF0", Slot = "9")]
    public void PrepareRender(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001813 token=0x6001813 RVA=0x4A70FF0");
    }

    [Token(Token = "0x6001814")]
    [Address(RVA = "0x4A71110", Offset = "0x4A6FB10", VA = "0x184A71110", Slot = "12")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001814 token=0x6001814 RVA=0x4A71110");
    }

    [Token(Token = "0x6001815")]
    [Address(RVA = "0x4A71200", Offset = "0x4A6FC00", VA = "0x184A71200", Slot = "10")]
    public void Render(FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001815 token=0x6001815 RVA=0x4A71200");
    }

    [Token(Token = "0x6001816")]
    [Address(RVA = "0x4A714A0", Offset = "0x4A6FEA0", VA = "0x184A714A0")]
    private DlssRenderer CreateRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001816 token=0x6001816 RVA=0x4A714A0");
    }

    [Token(Token = "0x6001817")]
    [Address(RVA = "0x4A717C0", Offset = "0x4A701C0", VA = "0x184A717C0")]
    static DlssUpscaler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001817 token=0x6001817 RVA=0x4A717C0");
    }
}
