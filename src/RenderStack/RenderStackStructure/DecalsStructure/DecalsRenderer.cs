// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DecalsStructure;

[Token(Token = "0x2000323")]
public class DecalsRenderer : IFeatureRenderer
{
    [Token(Token = "0x4001504")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly ProfilerMarker RenderMarker;

    [Token(Token = "0x4001505")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly int ScreenCullingId;

    [Token(Token = "0x4001506")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static readonly int NormalsId;

    [Token(Token = "0x4001507")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x4001508")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Decals _feature;

    [Token(Token = "0x4001509")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x400150A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private readonly Action<DecalsRenderer> _onDispose;

    [Token(Token = "0x400150B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x400150C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private int _recordedCommandVersion;

    [Token(Token = "0x400150D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    private bool _disposed;

    [Token(Token = "0x170007EF")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600150A")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150A token=0x600150A RVA=0xB5B000"); }
    }

    [Token(Token = "0x600150B")]
    [Address(RVA = "0x4A34460", Offset = "0x4A32E60", VA = "0x184A34460")]
    public DecalsRenderer(Decals feature, FeatureContext featureContext, [Optional] Action<DecalsRenderer> onDispose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150B token=0x600150B RVA=0x4A34460");
    }

    [Token(Token = "0x600150C")]
    [Address(RVA = "0x4A34880", Offset = "0x4A33280", VA = "0x184A34880", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150C token=0x600150C RVA=0x4A34880");
    }

    [Token(Token = "0x600150D")]
    [Address(RVA = "0x4A34910", Offset = "0x4A33310", VA = "0x184A34910")]
    public void Invalidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150D token=0x600150D RVA=0x4A34910");
    }

    [Token(Token = "0x600150E")]
    [Address(RVA = "0x4A349A0", Offset = "0x4A333A0", VA = "0x184A349A0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150E token=0x600150E RVA=0x4A349A0");
    }

    [Token(Token = "0x600150F")]
    [Address(RVA = "0x4A35330", Offset = "0x4A33D30", VA = "0x184A35330", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600150F token=0x600150F RVA=0x4A35330");
    }

    [Token(Token = "0x6001510")]
    [Address(RVA = "0x4A35340", Offset = "0x4A33D40", VA = "0x184A35340")]
    private static RenderTextureDescriptor CreateNormalsDescriptor(RenderTextureDescriptor source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001510 token=0x6001510 RVA=0x4A35340");
    }

    [Token(Token = "0x6001511")]
    [Address(RVA = "0x4A353B0", Offset = "0x4A33DB0", VA = "0x184A353B0")]
    static DecalsRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001511 token=0x6001511 RVA=0x4A353B0");
    }
}
