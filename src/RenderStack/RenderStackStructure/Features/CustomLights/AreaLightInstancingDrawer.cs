// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000337")]
internal sealed class AreaLightInstancingDrawer : IBaseLightDrawer<AreaLight>, IDisposable
{
    [Token(Token = "0x4001599")]
    private const int DEFAULT_INNER_LIST_CAPACITY = 32;

    [Token(Token = "0x400159A")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<AreaLight> _toOut;

    [Token(Token = "0x400159B")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<AreaLight> _toIn;

    [Token(Token = "0x400159C")]
    [FieldOffset(Offset = "0x20")]
    private readonly MaterialPropertyBlock _block;

    [Token(Token = "0x400159D")]
    [FieldOffset(Offset = "0x28")]
    private readonly Mesh _mesh;

    [Token(Token = "0x400159E")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x400159F")]
    [FieldOffset(Offset = "0x38")]
    private readonly AreaLightList _outer;

    [Token(Token = "0x40015A0")]
    [FieldOffset(Offset = "0x40")]
    private readonly AreaLightList _inner;

    [Token(Token = "0x40015A1")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _position;

    [Token(Token = "0x40015A2")]
    [FieldOffset(Offset = "0x54")]
    private int _onGpuCountInner;

    [Token(Token = "0x40015A3")]
    [FieldOffset(Offset = "0x58")]
    private int _onGpuCountOuter;

    [Token(Token = "0x40015A4")]
    [FieldOffset(Offset = "0x5C")]
    private int _commandCountInner;

    [Token(Token = "0x40015A5")]
    [FieldOffset(Offset = "0x60")]
    private int _commandCountOuter;

    [Token(Token = "0x40015A6")]
    [FieldOffset(Offset = "0x64")]
    private int _commandVersion;

    [Token(Token = "0x1700080C")]
    public int Count
    {
        [Token(Token = "0x6001588")]
        [Address(RVA = "0x4A3F9E0", Offset = "0x4A3E3E0", VA = "0x184A3F9E0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001588 token=0x6001588 RVA=0x4A3F9E0"); }
    }

    [Token(Token = "0x1700080D")]
    public int CommandVersion
    {
        [Token(Token = "0x6001589")]
        [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0", Slot = "5")]
        get
        {
            // Reimplemented token=0x06001589 nativeRVA=0x120DAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._commandVersion;
        }
    }

    [Token(Token = "0x600158A")]
    [Address(RVA = "0x4A3FA80", Offset = "0x4A3E480", VA = "0x184A3FA80")]
    public AreaLightInstancingDrawer(int capacity, Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158A token=0x600158A RVA=0x4A3FA80");
    }

    [Token(Token = "0x600158B")]
    [Address(RVA = "0x4A3FE30", Offset = "0x4A3E830", VA = "0x184A3FE30", Slot = "6")]
    public void Add(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158B token=0x600158B RVA=0x4A3FE30");
    }

    [Token(Token = "0x600158C")]
    [Address(RVA = "0x4A3FFB0", Offset = "0x4A3E9B0", VA = "0x184A3FFB0", Slot = "7")]
    public void Remove(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158C token=0x600158C RVA=0x4A3FFB0");
    }

    [Token(Token = "0x600158D")]
    [Address(RVA = "0x4A40070", Offset = "0x4A3EA70", VA = "0x184A40070", Slot = "8")]
    public void Changed(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158D token=0x600158D RVA=0x4A40070");
    }

    [Token(Token = "0x600158E")]
    [Address(RVA = "0x4A40130", Offset = "0x4A3EB30", VA = "0x184A40130", Slot = "9")]
    public void Update(Vector3 cameraPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158E token=0x600158E RVA=0x4A40130");
    }

    [Token(Token = "0x600158F")]
    [Address(RVA = "0x4A40620", Offset = "0x4A3F020", VA = "0x184A40620", Slot = "10")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158F token=0x600158F RVA=0x4A40620");
    }

    [Token(Token = "0x6001590")]
    [Address(RVA = "0x4A407E0", Offset = "0x4A3F1E0", VA = "0x184A407E0", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001590 token=0x6001590 RVA=0x4A407E0");
    }

    [Token(Token = "0x6001591")]
    [Address(RVA = "0x4A40820", Offset = "0x4A3F220", VA = "0x184A40820")]
    private static bool IsInside(AreaLight light, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001591 token=0x6001591 RVA=0x4A40820");
    }
}
