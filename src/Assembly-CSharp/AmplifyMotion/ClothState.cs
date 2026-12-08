// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion;

[Token(Token = "0x20042E9")]
internal class ClothState : MotionState
{
    [Token(Token = "0x4015950")]
    [FieldOffset(Offset = "0x30")]
    private Cloth m_cloth;

    [Token(Token = "0x4015951")]
    [FieldOffset(Offset = "0x38")]
    private Renderer m_renderer;

    [Token(Token = "0x4015952")]
    [FieldOffset(Offset = "0x40")]
    private Matrix3x4 m_prevLocalToWorld;

    [Token(Token = "0x4015953")]
    [FieldOffset(Offset = "0x70")]
    private Matrix3x4 m_currLocalToWorld;

    [Token(Token = "0x4015954")]
    [FieldOffset(Offset = "0xA0")]
    private int m_targetVertexCount;

    [Token(Token = "0x4015955")]
    [FieldOffset(Offset = "0xA8")]
    private int[] m_targetRemap;

    [Token(Token = "0x4015956")]
    [FieldOffset(Offset = "0xB0")]
    private Vector3[] m_prevVertices;

    [Token(Token = "0x4015957")]
    [FieldOffset(Offset = "0xB8")]
    private Vector3[] m_currVertices;

    [Token(Token = "0x4015958")]
    [FieldOffset(Offset = "0xC0")]
    private Mesh m_clonedMesh;

    [Token(Token = "0x4015959")]
    [FieldOffset(Offset = "0xC8")]
    private MaterialDesc[] m_sharedMaterials;

    [Token(Token = "0x401595A")]
    [FieldOffset(Offset = "0xD0")]
    private bool m_starting;

    [Token(Token = "0x401595B")]
    [FieldOffset(Offset = "0xD1")]
    private bool m_wasVisible;

    [Token(Token = "0x401595C")]
    [FieldOffset(Offset = "0x0")]
    private static HashSet<AmplifyMotionObjectBase> m_uniqueWarnings;

    [Token(Token = "0x60195C7")]
    [Address(RVA = "0x1A4AE80", Offset = "0x1A49880", VA = "0x181A4AE80")]
    public ClothState(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C7 token=0x60195C7 RVA=0x1A4AE80");
    }

    [Token(Token = "0x60195C8")]
    [Address(RVA = "0x1A4AF70", Offset = "0x1A49970", VA = "0x181A4AF70")]
    private void IssueError(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C8 token=0x60195C8 RVA=0x1A4AF70");
    }

    [Token(Token = "0x60195C9")]
    [Address(RVA = "0x1A4B0A0", Offset = "0x1A49AA0", VA = "0x181A4B0A0", Slot = "4")]
    internal override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195C9 token=0x60195C9 RVA=0x1A4B0A0");
    }

    [Token(Token = "0x60195CA")]
    [Address(RVA = "0x1A4BAC0", Offset = "0x1A4A4C0", VA = "0x181A4BAC0", Slot = "5")]
    internal override void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195CA token=0x60195CA RVA=0x1A4BAC0");
    }

    [Token(Token = "0x60195CB")]
    [Address(RVA = "0x1A4BB50", Offset = "0x1A4A550", VA = "0x181A4BB50", Slot = "7")]
    internal override void UpdateTransform(CommandBuffer updateCB, bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195CB token=0x60195CB RVA=0x1A4BB50");
    }

    [Token(Token = "0x60195CC")]
    [Address(RVA = "0x1A4BFA0", Offset = "0x1A4A9A0", VA = "0x181A4BFA0", Slot = "8")]
    internal override void RenderVectors(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195CC token=0x60195CC RVA=0x1A4BFA0");
    }

    [Token(Token = "0x60195CD")]
    [Address(RVA = "0x1A4CCD0", Offset = "0x1A4B6D0", VA = "0x181A4CCD0")]
    static ClothState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195CD token=0x60195CD RVA=0x1A4CCD0");
    }
}
