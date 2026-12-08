// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F78")]
public sealed class AreaLightList : IDisposable
{
    [Token(Token = "0x4006067")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _areaLightColor;

    [Token(Token = "0x4006068")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _areaLightData;

    [Token(Token = "0x4006069")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _areaLightObjectToWorld;

    [Token(Token = "0x400606A")]
    [FieldOffset(Offset = "0x10")]
    private readonly GraphicsList<AreaLight.Data> _data;

    [Token(Token = "0x400606B")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<Matrix4x4> _positions;

    [Token(Token = "0x400606C")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<Vector4> _colors;

    [Token(Token = "0x400606D")]
    [FieldOffset(Offset = "0x28")]
    private readonly Storage<AreaLight> _lights;

    [Token(Token = "0x400606E")]
    [FieldOffset(Offset = "0x30")]
    private FastBoundingSearch _search;

    [Token(Token = "0x17001029")]
    public int Count
    {
        [Token(Token = "0x60068B0")]
        [Address(RVA = "0x210BA10", Offset = "0x210A410", VA = "0x18210BA10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B0 token=0x60068B0 RVA=0x210BA10"); }
    }

    [Token(Token = "0x1700102A")]
    public Storage<AreaLight>.ReadOnly GetAccess
    {
        [Token(Token = "0x60068B1")]
        [Address(RVA = "0x210BA60", Offset = "0x210A460", VA = "0x18210BA60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B1 token=0x60068B1 RVA=0x210BA60"); }
    }

    [Token(Token = "0x60068B2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private AreaLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B2 token=0x60068B2 RVA=0x6C2000");
    }

    [Token(Token = "0x60068B3")]
    [Address(RVA = "0x210BAB0", Offset = "0x210A4B0", VA = "0x18210BAB0")]
    public AreaLightList(int capacity, bool inverseSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B3 token=0x60068B3 RVA=0x210BAB0");
    }

    [Token(Token = "0x60068B4")]
    [Address(RVA = "0x210C010", Offset = "0x210AA10", VA = "0x18210C010")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B4 token=0x60068B4 RVA=0x210C010");
    }

    [Token(Token = "0x60068B5")]
    [Address(RVA = "0x210C030", Offset = "0x210AA30", VA = "0x18210C030")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B5 token=0x60068B5 RVA=0x210C030");
    }

    [Token(Token = "0x60068B6")]
    [Address(RVA = "0x210C130", Offset = "0x210AB30", VA = "0x18210C130")]
    public void Set(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B6 token=0x60068B6 RVA=0x210C130");
    }

    [Token(Token = "0x60068B7")]
    [Address(RVA = "0x210C380", Offset = "0x210AD80", VA = "0x18210C380")]
    public void Set(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B7 token=0x60068B7 RVA=0x210C380");
    }

    [Token(Token = "0x60068B8")]
    [Address(RVA = "0x210C5D0", Offset = "0x210AFD0", VA = "0x18210C5D0")]
    public void Add(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B8 token=0x60068B8 RVA=0x210C5D0");
    }

    [Token(Token = "0x60068B9")]
    [Address(RVA = "0x210C630", Offset = "0x210B030", VA = "0x18210C630")]
    public bool Remove(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068B9 token=0x60068B9 RVA=0x210C630");
    }

    [Token(Token = "0x60068BA")]
    [Address(RVA = "0x210C690", Offset = "0x210B090", VA = "0x18210C690")]
    public bool Changed(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068BA token=0x60068BA RVA=0x210C690");
    }

    [Token(Token = "0x60068BB")]
    [Address(RVA = "0x210C6F0", Offset = "0x210B0F0", VA = "0x18210C6F0")]
    public bool FindAndGetResults(Vector3 point, List<AreaLight> results, bool removeAfterFound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068BB token=0x60068BB RVA=0x210C6F0");
    }

    [Token(Token = "0x60068BC")]
    [Address(RVA = "0x210CBD0", Offset = "0x210B5D0", VA = "0x18210CBD0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068BC token=0x60068BC RVA=0x210CBD0");
    }

    [Token(Token = "0x60068BD")]
    [Address(RVA = "0x210CCE0", Offset = "0x210B6E0", VA = "0x18210CCE0")]
    private void AddInternal(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068BD token=0x60068BD RVA=0x210CCE0");
    }

    [Token(Token = "0x60068BE")]
    [Address(RVA = "0x210D030", Offset = "0x210BA30", VA = "0x18210D030")]
    private void RemoveInternal(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068BE token=0x60068BE RVA=0x210D030");
    }

    [Token(Token = "0x60068BF")]
    [Address(RVA = "0x210D1F0", Offset = "0x210BBF0", VA = "0x18210D1F0")]
    private void ChangedInternal(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068BF token=0x60068BF RVA=0x210D1F0");
    }

    [Token(Token = "0x60068C0")]
    [Address(RVA = "0x210D2A0", Offset = "0x210BCA0", VA = "0x18210D2A0")]
    static AreaLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068C0 token=0x60068C0 RVA=0x210D2A0");
    }
}
