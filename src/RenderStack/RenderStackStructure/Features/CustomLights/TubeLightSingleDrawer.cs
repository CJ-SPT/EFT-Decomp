// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000342")]
internal sealed class TubeLightSingleDrawer : IBaseLightDrawer<TubeLight>, IDisposable
{
    [Token(Token = "0x40015DC")]
    private const int STENCIL_VALUE = 192;

    [Token(Token = "0x40015DD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _currentInstanceID;

    [Token(Token = "0x40015DE")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _stencilValueId;

    [Token(Token = "0x40015DF")]
    [FieldOffset(Offset = "0x10")]
    private readonly Mesh _mesh;

    [Token(Token = "0x40015E0")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40015E1")]
    [FieldOffset(Offset = "0x20")]
    private readonly TubeLightList _list;

    [Token(Token = "0x40015E2")]
    [FieldOffset(Offset = "0x28")]
    private int _onGpuCount;

    [Token(Token = "0x40015E3")]
    [FieldOffset(Offset = "0x2C")]
    private int _commandCount;

    [Token(Token = "0x40015E4")]
    [FieldOffset(Offset = "0x30")]
    private int _commandVersion;

    [Token(Token = "0x1700081B")]
    public int Count
    {
        [Token(Token = "0x60015E5")]
        [Address(RVA = "0x4A468B0", Offset = "0x4A452B0", VA = "0x184A468B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E5 token=0x60015E5 RVA=0x4A468B0"); }
    }

    [Token(Token = "0x1700081C")]
    public int CommandVersion
    {
        [Token(Token = "0x60015E6")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0", Slot = "5")]
        get
        {
            // Reimplemented token=0x060015E6 nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._commandVersion;
        }
    }

    [Token(Token = "0x60015E7")]
    [Address(RVA = "0x4A46900", Offset = "0x4A45300", VA = "0x184A46900")]
    public TubeLightSingleDrawer(int capacity, Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E7 token=0x60015E7 RVA=0x4A46900");
    }

    [Token(Token = "0x60015E8")]
    [Address(RVA = "0x4A46AD0", Offset = "0x4A454D0", VA = "0x184A46AD0", Slot = "6")]
    public void Add(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E8 token=0x60015E8 RVA=0x4A46AD0");
    }

    [Token(Token = "0x60015E9")]
    [Address(RVA = "0x4A46B30", Offset = "0x4A45530", VA = "0x184A46B30", Slot = "7")]
    public void Remove(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015E9 token=0x60015E9 RVA=0x4A46B30");
    }

    [Token(Token = "0x60015EA")]
    [Address(RVA = "0x4A46B90", Offset = "0x4A45590", VA = "0x184A46B90", Slot = "8")]
    public void Changed(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EA token=0x60015EA RVA=0x4A46B90");
    }

    [Token(Token = "0x60015EB")]
    [Address(RVA = "0x4A46BF0", Offset = "0x4A455F0", VA = "0x184A46BF0", Slot = "9")]
    public void Update(Vector3 cameraPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EB token=0x60015EB RVA=0x4A46BF0");
    }

    [Token(Token = "0x60015EC")]
    [Address(RVA = "0x4A46C80", Offset = "0x4A45680", VA = "0x184A46C80", Slot = "10")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EC token=0x60015EC RVA=0x4A46C80");
    }

    [Token(Token = "0x60015ED")]
    [Address(RVA = "0x4A46F90", Offset = "0x4A45990", VA = "0x184A46F90", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015ED token=0x60015ED RVA=0x4A46F90");
    }

    [Token(Token = "0x60015EE")]
    [Address(RVA = "0x4A46FB0", Offset = "0x4A459B0", VA = "0x184A46FB0")]
    static TubeLightSingleDrawer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015EE token=0x60015EE RVA=0x4A46FB0");
    }
}
