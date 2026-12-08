// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F9")]
public sealed class WboitTargetHandler
{
    [Token(Token = "0x40007BC")]
    [FieldOffset(Offset = "0x10")]
    private readonly WboitSmokeProfile _profile;

    [Token(Token = "0x40007BD")]
    [FieldOffset(Offset = "0x18")]
    private int _width;

    [Token(Token = "0x40007BE")]
    [FieldOffset(Offset = "0x1C")]
    private int _height;

    [Token(Token = "0x40007BF")]
    [FieldOffset(Offset = "0x20")]
    private int _sourceWidth;

    [Token(Token = "0x40007C0")]
    [FieldOffset(Offset = "0x24")]
    private int _sourceHeight;

    [Token(Token = "0x40007C1")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _depthPrepassTarget;

    [Token(Token = "0x40007C2")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _depthMinMaxTarget;

    [Token(Token = "0x40007C3")]
    [FieldOffset(Offset = "0x38")]
    private RenderTexture _accumulationTarget;

    [Token(Token = "0x40007C4")]
    [FieldOffset(Offset = "0x40")]
    private RenderTexture _revealTarget;

    [Token(Token = "0x40007C5")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly RenderTargetIdentifier[] ColorTargets__BackingField;

    [Token(Token = "0x170002F1")]
    public int Width
    {
        [Token(Token = "0x60006D6")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060006D6 nativeRVA=0x78F5F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._width;
        }
    }

    [Token(Token = "0x170002F2")]
    public int Height
    {
        [Token(Token = "0x60006D7")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x060006D7 nativeRVA=0x7DDD20.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._height;
        }
    }

    [Token(Token = "0x170002F3")]
    public int SourceWidth
    {
        [Token(Token = "0x60006D8")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x060006D8 nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sourceWidth;
        }
    }

    [Token(Token = "0x170002F4")]
    public int SourceHeight
    {
        [Token(Token = "0x60006D9")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x060006D9 nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._sourceHeight;
        }
    }

    [Token(Token = "0x170002F5")]
    public RenderTexture DepthPrepassTarget
    {
        [Token(Token = "0x60006DA")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060006DA nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthPrepassTarget;
        }
    }

    [Token(Token = "0x170002F6")]
    public RenderTexture DepthMinMaxTarget
    {
        [Token(Token = "0x60006DB")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060006DB nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthMinMaxTarget;
        }
    }

    [Token(Token = "0x170002F7")]
    public RenderTexture AccumulationTarget
    {
        [Token(Token = "0x60006DC")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x060006DC nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._accumulationTarget;
        }
    }

    [Token(Token = "0x170002F8")]
    public RenderTexture RevealTarget
    {
        [Token(Token = "0x60006DD")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060006DD nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._revealTarget;
        }
    }

    [Token(Token = "0x170002F9")]
    public RenderTargetIdentifier[] ColorTargets
    {
        [Token(Token = "0x60006DE")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060006DE nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.ColorTargets__BackingField;
        }
    }

    [Token(Token = "0x170002FA")]
    private bool IsAllocated
    {
        [Token(Token = "0x60006DF")]
        [Address(RVA = "0x4AC1AA0", Offset = "0x4AC04A0", VA = "0x184AC1AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006DF token=0x60006DF RVA=0x4AC1AA0"); }
    }

    [Token(Token = "0x60006E0")]
    [Address(RVA = "0x4AC1D60", Offset = "0x4AC0760", VA = "0x184AC1D60")]
    public WboitTargetHandler(WboitSmokeProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E0 token=0x60006E0 RVA=0x4AC1D60");
    }

    [Token(Token = "0x60006E1")]
    [Address(RVA = "0x4AC1E60", Offset = "0x4AC0860", VA = "0x184AC1E60")]
    public void ResizeFor(int sourceWidth, int sourceHeight, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E1 token=0x60006E1 RVA=0x4AC1E60");
    }

    [Token(Token = "0x60006E2")]
    [Address(RVA = "0x4AC21C0", Offset = "0x4AC0BC0", VA = "0x184AC21C0")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E2 token=0x60006E2 RVA=0x4AC21C0");
    }

    [Token(Token = "0x60006E3")]
    [Address(RVA = "0x4AC2250", Offset = "0x4AC0C50", VA = "0x184AC2250")]
    private static RenderTexture CreateTexture(
        int width,
        int height,
        int depth,
        RenderTextureFormat format,
        FilterMode filterMode,
        bool randomWrite
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E3 token=0x60006E3 RVA=0x4AC2250");
    }

    [Token(Token = "0x60006E4")]
    [Address(RVA = "0x4AC23A0", Offset = "0x4AC0DA0", VA = "0x184AC23A0")]
    private static void Release(ref RenderTexture texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006E4 token=0x60006E4 RVA=0x4AC23A0");
    }
}
