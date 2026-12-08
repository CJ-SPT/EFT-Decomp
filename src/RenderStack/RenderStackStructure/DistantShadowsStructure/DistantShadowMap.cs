// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002A9")]
internal sealed class DistantShadowMap : IDisposable
{
    [Token(Token = "0x40011D3")]
    [FieldOffset(Offset = "0x10")]
    private RenderTexture _texture;

    [Token(Token = "0x40011D4")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private DistantShadowProjection Projection__BackingField;

    [Token(Token = "0x17000711")]
    public RenderTexture Texture
    {
        [Token(Token = "0x60011EE")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060011EE nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x17000712")]
    public DistantShadowProjection Projection
    {
        [Token(Token = "0x60011EF")]
        [Address(RVA = "0x4B6D950", Offset = "0x4B6C350", VA = "0x184B6D950")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011EF token=0x60011EF RVA=0x4B6D950"); }
        [Token(Token = "0x60011F0")]
        [Address(RVA = "0x4B6D9F0", Offset = "0x4B6C3F0", VA = "0x184B6D9F0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F0 token=0x60011F0 RVA=0x4B6D9F0"); }
    }

    [Token(Token = "0x60011F1")]
    [Address(RVA = "0x4B6DA80", Offset = "0x4B6C480", VA = "0x184B6DA80")]
    public DistantShadowMap(string name, int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F1 token=0x60011F1 RVA=0x4B6DA80");
    }

    [Token(Token = "0x60011F2")]
    [Address(RVA = "0x4B6DAF0", Offset = "0x4B6C4F0", VA = "0x184B6DAF0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F2 token=0x60011F2 RVA=0x4B6DAF0");
    }

    [Token(Token = "0x60011F3")]
    [Address(RVA = "0x4B6DB40", Offset = "0x4B6C540", VA = "0x184B6DB40")]
    private static RenderTexture CreateTexture(string name, int resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060011F3 token=0x60011F3 RVA=0x4B6DB40");
    }
}
