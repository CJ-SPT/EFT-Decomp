// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RenderStackStructure.DLSS;

[Token(Token = "0x200038F")]
public class DlssRenderer
{
    [Token(Token = "0x400180E")]
    private const int MotionAndDepthPass = 0;

    [Token(Token = "0x400180F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int DataSize;

    [Token(Token = "0x4001810")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4001811")]
    [FieldOffset(Offset = "0x18")]
    private readonly RenderTexture _source;

    [Token(Token = "0x4001812")]
    [FieldOffset(Offset = "0x20")]
    private readonly RenderTexture _destination;

    [Token(Token = "0x4001813")]
    [FieldOffset(Offset = "0x28")]
    private readonly RenderTargetIdentifier[] _inputs;

    [Token(Token = "0x4001814")]
    [FieldOffset(Offset = "0x30")]
    private readonly IntPtr _slots;

    [Token(Token = "0x4001815")]
    [FieldOffset(Offset = "0x38")]
    private readonly int _slotCount;

    [Token(Token = "0x4001816")]
    [FieldOffset(Offset = "0x3C")]
    private readonly int _handle;

    [Token(Token = "0x4001817")]
    [FieldOffset(Offset = "0x40")]
    private RenderTexture _motionVectors;

    [Token(Token = "0x4001818")]
    [FieldOffset(Offset = "0x48")]
    private RenderTexture _depth;

    [Token(Token = "0x4001819")]
    [FieldOffset(Offset = "0x50")]
    private DlssEvaluateData _data;

    [Token(Token = "0x400181A")]
    [FieldOffset(Offset = "0x90")]
    private int _frame;

    [Token(Token = "0x170008E1")]
    private bool IsValid
    {
        [Token(Token = "0x6001803")]
        [Address(RVA = "0x4A6F540", Offset = "0x4A6DF40", VA = "0x184A6F540")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001803 token=0x6001803 RVA=0x4A6F540"); }
    }

    [Token(Token = "0x170008E2")]
    private bool CanEvaluate
    {
        [Token(Token = "0x6001804")]
        [Address(RVA = "0x4A6F550", Offset = "0x4A6DF50", VA = "0x184A6F550")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001804 token=0x6001804 RVA=0x4A6F550"); }
    }

    [Token(Token = "0x6001805")]
    [Address(RVA = "0x4A6F5E0", Offset = "0x4A6DFE0", VA = "0x184A6F5E0")]
    public DlssRenderer(Material material, RenderTexture source, RenderTexture destination, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001805 token=0x6001805 RVA=0x4A6F5E0");
    }

    [Token(Token = "0x6001806")]
    [Address(RVA = "0x4A6FC70", Offset = "0x4A6E670", VA = "0x184A6FC70")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001806 token=0x6001806 RVA=0x4A6FC70");
    }

    [Token(Token = "0x6001807")]
    [Address(RVA = "0x4A6FE20", Offset = "0x4A6E820", VA = "0x184A6FE20")]
    public void Execute(CommandBuffer commandBuffer, Vector2 jitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001807 token=0x6001807 RVA=0x4A6FE20");
    }

    [Token(Token = "0x6001808")]
    [Address(RVA = "0x4A6FF50", Offset = "0x4A6E950", VA = "0x184A6FF50")]
    private void Evaluate(CommandBuffer commandBuffer, Vector2 jitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001808 token=0x6001808 RVA=0x4A6FF50");
    }

    [Token(Token = "0x6001809")]
    [Address(RVA = "0x4A70370", Offset = "0x4A6ED70", VA = "0x184A70370")]
    private IntPtr WriteData(Vector2 jitter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001809 token=0x6001809 RVA=0x4A70370");
    }

    [Token(Token = "0x600180A")]
    [Address(RVA = "0x4A70530", Offset = "0x4A6EF30", VA = "0x184A70530")]
    private static RenderTexture CreateInput(RenderTexture source, GraphicsFormat format, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180A token=0x600180A RVA=0x4A70530");
    }

    [Token(Token = "0x600180B")]
    [Address(RVA = "0x4A70690", Offset = "0x4A6F090", VA = "0x184A70690")]
    static DlssRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600180B token=0x600180B RVA=0x4A70690");
    }
}
