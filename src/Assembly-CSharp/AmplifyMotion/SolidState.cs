// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion;

[Token(Token = "0x20042EE")]
internal class SolidState : MotionState
{
    [Token(Token = "0x4015998")]
    [FieldOffset(Offset = "0x30")]
    private MeshRenderer m_meshRenderer;

    [Token(Token = "0x4015999")]
    [FieldOffset(Offset = "0x38")]
    private Matrix3x4 m_prevLocalToWorld;

    [Token(Token = "0x401599A")]
    [FieldOffset(Offset = "0x68")]
    private Matrix3x4 m_currLocalToWorld;

    [Token(Token = "0x401599B")]
    [FieldOffset(Offset = "0x98")]
    private Mesh m_mesh;

    [Token(Token = "0x401599C")]
    [FieldOffset(Offset = "0xA0")]
    private MaterialDesc[] m_sharedMaterials;

    [Token(Token = "0x401599D")]
    [FieldOffset(Offset = "0xA8")]
    public bool m_moved;

    [Token(Token = "0x401599E")]
    [FieldOffset(Offset = "0xA9")]
    private bool m_wasVisible;

    [Token(Token = "0x401599F")]
    [FieldOffset(Offset = "0x0")]
    private static HashSet<AmplifyMotionObjectBase> m_uniqueWarnings;

    [Token(Token = "0x60195F7")]
    [Address(RVA = "0x1A58580", Offset = "0x1A56F80", VA = "0x181A58580")]
    public SolidState(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F7 token=0x60195F7 RVA=0x1A58580");
    }

    [Token(Token = "0x60195F8")]
    [Address(RVA = "0x1A58670", Offset = "0x1A57070", VA = "0x181A58670")]
    private void IssueError(string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F8 token=0x60195F8 RVA=0x1A58670");
    }

    [Token(Token = "0x60195F9")]
    [Address(RVA = "0x1A587A0", Offset = "0x1A571A0", VA = "0x181A587A0", Slot = "4")]
    internal override void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195F9 token=0x60195F9 RVA=0x1A587A0");
    }

    [Token(Token = "0x60195FA")]
    [Address(RVA = "0x1A58BC0", Offset = "0x1A575C0", VA = "0x181A58BC0", Slot = "7")]
    internal override void UpdateTransform(CommandBuffer updateCB, bool starting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195FA token=0x60195FA RVA=0x1A58BC0");
    }

    [Token(Token = "0x60195FB")]
    [Address(RVA = "0x1A58F20", Offset = "0x1A57920", VA = "0x181A58F20", Slot = "8")]
    internal override void RenderVectors(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195FB token=0x60195FB RVA=0x1A58F20");
    }

    [Token(Token = "0x60195FC")]
    [Address(RVA = "0x1A59780", Offset = "0x1A58180", VA = "0x181A59780")]
    static SolidState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060195FC token=0x60195FC RVA=0x1A59780");
    }
}
