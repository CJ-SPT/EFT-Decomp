// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000339")]
internal sealed class AreaLightSingleDrawer : IBaseLightDrawer<AreaLight>, IDisposable
{
    [Token(Token = "0x40015AF")]
    private const int STENCIL_VALUE = 192;

    [Token(Token = "0x40015B0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _currentInstanceID;

    [Token(Token = "0x40015B1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _stencilValueId;

    [Token(Token = "0x40015B2")]
    [FieldOffset(Offset = "0x10")]
    private readonly Mesh _mesh;

    [Token(Token = "0x40015B3")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40015B4")]
    [FieldOffset(Offset = "0x20")]
    private readonly AreaLightList _list;

    [Token(Token = "0x40015B5")]
    [FieldOffset(Offset = "0x28")]
    private int _onGpuCount;

    [Token(Token = "0x40015B6")]
    [FieldOffset(Offset = "0x2C")]
    private int _commandCount;

    [Token(Token = "0x40015B7")]
    [FieldOffset(Offset = "0x30")]
    private int _commandVersion;

    [Token(Token = "0x1700080F")]
    public int Count
    {
        [Token(Token = "0x60015A2")]
        [Address(RVA = "0x4A427A0", Offset = "0x4A411A0", VA = "0x184A427A0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A2 token=0x60015A2 RVA=0x4A427A0"); }
    }

    [Token(Token = "0x17000810")]
    public int CommandVersion
    {
        [Token(Token = "0x60015A3")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x060015A3 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._commandVersion;
        }
    }

    [Token(Token = "0x60015A4")]
    [Address(RVA = "0x4A427F0", Offset = "0x4A411F0", VA = "0x184A427F0")]
    public AreaLightSingleDrawer(int capacity, Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A4 token=0x60015A4 RVA=0x4A427F0");
    }

    [Token(Token = "0x60015A5")]
    [Address(RVA = "0x4A429C0", Offset = "0x4A413C0", VA = "0x184A429C0", Slot = "6")]
    public void Add(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A5 token=0x60015A5 RVA=0x4A429C0");
    }

    [Token(Token = "0x60015A6")]
    [Address(RVA = "0x4A42A20", Offset = "0x4A41420", VA = "0x184A42A20", Slot = "7")]
    public void Remove(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A6 token=0x60015A6 RVA=0x4A42A20");
    }

    [Token(Token = "0x60015A7")]
    [Address(RVA = "0x4A42A80", Offset = "0x4A41480", VA = "0x184A42A80", Slot = "8")]
    public void Changed(AreaLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A7 token=0x60015A7 RVA=0x4A42A80");
    }

    [Token(Token = "0x60015A8")]
    [Address(RVA = "0x4A42AE0", Offset = "0x4A414E0", VA = "0x184A42AE0", Slot = "9")]
    public void Update(Vector3 cameraPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A8 token=0x60015A8 RVA=0x4A42AE0");
    }

    [Token(Token = "0x60015A9")]
    [Address(RVA = "0x4A42B70", Offset = "0x4A41570", VA = "0x184A42B70", Slot = "10")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015A9 token=0x60015A9 RVA=0x4A42B70");
    }

    [Token(Token = "0x60015AA")]
    [Address(RVA = "0x4A42E80", Offset = "0x4A41880", VA = "0x184A42E80", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AA token=0x60015AA RVA=0x4A42E80");
    }

    [Token(Token = "0x60015AB")]
    [Address(RVA = "0x4A42EA0", Offset = "0x4A418A0", VA = "0x184A42EA0")]
    static AreaLightSingleDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015AB token=0x60015AB RVA=0x4A42EA0");
    }
}
