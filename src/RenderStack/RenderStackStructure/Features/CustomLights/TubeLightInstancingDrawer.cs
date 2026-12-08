// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.Features.CustomLights;

[Token(Token = "0x2000340")]
internal sealed class TubeLightInstancingDrawer : IBaseLightDrawer<TubeLight>, IDisposable
{
    [Token(Token = "0x40015C6")]
    private const int DEFAULT_INNER_LIST_CAPACITY = 32;

    [Token(Token = "0x40015C7")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<TubeLight> _toOut;

    [Token(Token = "0x40015C8")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<TubeLight> _toIn;

    [Token(Token = "0x40015C9")]
    [FieldOffset(Offset = "0x20")]
    private readonly MaterialPropertyBlock _block;

    [Token(Token = "0x40015CA")]
    [FieldOffset(Offset = "0x28")]
    private readonly Mesh _mesh;

    [Token(Token = "0x40015CB")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _material;

    [Token(Token = "0x40015CC")]
    [FieldOffset(Offset = "0x38")]
    private readonly TubeLightList _outer;

    [Token(Token = "0x40015CD")]
    [FieldOffset(Offset = "0x40")]
    private readonly TubeLightList _inner;

    [Token(Token = "0x40015CE")]
    [FieldOffset(Offset = "0x48")]
    private Vector3 _position;

    [Token(Token = "0x40015CF")]
    [FieldOffset(Offset = "0x54")]
    private int _onGpuCountInner;

    [Token(Token = "0x40015D0")]
    [FieldOffset(Offset = "0x58")]
    private int _onGpuCountOuter;

    [Token(Token = "0x40015D1")]
    [FieldOffset(Offset = "0x5C")]
    private int _commandCountInner;

    [Token(Token = "0x40015D2")]
    [FieldOffset(Offset = "0x60")]
    private int _commandCountOuter;

    [Token(Token = "0x40015D3")]
    [FieldOffset(Offset = "0x64")]
    private int _commandVersion;

    [Token(Token = "0x17000818")]
    public int Count
    {
        [Token(Token = "0x60015CB")]
        [Address(RVA = "0x4A43B30", Offset = "0x4A42530", VA = "0x184A43B30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015CB token=0x60015CB RVA=0x4A43B30"); }
    }

    [Token(Token = "0x17000819")]
    public int CommandVersion
    {
        [Token(Token = "0x60015CC")]
        [Address(RVA = "0x120DAE0", Offset = "0x120C4E0", VA = "0x18120DAE0", Slot = "5")]
        get
        {
            // Reimplemented token=0x060015CC nativeRVA=0x120DAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._commandVersion;
        }
    }

    [Token(Token = "0x60015CD")]
    [Address(RVA = "0x4A43BD0", Offset = "0x4A425D0", VA = "0x184A43BD0")]
    public TubeLightInstancingDrawer(int capacity, Mesh mesh, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015CD token=0x60015CD RVA=0x4A43BD0");
    }

    [Token(Token = "0x60015CE")]
    [Address(RVA = "0x4A43F80", Offset = "0x4A42980", VA = "0x184A43F80", Slot = "6")]
    public void Add(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015CE token=0x60015CE RVA=0x4A43F80");
    }

    [Token(Token = "0x60015CF")]
    [Address(RVA = "0x4A44100", Offset = "0x4A42B00", VA = "0x184A44100", Slot = "7")]
    public void Remove(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015CF token=0x60015CF RVA=0x4A44100");
    }

    [Token(Token = "0x60015D0")]
    [Address(RVA = "0x4A441C0", Offset = "0x4A42BC0", VA = "0x184A441C0", Slot = "8")]
    public void Changed(TubeLight light)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D0 token=0x60015D0 RVA=0x4A441C0");
    }

    [Token(Token = "0x60015D1")]
    [Address(RVA = "0x4A44280", Offset = "0x4A42C80", VA = "0x184A44280", Slot = "9")]
    public void Update(Vector3 cameraPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D1 token=0x60015D1 RVA=0x4A44280");
    }

    [Token(Token = "0x60015D2")]
    [Address(RVA = "0x4A44770", Offset = "0x4A43170", VA = "0x184A44770", Slot = "10")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D2 token=0x60015D2 RVA=0x4A44770");
    }

    [Token(Token = "0x60015D3")]
    [Address(RVA = "0x4A44930", Offset = "0x4A43330", VA = "0x184A44930", Slot = "11")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D3 token=0x60015D3 RVA=0x4A44930");
    }

    [Token(Token = "0x60015D4")]
    [Address(RVA = "0x4A44970", Offset = "0x4A43370", VA = "0x184A44970")]
    private static bool IsInside(TubeLight light, Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060015D4 token=0x60015D4 RVA=0x4A44970");
    }
}
