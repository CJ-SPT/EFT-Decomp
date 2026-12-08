// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.DistortionStructure;

[Token(Token = "0x200029F")]
public class DistortRenderer : RenderStackObject<DistortRenderer, IDistortion>
{
    [Token(Token = "0x4001195")]
    [FieldOffset(Offset = "0x20")]
    private Material _discMaterial;

    [Token(Token = "0x4001196")]
    [FieldOffset(Offset = "0x28")]
    private Material _originalMaterial;

    [Token(Token = "0x4001197")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Renderer Renderer__BackingField;

    [Token(Token = "0x4001198")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Material MaterialToRender__BackingField;

    [Token(Token = "0x170006FB")]
    public Renderer Renderer
    {
        [Token(Token = "0x60011A1")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011A1 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Renderer__BackingField;
        }
        [Token(Token = "0x60011A2")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A2 token=0x60011A2 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x170006FC")]
    public Material MaterialToRender
    {
        [Token(Token = "0x60011A3")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060011A3 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.MaterialToRender__BackingField;
        }
        [Token(Token = "0x60011A4")]
        [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A4 token=0x60011A4 RVA=0x72C160"); }
    }

    [Token(Token = "0x60011A5")]
    [Address(RVA = "0x4B66BF0", Offset = "0x4B655F0", VA = "0x184B66BF0")]
    internal void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A5 token=0x60011A5 RVA=0x4B66BF0");
    }

    [Token(Token = "0x60011A6")]
    [Address(RVA = "0x4B67000", Offset = "0x4B65A00", VA = "0x184B67000")]
    internal void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A6 token=0x60011A6 RVA=0x4B67000");
    }

    [Token(Token = "0x60011A7")]
    [Address(RVA = "0x4B671A0", Offset = "0x4B65BA0", VA = "0x184B671A0")]
    public DistortRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011A7 token=0x60011A7 RVA=0x4B671A0");
    }
}
