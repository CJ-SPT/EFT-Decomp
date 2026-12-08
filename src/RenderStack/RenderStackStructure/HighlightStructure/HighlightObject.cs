// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.HighlightStructure;

[Token(Token = "0x20001D9")]
public sealed class HighlightObject : IHighlightObject
{
    [Token(Token = "0x4000E20")]
    private const string BAKED_MESH_NAME = "Highlight_Mesh";

    [Token(Token = "0x4000E21")]
    [FieldOffset(Offset = "0x10")]
    private readonly Mesh _mesh;

    [Token(Token = "0x4000E22")]
    [FieldOffset(Offset = "0x18")]
    private readonly SkinnedMeshRenderer _skinnedMeshRenderer;

    [Token(Token = "0x4000E23")]
    [FieldOffset(Offset = "0x20")]
    private readonly bool _ownsMesh;

    [Token(Token = "0x4000E24")]
    [FieldOffset(Offset = "0x28")]
    private Transform _transform;

    [Token(Token = "0x4000E25")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x4000E26")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private Color Color__BackingField;

    [Token(Token = "0x17000598")]
    public bool Enabled
    {
        [Token(Token = "0x6000D4C")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000D4C nativeRVA=0x70EAC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Enabled__BackingField;
        }
        [Token(Token = "0x6000D4D")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000D4D nativeRVA=0x75CC60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Enabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000599")]
    public Transform Target
    {
        [Token(Token = "0x6000D4E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "6")]
        get
        {
            // Reimplemented token=0x06000D4E nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._transform;
        }
        [Token(Token = "0x6000D4F")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "7")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D4F token=0x6000D4F RVA=0x7246B0"); }
    }

    [Token(Token = "0x1700059A")]
    public Color Color
    {
        [Token(Token = "0x6000D50")]
        [Address(RVA = "0x4B2B8C0", Offset = "0x4B2A2C0", VA = "0x184B2B8C0", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D50 token=0x6000D50 RVA=0x4B2B8C0"); }
        [Token(Token = "0x6000D51")]
        [Address(RVA = "0x4B2B8D0", Offset = "0x4B2A2D0", VA = "0x184B2B8D0", Slot = "9")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D51 token=0x6000D51 RVA=0x4B2B8D0"); }
    }

    [Token(Token = "0x6000D52")]
    [Address(RVA = "0x4B2CB60", Offset = "0x4B2B560", VA = "0x184B2CB60")]
    public HighlightObject(Mesh mesh, Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D52 token=0x6000D52 RVA=0x4B2CB60");
    }

    [Token(Token = "0x6000D53")]
    [Address(RVA = "0x4B2CC20", Offset = "0x4B2B620", VA = "0x184B2CC20")]
    public HighlightObject(SkinnedMeshRenderer skinnedMeshRenderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D53 token=0x6000D53 RVA=0x4B2CC20");
    }

    [Token(Token = "0x6000D54")]
    [Address(RVA = "0x4B2CDD0", Offset = "0x4B2B7D0", VA = "0x184B2CDD0")]
    public void Draw(CommandBuffer cmd, Material material, int pass)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D54 token=0x6000D54 RVA=0x4B2CDD0");
    }

    [Token(Token = "0x6000D55")]
    [Address(RVA = "0x4B2D090", Offset = "0x4B2BA90", VA = "0x184B2D090")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000D55 token=0x6000D55 RVA=0x4B2D090");
    }
}
