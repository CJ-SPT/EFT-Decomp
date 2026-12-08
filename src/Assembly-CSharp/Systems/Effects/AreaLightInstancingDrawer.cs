// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F77")]
public sealed class AreaLightInstancingDrawer : IBaseLightDrawer<AreaLight>
{
    [Token(Token = "0x400605C")]
    private const int DEFAULT_INNER_LIST_CAPACITY = 32;

    [Token(Token = "0x400605D")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<AreaLight> _toOut;

    [Token(Token = "0x400605E")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<AreaLight> _toIn;

    [Token(Token = "0x400605F")]
    [FieldOffset(Offset = "0x20")]
    private Mesh _mesh;

    [Token(Token = "0x4006060")]
    [FieldOffset(Offset = "0x28")]
    private Material _material;

    [Token(Token = "0x4006061")]
    [FieldOffset(Offset = "0x30")]
    private MaterialPropertyBlock _block;

    [Token(Token = "0x4006062")]
    [FieldOffset(Offset = "0x38")]
    private AreaLightList _outer;

    [Token(Token = "0x4006063")]
    [FieldOffset(Offset = "0x40")]
    private AreaLightList _inner;

    [Token(Token = "0x4006064")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _position;

    [Token(Token = "0x4006065")]
    [FieldOffset(Offset = "0x54")]
    private int _outerCount;

    [Token(Token = "0x4006066")]
    [FieldOffset(Offset = "0x58")]
    private int _innerCount;

    [Token(Token = "0x17001028")]
    public int Count
    {
        [Token(Token = "0x60068A6")]
        [Address(RVA = "0x210A210", Offset = "0x2108C10", VA = "0x18210A210", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068A6 token=0x60068A6 RVA=0x210A210"); }
    }

    [Token(Token = "0x60068A7")]
    [Address(RVA = "0x210A2B0", Offset = "0x2108CB0", VA = "0x18210A2B0", Slot = "4")]
    public void Start(Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068A7 token=0x60068A7 RVA=0x210A2B0");
    }

    [Token(Token = "0x60068A8")]
    [Address(RVA = "0x210AAB0", Offset = "0x21094B0", VA = "0x18210AAB0", Slot = "5")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068A8 token=0x60068A8 RVA=0x210AAB0");
    }

    [Token(Token = "0x60068A9")]
    [Address(RVA = "0x210AC60", Offset = "0x2109660", VA = "0x18210AC60", Slot = "6")]
    public bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068A9 token=0x60068A9 RVA=0x210AC60");
    }

    [Token(Token = "0x60068AA")]
    [Address(RVA = "0x210B300", Offset = "0x2109D00", VA = "0x18210B300", Slot = "7")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068AA token=0x60068AA RVA=0x210B300");
    }

    [Token(Token = "0x60068AB")]
    [Address(RVA = "0x210B4C0", Offset = "0x2109EC0", VA = "0x18210B4C0")]
    private void Add(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068AB token=0x60068AB RVA=0x210B4C0");
    }

    [Token(Token = "0x60068AC")]
    [Address(RVA = "0x210B640", Offset = "0x210A040", VA = "0x18210B640")]
    private void Remove(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068AC token=0x60068AC RVA=0x210B640");
    }

    [Token(Token = "0x60068AD")]
    [Address(RVA = "0x210B700", Offset = "0x210A100", VA = "0x18210B700")]
    private void Changed(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068AD token=0x60068AD RVA=0x210B700");
    }

    [Token(Token = "0x60068AE")]
    [Address(RVA = "0x210B7C0", Offset = "0x210A1C0", VA = "0x18210B7C0")]
    private static bool IsInside(AreaLight areaLight, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068AE token=0x60068AE RVA=0x210B7C0");
    }

    [Token(Token = "0x60068AF")]
    [Address(RVA = "0x210B8D0", Offset = "0x210A2D0", VA = "0x18210B8D0")]
    public AreaLightInstancingDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068AF token=0x60068AF RVA=0x210B8D0");
    }
}
