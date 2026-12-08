// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F7C")]
public sealed class TubeLightInstancingDrawer : IBaseLightDrawer<TubeLight>
{
    [Token(Token = "0x4006086")]
    private const int DEFAULT_INNER_LIST_CAPACITY = 32;

    [Token(Token = "0x4006087")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<TubeLight> _toOut;

    [Token(Token = "0x4006088")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<TubeLight> _toIn;

    [Token(Token = "0x4006089")]
    [FieldOffset(Offset = "0x20")]
    private Mesh _mesh;

    [Token(Token = "0x400608A")]
    [FieldOffset(Offset = "0x28")]
    private Material _material;

    [Token(Token = "0x400608B")]
    [FieldOffset(Offset = "0x30")]
    private MaterialPropertyBlock _block;

    [Token(Token = "0x400608C")]
    [FieldOffset(Offset = "0x38")]
    private TubeLightList _outer;

    [Token(Token = "0x400608D")]
    [FieldOffset(Offset = "0x40")]
    private TubeLightList _inner;

    [Token(Token = "0x400608E")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _position;

    [Token(Token = "0x400608F")]
    [FieldOffset(Offset = "0x54")]
    private int _outerCount;

    [Token(Token = "0x4006090")]
    [FieldOffset(Offset = "0x58")]
    private int _innerCount;

    [Token(Token = "0x1700102F")]
    public int Count
    {
        [Token(Token = "0x60068DF")]
        [Address(RVA = "0x210F930", Offset = "0x210E330", VA = "0x18210F930", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068DF token=0x60068DF RVA=0x210F930"); }
    }

    [Token(Token = "0x60068E0")]
    [Address(RVA = "0x210F9D0", Offset = "0x210E3D0", VA = "0x18210F9D0", Slot = "4")]
    public void Start(Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E0 token=0x60068E0 RVA=0x210F9D0");
    }

    [Token(Token = "0x60068E1")]
    [Address(RVA = "0x21101D0", Offset = "0x210EBD0", VA = "0x1821101D0", Slot = "5")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E1 token=0x60068E1 RVA=0x21101D0");
    }

    [Token(Token = "0x60068E2")]
    [Address(RVA = "0x2110380", Offset = "0x210ED80", VA = "0x182110380", Slot = "6")]
    public bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E2 token=0x60068E2 RVA=0x2110380");
    }

    [Token(Token = "0x60068E3")]
    [Address(RVA = "0x2110A20", Offset = "0x210F420", VA = "0x182110A20", Slot = "7")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E3 token=0x60068E3 RVA=0x2110A20");
    }

    [Token(Token = "0x60068E4")]
    [Address(RVA = "0x2110BE0", Offset = "0x210F5E0", VA = "0x182110BE0")]
    private void Add(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E4 token=0x60068E4 RVA=0x2110BE0");
    }

    [Token(Token = "0x60068E5")]
    [Address(RVA = "0x2110D60", Offset = "0x210F760", VA = "0x182110D60")]
    private void Remove(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E5 token=0x60068E5 RVA=0x2110D60");
    }

    [Token(Token = "0x60068E6")]
    [Address(RVA = "0x2110E20", Offset = "0x210F820", VA = "0x182110E20")]
    private void Changed(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E6 token=0x60068E6 RVA=0x2110E20");
    }

    [Token(Token = "0x60068E7")]
    [Address(RVA = "0x2110EE0", Offset = "0x210F8E0", VA = "0x182110EE0")]
    private static bool IsInside(TubeLight tubeLight, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E7 token=0x60068E7 RVA=0x2110EE0");
    }

    [Token(Token = "0x60068E8")]
    [Address(RVA = "0x2110FF0", Offset = "0x210F9F0", VA = "0x182110FF0")]
    public TubeLightInstancingDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E8 token=0x60068E8 RVA=0x2110FF0");
    }
}
