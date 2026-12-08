// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000341")]
internal sealed class TubeLightList : IDisposable
{
    [Token(Token = "0x40015D4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _tubeLightColor;

    [Token(Token = "0x40015D5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _tubeLightData;

    [Token(Token = "0x40015D6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _tubeLightObjectToWorld;

    [Token(Token = "0x40015D7")]
    [FieldOffset(Offset = "0x10")]
    private readonly GraphicsList<TubeLight.Data> _data;

    [Token(Token = "0x40015D8")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<Matrix4x4> _positions;

    [Token(Token = "0x40015D9")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<Vector4> _colors;

    [Token(Token = "0x40015DA")]
    [FieldOffset(Offset = "0x28")]
    private readonly Storage<TubeLight> _lights;

    [Token(Token = "0x40015DB")]
    [FieldOffset(Offset = "0x30")]
    private FastBoundingSearch _search;

    [Token(Token = "0x1700081A")]
    public int Count
    {
        [Token(Token = "0x60015D5")]
        [Address(RVA = "0x4A44A80", Offset = "0x4A43480", VA = "0x184A44A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D5 token=0x60015D5 RVA=0x4A44A80"); }
    }

    [Token(Token = "0x60015D6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private TubeLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D6 token=0x60015D6 RVA=0x6C2000");
    }

    [Token(Token = "0x60015D7")]
    [Address(RVA = "0x4A44AD0", Offset = "0x4A434D0", VA = "0x184A44AD0")]
    public TubeLightList(int capacity, bool inverseSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D7 token=0x60015D7 RVA=0x4A44AD0");
    }

    [Token(Token = "0x60015D8")]
    [Address(RVA = "0x4A45060", Offset = "0x4A43A60", VA = "0x184A45060")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D8 token=0x60015D8 RVA=0x4A45060");
    }

    [Token(Token = "0x60015D9")]
    [Address(RVA = "0x4A45080", Offset = "0x4A43A80", VA = "0x184A45080")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D9 token=0x60015D9 RVA=0x4A45080");
    }

    [Token(Token = "0x60015DA")]
    [Address(RVA = "0x4A45170", Offset = "0x4A43B70", VA = "0x184A45170")]
    public void Set(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DA token=0x60015DA RVA=0x4A45170");
    }

    [Token(Token = "0x60015DB")]
    [Address(RVA = "0x4A453C0", Offset = "0x4A43DC0", VA = "0x184A453C0")]
    public void Set(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DB token=0x60015DB RVA=0x4A453C0");
    }

    [Token(Token = "0x60015DC")]
    [Address(RVA = "0x4A45610", Offset = "0x4A44010", VA = "0x184A45610")]
    public void Add(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DC token=0x60015DC RVA=0x4A45610");
    }

    [Token(Token = "0x60015DD")]
    [Address(RVA = "0x4A45670", Offset = "0x4A44070", VA = "0x184A45670")]
    public bool Remove(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DD token=0x60015DD RVA=0x4A45670");
    }

    [Token(Token = "0x60015DE")]
    [Address(RVA = "0x4A456D0", Offset = "0x4A440D0", VA = "0x184A456D0")]
    public bool Changed(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DE token=0x60015DE RVA=0x4A456D0");
    }

    [Token(Token = "0x60015DF")]
    [Address(RVA = "0x4A45730", Offset = "0x4A44130", VA = "0x184A45730")]
    public bool FindAndGetResults(Vector3 point, List<TubeLight> results, bool removeAfterFound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015DF token=0x60015DF RVA=0x4A45730");
    }

    [Token(Token = "0x60015E0")]
    [Address(RVA = "0x4A45C10", Offset = "0x4A44610", VA = "0x184A45C10", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E0 token=0x60015E0 RVA=0x4A45C10");
    }

    [Token(Token = "0x60015E1")]
    [Address(RVA = "0x4A45E00", Offset = "0x4A44800", VA = "0x184A45E00")]
    private void AddInternal(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E1 token=0x60015E1 RVA=0x4A45E00");
    }

    [Token(Token = "0x60015E2")]
    [Address(RVA = "0x4A46210", Offset = "0x4A44C10", VA = "0x184A46210")]
    private void RemoveInternal(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E2 token=0x60015E2 RVA=0x4A46210");
    }

    [Token(Token = "0x60015E3")]
    [Address(RVA = "0x4A463B0", Offset = "0x4A44DB0", VA = "0x184A463B0")]
    private void ChangedInternal(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E3 token=0x60015E3 RVA=0x4A463B0");
    }

    [Token(Token = "0x60015E4")]
    [Address(RVA = "0x4A467F0", Offset = "0x4A451F0", VA = "0x184A467F0")]
    static TubeLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E4 token=0x60015E4 RVA=0x4A467F0");
    }
}
