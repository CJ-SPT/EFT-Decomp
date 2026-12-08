// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Token(Token = "0x200010D")]
public class WaterObject : RenderStackObject<WaterObject, IWater>
{
    [Token(Token = "0x400086C")]
    [FieldOffset(Offset = "0x20")]
    private MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x400086D")]
    [FieldOffset(Offset = "0x28")]
    private MeshRenderer _renderer;

    [Token(Token = "0x400086E")]
    [FieldOffset(Offset = "0x30")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x17000312")]
    public MeshRenderer Renderer
    {
        [Token(Token = "0x6000745")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000745 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._renderer;
        }
    }

    [Token(Token = "0x17000313")]
    public Mesh Mesh
    {
        [Token(Token = "0x6000746")]
        [Address(RVA = "0x4AC9DF0", Offset = "0x4AC87F0", VA = "0x184AC9DF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000746 token=0x6000746 RVA=0x4AC9DF0"); }
    }

    [Token(Token = "0x17000314")]
    public MaterialPropertyBlock PropertyBlock
    {
        [Token(Token = "0x6000747")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000747 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._propertyBlock;
        }
    }

    [Token(Token = "0x17000315")]
    public bool Enabled
    {
        [Token(Token = "0x6000748")]
        [Address(RVA = "0x4AC9E10", Offset = "0x4AC8810", VA = "0x184AC9E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000748 token=0x6000748 RVA=0x4AC9E10"); }
    }

    [Token(Token = "0x6000749")]
    [Address(RVA = "0x4AC9FD0", Offset = "0x4AC89D0", VA = "0x184AC9FD0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000749 token=0x6000749 RVA=0x4AC9FD0");
    }

    [Token(Token = "0x600074A")]
    [Address(RVA = "0x4AC9FE0", Offset = "0x4AC89E0", VA = "0x184AC9FE0")]
    public void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074A token=0x600074A RVA=0x4AC9FE0");
    }

    [Token(Token = "0x600074B")]
    [Address(RVA = "0x4ACA1B0", Offset = "0x4AC8BB0", VA = "0x184ACA1B0")]
    internal void Prepare()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074B token=0x600074B RVA=0x4ACA1B0");
    }

    [Token(Token = "0x600074C")]
    [Address(RVA = "0x4ACA1C0", Offset = "0x4AC8BC0", VA = "0x184ACA1C0")]
    public WaterObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600074C token=0x600074C RVA=0x4ACA1C0");
    }
}
