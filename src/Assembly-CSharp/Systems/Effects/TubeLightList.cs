// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace Systems.Effects;

[Token(Token = "0x2000F7D")]
public sealed class TubeLightList : IDisposable
{
    [Token(Token = "0x4006091")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _tubeLightColor;

    [Token(Token = "0x4006092")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _tubeLightData;

    [Token(Token = "0x4006093")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _tubeLightObjectToWorld;

    [Token(Token = "0x4006094")]
    [FieldOffset(Offset = "0x10")]
    private readonly GraphicsList<TubeLight.Data> _data;

    [Token(Token = "0x4006095")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<Matrix4x4> _positions;

    [Token(Token = "0x4006096")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<Vector4> _colors;

    [Token(Token = "0x4006097")]
    [FieldOffset(Offset = "0x28")]
    private readonly Storage<TubeLight> _lights;

    [Token(Token = "0x4006098")]
    [FieldOffset(Offset = "0x30")]
    private FastBoundingSearch _search;

    [Token(Token = "0x17001030")]
    public int Count
    {
        [Token(Token = "0x60068E9")]
        [Address(RVA = "0x2111130", Offset = "0x210FB30", VA = "0x182111130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068E9 token=0x60068E9 RVA=0x2111130"); }
    }

    [Token(Token = "0x60068EA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private TubeLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068EA token=0x60068EA RVA=0x6C2000");
    }

    [Token(Token = "0x60068EB")]
    [Address(RVA = "0x2111180", Offset = "0x210FB80", VA = "0x182111180")]
    public TubeLightList(int capacity, bool inverseSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068EB token=0x60068EB RVA=0x2111180");
    }

    [Token(Token = "0x60068EC")]
    [Address(RVA = "0x21116E0", Offset = "0x21100E0", VA = "0x1821116E0")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068EC token=0x60068EC RVA=0x21116E0");
    }

    [Token(Token = "0x60068ED")]
    [Address(RVA = "0x2111700", Offset = "0x2110100", VA = "0x182111700")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068ED token=0x60068ED RVA=0x2111700");
    }

    [Token(Token = "0x60068EE")]
    [Address(RVA = "0x2111800", Offset = "0x2110200", VA = "0x182111800")]
    public void Set(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068EE token=0x60068EE RVA=0x2111800");
    }

    [Token(Token = "0x60068EF")]
    [Address(RVA = "0x2111A50", Offset = "0x2110450", VA = "0x182111A50")]
    public void Set(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068EF token=0x60068EF RVA=0x2111A50");
    }

    [Token(Token = "0x60068F0")]
    [Address(RVA = "0x2111CA0", Offset = "0x21106A0", VA = "0x182111CA0")]
    public void Add(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F0 token=0x60068F0 RVA=0x2111CA0");
    }

    [Token(Token = "0x60068F1")]
    [Address(RVA = "0x2111D00", Offset = "0x2110700", VA = "0x182111D00")]
    public bool Remove(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F1 token=0x60068F1 RVA=0x2111D00");
    }

    [Token(Token = "0x60068F2")]
    [Address(RVA = "0x2111D60", Offset = "0x2110760", VA = "0x182111D60")]
    public bool Changed(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F2 token=0x60068F2 RVA=0x2111D60");
    }

    [Token(Token = "0x60068F3")]
    [Address(RVA = "0x2111DC0", Offset = "0x21107C0", VA = "0x182111DC0")]
    public bool FindAndGetResults(Vector3 point, List<TubeLight> results, bool removeAfterFound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F3 token=0x60068F3 RVA=0x2111DC0");
    }

    [Token(Token = "0x60068F4")]
    [Address(RVA = "0x21122A0", Offset = "0x2110CA0", VA = "0x1821122A0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F4 token=0x60068F4 RVA=0x21122A0");
    }

    [Token(Token = "0x60068F5")]
    [Address(RVA = "0x21123B0", Offset = "0x2110DB0", VA = "0x1821123B0")]
    private void AddInternal(TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F5 token=0x60068F5 RVA=0x21123B0");
    }

    [Token(Token = "0x60068F6")]
    [Address(RVA = "0x2112710", Offset = "0x2111110", VA = "0x182112710")]
    private void RemoveInternal(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F6 token=0x60068F6 RVA=0x2112710");
    }

    [Token(Token = "0x60068F7")]
    [Address(RVA = "0x21128B0", Offset = "0x21112B0", VA = "0x1821128B0")]
    private void ChangedInternal(int index, TubeLight tubeLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F7 token=0x60068F7 RVA=0x21128B0");
    }

    [Token(Token = "0x60068F8")]
    [Address(RVA = "0x2112990", Offset = "0x2111390", VA = "0x182112990")]
    static TubeLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060068F8 token=0x60068F8 RVA=0x2112990");
    }
}
