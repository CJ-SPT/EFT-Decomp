// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DecalsStructure;

[Token(Token = "0x2000319")]
internal sealed class DecalBatch : IDisposable
{
    [Token(Token = "0x40014AC")]
    public const int MaxMainArrays = 25;

    [Token(Token = "0x40014AD")]
    public const int MaxBumpArrays = 12;

    [Token(Token = "0x40014AE")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int InstancesId;

    [Token(Token = "0x40014AF")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int MaterialsId;

    [Token(Token = "0x40014B0")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int IndicesId;

    [Token(Token = "0x40014B1")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int StartId;

    [Token(Token = "0x40014B2")]
    [FieldOffset(Offset = "0x10")]
    private readonly Texture2DListStorage _mainTextures;

    [Token(Token = "0x40014B3")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2DListStorage _bumpTextures;

    [Token(Token = "0x40014B4")]
    [FieldOffset(Offset = "0x20")]
    private readonly DecalRenderState _state;

    [Token(Token = "0x40014B5")]
    [FieldOffset(Offset = "0x40")]
    private readonly float _mipBias;

    [Token(Token = "0x40014B6")]
    [FieldOffset(Offset = "0x48")]
    private readonly Material _material;

    [Token(Token = "0x40014B7")]
    [FieldOffset(Offset = "0x50")]
    private readonly MaterialPropertyBlock _properties;

    [Token(Token = "0x40014B8")]
    [FieldOffset(Offset = "0x58")]
    private readonly GraphicsList<DecalData.InstanceData> _instances;

    [Token(Token = "0x40014B9")]
    [FieldOffset(Offset = "0x60")]
    private readonly GraphicsList<DecalData.MaterialData> _materials;

    [Token(Token = "0x40014BA")]
    [FieldOffset(Offset = "0x68")]
    private readonly GraphicsList<uint4> _indices;

    [Token(Token = "0x40014BB")]
    [FieldOffset(Offset = "0x70")]
    private int _start;

    [Token(Token = "0x40014BC")]
    [FieldOffset(Offset = "0x74")]
    private int _count;

    [Token(Token = "0x40014BD")]
    [FieldOffset(Offset = "0x78")]
    private int _mainVersion;

    [Token(Token = "0x40014BE")]
    [FieldOffset(Offset = "0x7C")]
    private int _bumpVersion;

    [Token(Token = "0x170007E1")]
    public DecalRenderState State
    {
        [Token(Token = "0x60014B1")]
        [Address(RVA = "0x12AE6B0", Offset = "0x12AD0B0", VA = "0x1812AE6B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B1 token=0x60014B1 RVA=0x12AE6B0"); }
    }

    [Token(Token = "0x170007E2")]
    public int Count
    {
        [Token(Token = "0x60014B2")]
        [Address(RVA = "0x1A08D10", Offset = "0x1A07710", VA = "0x181A08D10")]
        get
        {
            // Reimplemented token=0x060014B2 nativeRVA=0x1A08D10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._count;
        }
    }

    [Token(Token = "0x60014B3")]
    [Address(RVA = "0x4A29850", Offset = "0x4A28250", VA = "0x184A29850")]
    public DecalBatch(
        DecalRenderState state,
        Texture2DListStorage mainTextures,
        Texture2DListStorage bumpTextures,
        float mipBias,
        GraphicsList<DecalData.InstanceData> instances,
        GraphicsList<DecalData.MaterialData> materials,
        GraphicsList<uint4> indices
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B3 token=0x60014B3 RVA=0x4A29850");
    }

    [Token(Token = "0x60014B4")]
    [Address(RVA = "0x4A29BC0", Offset = "0x4A285C0", VA = "0x184A29BC0")]
    public bool SetRange(int start, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B4 token=0x60014B4 RVA=0x4A29BC0");
    }

    [Token(Token = "0x60014B5")]
    [Address(RVA = "0x4A29BF0", Offset = "0x4A285F0", VA = "0x184A29BF0")]
    public bool UpdateIfNeeded()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B5 token=0x60014B5 RVA=0x4A29BF0");
    }

    [Token(Token = "0x60014B6")]
    [Address(RVA = "0x4A29D30", Offset = "0x4A28730", VA = "0x184A29D30")]
    public void Render(CommandBuffer buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B6 token=0x60014B6 RVA=0x4A29D30");
    }

    [Token(Token = "0x60014B7")]
    [Address(RVA = "0x4A2A090", Offset = "0x4A28A90", VA = "0x184A2A090", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B7 token=0x60014B7 RVA=0x4A2A090");
    }

    [Token(Token = "0x60014B8")]
    [Address(RVA = "0x4A2A0F0", Offset = "0x4A28AF0", VA = "0x184A2A0F0")]
    private Material CreateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B8 token=0x60014B8 RVA=0x4A2A0F0");
    }

    [Token(Token = "0x60014B9")]
    [Address(RVA = "0x4A2A380", Offset = "0x4A28D80", VA = "0x184A2A380")]
    private void Bind(Texture2DListStorage storage, string role, int maxArrays)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014B9 token=0x60014B9 RVA=0x4A2A380");
    }

    [Token(Token = "0x60014BA")]
    [Address(RVA = "0x4A2A610", Offset = "0x4A29010", VA = "0x184A2A610")]
    static DecalBatch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060014BA token=0x60014BA RVA=0x4A2A610");
    }
}
