// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002224")]
internal sealed class ParticleRenderTargetHandler
{
    [Token(Token = "0x400C451")]
    [FieldOffset(Offset = "0x10")]
    private readonly IndirectParticlesProfile _profile;

    [Token(Token = "0x400C452")]
    [FieldOffset(Offset = "0x18")]
    private int _width;

    [Token(Token = "0x400C453")]
    [FieldOffset(Offset = "0x1C")]
    private int _height;

    [Token(Token = "0x400C454")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture _depthPrepassTarget;

    [Token(Token = "0x400C455")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture _depthMinMaxTarget;

    [Token(Token = "0x400C456")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture _accumulationTarget;

    [Token(Token = "0x400C457")]
    [FieldOffset(Offset = "0x38")]
    private RenderTexture _revealTarget;

    [Token(Token = "0x400C458")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private readonly RenderTargetIdentifier[] ColorTargets__BackingField;

    [Token(Token = "0x17001F74")]
    public int Width
    {
        [Token(Token = "0x600DBD0")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x0600DBD0 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._width;
        }
    }

    [Token(Token = "0x17001F75")]
    public int Height
    {
        [Token(Token = "0x600DBD1")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x0600DBD1 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._height;
        }
    }

    [Token(Token = "0x17001F76")]
    public RenderTexture DepthPrepassTarget
    {
        [Token(Token = "0x600DBD2")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600DBD2 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthPrepassTarget;
        }
    }

    [Token(Token = "0x17001F77")]
    public RenderTexture DepthMinMaxTarget
    {
        [Token(Token = "0x600DBD3")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DBD3 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthMinMaxTarget;
        }
    }

    [Token(Token = "0x17001F78")]
    public RenderTexture AccumulationTarget
    {
        [Token(Token = "0x600DBD4")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600DBD4 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._accumulationTarget;
        }
    }

    [Token(Token = "0x17001F79")]
    public RenderTexture RevealTarget
    {
        [Token(Token = "0x600DBD5")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600DBD5 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._revealTarget;
        }
    }

    [Token(Token = "0x17001F7A")]
    public bool IsAllocated
    {
        [Token(Token = "0x600DBD6")]
        [Address(RVA = "0xBF1660", Offset = "0xBF0060", VA = "0x180BF1660")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBD6 token=0x600DBD6 RVA=0xBF1660"); }
    }

    [Token(Token = "0x17001F7B")]
    public RenderTargetIdentifier[] ColorTargets
    {
        [Token(Token = "0x600DBD7")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600DBD7 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ColorTargets__BackingField;
        }
    }

    [Token(Token = "0x600DBD8")]
    [Address(RVA = "0xBF1920", Offset = "0xBF0320", VA = "0x180BF1920")]
    public ParticleRenderTargetHandler(IndirectParticlesProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBD8 token=0x600DBD8 RVA=0xBF1920");
    }

    [Token(Token = "0x600DBD9")]
    [Address(RVA = "0xBF1A20", Offset = "0xBF0420", VA = "0x180BF1A20")]
    public ParticleRenderTargetSize ResizeFor(Camera camera, SSAA ssaa)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBD9 token=0x600DBD9 RVA=0xBF1A20");
    }

    [Token(Token = "0x600DBDA")]
    [Address(RVA = "0xBF1A70", Offset = "0xBF0470", VA = "0x180BF1A70")]
    public void Ensure(int width, int height)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBDA token=0x600DBDA RVA=0xBF1A70");
    }

    [Token(Token = "0x600DBDB")]
    [Address(RVA = "0xBF1D60", Offset = "0xBF0760", VA = "0x180BF1D60")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBDB token=0x600DBDB RVA=0xBF1D60");
    }

    [Token(Token = "0x600DBDC")]
    [Address(RVA = "0xBF1DF0", Offset = "0xBF07F0", VA = "0x180BF1DF0")]
    private ParticleRenderTargetSize CalculateSize(Camera camera, SSAA ssaa)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBDC token=0x600DBDC RVA=0xBF1DF0");
    }

    [Token(Token = "0x600DBDD")]
    [Address(RVA = "0xBF21F0", Offset = "0xBF0BF0", VA = "0x180BF21F0")]
    private static RenderTexture CreateTexture(
        int width,
        int height,
        int depth,
        RenderTextureFormat format,
        FilterMode filterMode,
        bool randomWrite
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBDD token=0x600DBDD RVA=0xBF21F0");
    }

    [Token(Token = "0x600DBDE")]
    [Address(RVA = "0xBF2340", Offset = "0xBF0D40", VA = "0x180BF2340")]
    private static float GetRenderScale(IndirectParticlesProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBDE token=0x600DBDE RVA=0xBF2340");
    }

    [Token(Token = "0x600DBDF")]
    [Address(RVA = "0xBF2490", Offset = "0xBF0E90", VA = "0x180BF2490")]
    private static EParticleRenderScale RenderScaleByTextureQuality(int textureQuality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBDF token=0x600DBDF RVA=0xBF2490");
    }

    [Token(Token = "0x600DBE0")]
    [Address(RVA = "0xBF24B0", Offset = "0xBF0EB0", VA = "0x180BF24B0")]
    private static void Release(ref RenderTexture renderTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBE0 token=0x600DBE0 RVA=0xBF24B0");
    }
}
