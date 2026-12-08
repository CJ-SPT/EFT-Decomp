// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Serializable]
[Token(Token = "0x2002234")]
public class WaterObject
{
    [Token(Token = "0x400C4B7")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private MeshRenderer _renderer;

    [Token(Token = "0x400C4B8")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private MeshFilter _meshFilter;

    [Token(Token = "0x17001F8B")]
    public MeshRenderer Renderer
    {
        [Token(Token = "0x600DC39")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600DC39 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderer;
        }
    }

    [Token(Token = "0x17001F8C")]
    public MeshFilter MeshFilter
    {
        [Token(Token = "0x600DC3A")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DC3A nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._meshFilter;
        }
    }

    [Token(Token = "0x17001F8D")]
    public Mesh Mesh
    {
        [Token(Token = "0x600DC3B")]
        [Address(RVA = "0xBFB110", Offset = "0xBF9B10", VA = "0x180BFB110")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC3B token=0x600DC3B RVA=0xBFB110"); }
    }

    [Token(Token = "0x17001F8E")]
    public bool Enabled
    {
        [Token(Token = "0x600DC3C")]
        [Address(RVA = "0xBFB130", Offset = "0xBF9B30", VA = "0x180BFB130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC3C token=0x600DC3C RVA=0xBFB130"); }
    }

    [Token(Token = "0x600DC3D")]
    [Address(RVA = "0x6FF8D0", Offset = "0x6FE2D0", VA = "0x1806FF8D0")]
    public WaterObject(MeshRenderer renderer, MeshFilter meshFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC3D token=0x600DC3D RVA=0x6FF8D0");
    }
}
