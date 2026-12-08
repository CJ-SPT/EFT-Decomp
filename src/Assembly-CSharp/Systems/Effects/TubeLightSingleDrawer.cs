// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F7F")]
public sealed class TubeLightSingleDrawer : IBaseLightDrawer<TubeLight>
{
    [Token(Token = "0x40060A3")]
    private const int STENCIL_VALUE = 192;

    [Token(Token = "0x40060A4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _currentInstanceID;

    [Token(Token = "0x40060A5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _stencilValueId;

    [Token(Token = "0x40060A6")]
    [FieldOffset(Offset = "0x10")]
    private Mesh _mesh;

    [Token(Token = "0x40060A7")]
    [FieldOffset(Offset = "0x18")]
    private Material _material;

    [Token(Token = "0x40060A8")]
    [FieldOffset(Offset = "0x20")]
    private TubeLightList _list;

    [Token(Token = "0x40060A9")]
    [FieldOffset(Offset = "0x28")]
    private int _count;

    [Token(Token = "0x17001033")]
    public int Count
    {
        [Token(Token = "0x6006907")]
        [Address(RVA = "0x2113C80", Offset = "0x2112680", VA = "0x182113C80", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006907 token=0x6006907 RVA=0x2113C80"); }
    }

    [Token(Token = "0x6006908")]
    [Address(RVA = "0x2113CD0", Offset = "0x21126D0", VA = "0x182113CD0", Slot = "4")]
    public void Start(Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006908 token=0x6006908 RVA=0x2113CD0");
    }

    [Token(Token = "0x6006909")]
    [Address(RVA = "0x2114290", Offset = "0x2112C90", VA = "0x182114290", Slot = "5")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006909 token=0x6006909 RVA=0x2114290");
    }

    [Token(Token = "0x600690A")]
    [Address(RVA = "0x2114430", Offset = "0x2112E30", VA = "0x182114430", Slot = "6")]
    public bool Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600690A token=0x600690A RVA=0x2114430");
    }

    [Token(Token = "0x600690B")]
    [Address(RVA = "0x21144C0", Offset = "0x2112EC0", VA = "0x1821144C0", Slot = "7")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600690B token=0x600690B RVA=0x21144C0");
    }

    [Token(Token = "0x600690C")]
    [Address(RVA = "0x21147D0", Offset = "0x21131D0", VA = "0x1821147D0")]
    private void Add(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600690C token=0x600690C RVA=0x21147D0");
    }

    [Token(Token = "0x600690D")]
    [Address(RVA = "0x2114830", Offset = "0x2113230", VA = "0x182114830")]
    private void Remove(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600690D token=0x600690D RVA=0x2114830");
    }

    [Token(Token = "0x600690E")]
    [Address(RVA = "0x2114890", Offset = "0x2113290", VA = "0x182114890")]
    private void Changed(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600690E token=0x600690E RVA=0x2114890");
    }

    [Token(Token = "0x600690F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TubeLightSingleDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600690F token=0x600690F RVA=0x6C2000");
    }

    [Token(Token = "0x6006910")]
    [Address(RVA = "0x21148F0", Offset = "0x21132F0", VA = "0x1821148F0")]
    static TubeLightSingleDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006910 token=0x6006910 RVA=0x21148F0");
    }
}
