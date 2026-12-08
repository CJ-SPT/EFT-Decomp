// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F7A")]
public sealed class AreaLightSingleDrawer : IBaseLightDrawer<AreaLight>
{
    [Token(Token = "0x400607F")]
    private const int STENCIL_VALUE = 192;

    [Token(Token = "0x4006080")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _currentInstanceID;

    [Token(Token = "0x4006081")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _stencilValueId;

    [Token(Token = "0x4006082")]
    [FieldOffset(Offset = "0x10")]
    private Mesh _mesh;

    [Token(Token = "0x4006083")]
    [FieldOffset(Offset = "0x18")]
    private Material _material;

    [Token(Token = "0x4006084")]
    [FieldOffset(Offset = "0x20")]
    private AreaLightList _list;

    [Token(Token = "0x4006085")]
    [FieldOffset(Offset = "0x28")]
    private int _count;

    [Token(Token = "0x1700102D")]
    public int Count
    {
        [Token(Token = "0x60068D0")]
        [Address(RVA = "0x210EC30", Offset = "0x210D630", VA = "0x18210EC30", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D0 token=0x60068D0 RVA=0x210EC30"); }
    }

    [Token(Token = "0x60068D1")]
    [Address(RVA = "0x210EC80", Offset = "0x210D680", VA = "0x18210EC80", Slot = "4")]
    public void Start(Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D1 token=0x60068D1 RVA=0x210EC80");
    }

    [Token(Token = "0x60068D2")]
    [Address(RVA = "0x210F240", Offset = "0x210DC40", VA = "0x18210F240", Slot = "5")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D2 token=0x60068D2 RVA=0x210F240");
    }

    [Token(Token = "0x60068D3")]
    [Address(RVA = "0x210F3E0", Offset = "0x210DDE0", VA = "0x18210F3E0", Slot = "6")]
    public bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D3 token=0x60068D3 RVA=0x210F3E0");
    }

    [Token(Token = "0x60068D4")]
    [Address(RVA = "0x210F470", Offset = "0x210DE70", VA = "0x18210F470", Slot = "7")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D4 token=0x60068D4 RVA=0x210F470");
    }

    [Token(Token = "0x60068D5")]
    [Address(RVA = "0x210F780", Offset = "0x210E180", VA = "0x18210F780")]
    private void Add(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D5 token=0x60068D5 RVA=0x210F780");
    }

    [Token(Token = "0x60068D6")]
    [Address(RVA = "0x210F7E0", Offset = "0x210E1E0", VA = "0x18210F7E0")]
    private void Remove(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D6 token=0x60068D6 RVA=0x210F7E0");
    }

    [Token(Token = "0x60068D7")]
    [Address(RVA = "0x210F840", Offset = "0x210E240", VA = "0x18210F840")]
    private void Changed(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D7 token=0x60068D7 RVA=0x210F840");
    }

    [Token(Token = "0x60068D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AreaLightSingleDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D8 token=0x60068D8 RVA=0x6C2000");
    }

    [Token(Token = "0x60068D9")]
    [Address(RVA = "0x210F8A0", Offset = "0x210E2A0", VA = "0x18210F8A0")]
    static AreaLightSingleDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068D9 token=0x60068D9 RVA=0x210F8A0");
    }
}
