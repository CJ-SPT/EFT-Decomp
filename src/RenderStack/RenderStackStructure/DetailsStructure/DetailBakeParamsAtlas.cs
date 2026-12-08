// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002E0")]
internal sealed class DetailBakeParamsAtlas : IDisposable
{
    [Token(Token = "0x40012F9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int Stride;

    [Token(Token = "0x40012FA")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<DetailTerrainData, int> _starts;

    [Token(Token = "0x40012FB")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<DetailTerrainData> _sources;

    [Token(Token = "0x40012FC")]
    [FieldOffset(Offset = "0x20")]
    private GraphicsBuffer _buffer;

    [Token(Token = "0x40012FD")]
    [FieldOffset(Offset = "0x28")]
    private int _count;

    [Token(Token = "0x1700078F")]
    public GraphicsBuffer Buffer
    {
        [Token(Token = "0x6001353")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06001353 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._buffer;
        }
    }

    [Token(Token = "0x6001354")]
    [Address(RVA = "0x4B7FBD0", Offset = "0x4B7E5D0", VA = "0x184B7FBD0")]
    public int Add(DetailTerrainData source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001354 token=0x6001354 RVA=0x4B7FBD0");
    }

    [Token(Token = "0x6001355")]
    [Address(RVA = "0x4B7FE50", Offset = "0x4B7E850", VA = "0x184B7FE50")]
    public int Offset(DetailTerrainData source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001355 token=0x6001355 RVA=0x4B7FE50");
    }

    [Token(Token = "0x6001356")]
    [Address(RVA = "0x4B7FEB0", Offset = "0x4B7E8B0", VA = "0x184B7FEB0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001356 token=0x6001356 RVA=0x4B7FEB0");
    }

    [Token(Token = "0x6001357")]
    [Address(RVA = "0x4B7FFB0", Offset = "0x4B7E9B0", VA = "0x184B7FFB0")]
    private bool Ensure(int required)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001357 token=0x6001357 RVA=0x4B7FFB0");
    }

    [Token(Token = "0x6001358")]
    [Address(RVA = "0x4B80180", Offset = "0x4B7EB80", VA = "0x184B80180")]
    private void UploadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001358 token=0x6001358 RVA=0x4B80180");
    }

    [Token(Token = "0x6001359")]
    [Address(RVA = "0x4B80290", Offset = "0x4B7EC90", VA = "0x184B80290")]
    public DetailBakeParamsAtlas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001359 token=0x6001359 RVA=0x4B80290");
    }

    [Token(Token = "0x600135A")]
    [Address(RVA = "0x4B803F0", Offset = "0x4B7EDF0", VA = "0x184B803F0")]
    static DetailBakeParamsAtlas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600135A token=0x600135A RVA=0x4B803F0");
    }
}
