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

[Token(Token = "0x2000338")]
internal sealed class AreaLightList : IDisposable
{
    [Token(Token = "0x40015A7")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _areaLightColor;

    [Token(Token = "0x40015A8")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _areaLightData;

    [Token(Token = "0x40015A9")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _areaLightObjectToWorld;

    [Token(Token = "0x40015AA")]
    [FieldOffset(Offset = "0x10")]
    private readonly GraphicsList<AreaLight.Data> _data;

    [Token(Token = "0x40015AB")]
    [FieldOffset(Offset = "0x18")]
    private readonly GraphicsList<Matrix4x4> _positions;

    [Token(Token = "0x40015AC")]
    [FieldOffset(Offset = "0x20")]
    private readonly GraphicsList<Vector4> _colors;

    [Token(Token = "0x40015AD")]
    [FieldOffset(Offset = "0x28")]
    private readonly Storage<AreaLight> _lights;

    [Token(Token = "0x40015AE")]
    [FieldOffset(Offset = "0x30")]
    private FastBoundingSearch _search;

    [Token(Token = "0x1700080E")]
    public int Count
    {
        [Token(Token = "0x6001592")]
        [Address(RVA = "0x4A40930", Offset = "0x4A3F330", VA = "0x184A40930")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001592 token=0x6001592 RVA=0x4A40930"); }
    }

    [Token(Token = "0x6001593")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private AreaLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001593 token=0x6001593 RVA=0x6C2000");
    }

    [Token(Token = "0x6001594")]
    [Address(RVA = "0x4A40980", Offset = "0x4A3F380", VA = "0x184A40980")]
    public AreaLightList(int capacity, bool inverseSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001594 token=0x6001594 RVA=0x4A40980");
    }

    [Token(Token = "0x6001595")]
    [Address(RVA = "0x4A40F10", Offset = "0x4A3F910", VA = "0x184A40F10")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001595 token=0x6001595 RVA=0x4A40F10");
    }

    [Token(Token = "0x6001596")]
    [Address(RVA = "0x4A40F30", Offset = "0x4A3F930", VA = "0x184A40F30")]
    public bool UpdateIfNeeded(out bool gpuBufferHasChanged)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001596 token=0x6001596 RVA=0x4A40F30");
    }

    [Token(Token = "0x6001597")]
    [Address(RVA = "0x4A41020", Offset = "0x4A3FA20", VA = "0x184A41020")]
    public void Set(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001597 token=0x6001597 RVA=0x4A41020");
    }

    [Token(Token = "0x6001598")]
    [Address(RVA = "0x4A41270", Offset = "0x4A3FC70", VA = "0x184A41270")]
    public void Set(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001598 token=0x6001598 RVA=0x4A41270");
    }

    [Token(Token = "0x6001599")]
    [Address(RVA = "0x4A414C0", Offset = "0x4A3FEC0", VA = "0x184A414C0")]
    public void Add(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001599 token=0x6001599 RVA=0x4A414C0");
    }

    [Token(Token = "0x600159A")]
    [Address(RVA = "0x4A41520", Offset = "0x4A3FF20", VA = "0x184A41520")]
    public bool Remove(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159A token=0x600159A RVA=0x4A41520");
    }

    [Token(Token = "0x600159B")]
    [Address(RVA = "0x4A41580", Offset = "0x4A3FF80", VA = "0x184A41580")]
    public bool Changed(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159B token=0x600159B RVA=0x4A41580");
    }

    [Token(Token = "0x600159C")]
    [Address(RVA = "0x4A415E0", Offset = "0x4A3FFE0", VA = "0x184A415E0")]
    public bool FindAndGetResults(Vector3 point, List<AreaLight> results, bool removeAfterFound = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159C token=0x600159C RVA=0x4A415E0");
    }

    [Token(Token = "0x600159D")]
    [Address(RVA = "0x4A41AC0", Offset = "0x4A404C0", VA = "0x184A41AC0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159D token=0x600159D RVA=0x4A41AC0");
    }

    [Token(Token = "0x600159E")]
    [Address(RVA = "0x4A41CB0", Offset = "0x4A406B0", VA = "0x184A41CB0")]
    private void AddInternal(AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159E token=0x600159E RVA=0x4A41CB0");
    }

    [Token(Token = "0x600159F")]
    [Address(RVA = "0x4A420B0", Offset = "0x4A40AB0", VA = "0x184A420B0")]
    private void RemoveInternal(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159F token=0x600159F RVA=0x4A420B0");
    }

    [Token(Token = "0x60015A0")]
    [Address(RVA = "0x4A42270", Offset = "0x4A40C70", VA = "0x184A42270")]
    private void ChangedInternal(int index, AreaLight areaLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A0 token=0x60015A0 RVA=0x4A42270");
    }

    [Token(Token = "0x60015A1")]
    [Address(RVA = "0x4A426E0", Offset = "0x4A410E0", VA = "0x184A426E0")]
    static AreaLightList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A1 token=0x60015A1 RVA=0x4A426E0");
    }
}
