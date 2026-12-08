// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D97")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/HBAO")]
[RequireComponent(typeof(Camera))]
public class HBAO : HBAO_Core
{
    [Token(Token = "0x4005269")]
    [FieldOffset(Offset = "0xF0")]
    private RenderTexture[] _mrtTexDepth;

    [Token(Token = "0x400526A")]
    [FieldOffset(Offset = "0xF8")]
    private RenderTexture[] _mrtTexNrm;

    [Token(Token = "0x400526B")]
    [FieldOffset(Offset = "0x100")]
    private RenderTexture[] _mrtTexAO;

    [Token(Token = "0x400526C")]
    [FieldOffset(Offset = "0x108")]
    private RenderBuffer[][] _mrtRB;

    [Token(Token = "0x400526D")]
    [FieldOffset(Offset = "0x110")]
    private RenderBuffer[][] _mrtRBNrm;

    [Token(Token = "0x400526E")]
    [FieldOffset(Offset = "0x118")]
    private RenderTexture _downsampledRT;

    [Token(Token = "0x400526F")]
    [FieldOffset(Offset = "0x120")]
    private RenderTexture _mainRT;

    [Token(Token = "0x4005270")]
    [FieldOffset(Offset = "0x128")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x4005271")]
    [FieldOffset(Offset = "0x130")]
    public bool useTriangleBlit;

    [Token(Token = "0x6005D2A")]
    [Address(RVA = "0x1FAAB30", Offset = "0x1FA9530", VA = "0x181FAAB30", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D2A token=0x6005D2A RVA=0x1FAAB30");
    }

    [Token(Token = "0x6005D2B")]
    [Address(RVA = "0x1FAAC60", Offset = "0x1FA9660", VA = "0x181FAAC60", Slot = "6")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D2B token=0x6005D2B RVA=0x1FAAC60");
    }

    [Token(Token = "0x6005D2C")]
    [Address(RVA = "0x1FAAEF0", Offset = "0x1FA98F0", VA = "0x181FAAEF0")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D2C token=0x6005D2C RVA=0x1FAAEF0");
    }

    [Token(Token = "0x6005D2D")]
    [Address(RVA = "0x1FAB1F0", Offset = "0x1FA9BF0", VA = "0x181FAB1F0")]
    private bool IsRenderTextureNeedResize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D2D token=0x6005D2D RVA=0x1FAB1F0");
    }

    [Token(Token = "0x6005D2E")]
    [Address(RVA = "0x1FAB470", Offset = "0x1FA9E70", VA = "0x181FAB470")]
    private void RecreateRTs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D2E token=0x6005D2E RVA=0x1FAB470");
    }

    [Token(Token = "0x6005D2F")]
    [Address(RVA = "0x1FAB850", Offset = "0x1FAA250", VA = "0x181FAB850")]
    private void RenderHBAO(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D2F token=0x6005D2F RVA=0x1FAB850");
    }

    [Token(Token = "0x6005D30")]
    [Address(RVA = "0x1FAC110", Offset = "0x1FAAB10", VA = "0x181FAC110")]
    private void RenderHBAODeinterleaved2x(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D30 token=0x6005D30 RVA=0x1FAC110");
    }

    [Token(Token = "0x6005D31")]
    [Address(RVA = "0x1FAD830", Offset = "0x1FAC230", VA = "0x181FAD830")]
    private void RenderHBAODeinterleaved4x(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D31 token=0x6005D31 RVA=0x1FAD830");
    }

    [Token(Token = "0x6005D32")]
    [Address(RVA = "0x1FAF370", Offset = "0x1FADD70", VA = "0x181FAF370")]
    public HBAO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D32 token=0x6005D32 RVA=0x1FAF370");
    }
}
