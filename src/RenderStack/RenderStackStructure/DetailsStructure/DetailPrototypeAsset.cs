// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002D5")]
public abstract class DetailPrototypeAsset : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x20002D6")]
    public struct Lod
    {
        [Token(Token = "0x40012B6")]
        [FieldOffset(Offset = "0x0")]
        public Mesh Mesh;

        [Token(Token = "0x40012B7")]
        [FieldOffset(Offset = "0x8")]
        public Shader Shader;

        [Token(Token = "0x40012B8")]
        [FieldOffset(Offset = "0x10")]
        [Range(0f, 1f)]
        public float MinScreenSize;
    }

    [Token(Token = "0x40012B3")]
    public const int MaxLods = 4;

    [Token(Token = "0x40012B4")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Lod[] _lods;

    [Token(Token = "0x40012B5")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private bool _castShadows;

    [Token(Token = "0x1700076A")]
    public int LodCount
    {
        [Token(Token = "0x6001305")]
        [Address(RVA = "0x4B7AAC0", Offset = "0x4B794C0", VA = "0x184B7AAC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001305 token=0x6001305 RVA=0x4B7AAC0"); }
    }

    [Token(Token = "0x1700076B")]
    public bool CastShadows
    {
        [Token(Token = "0x6001307")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        get
        {
            // Reimplemented token=0x06001307 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._castShadows;
        }
    }

    [Token(Token = "0x1700076C")]
    public virtual bool CanMove
    {
        [Token(Token = "0x6001308")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x06001308 nativeRVA=0x6C3680.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x1700076D")]
    public virtual Color TerrainHealthyColor
    {
        [Token(Token = "0x6001309")]
        [Address(RVA = "0x4B7CFB0", Offset = "0x4B7B9B0", VA = "0x184B7CFB0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001309 token=0x6001309 RVA=0x4B7CFB0"); }
    }

    [Token(Token = "0x1700076E")]
    public virtual Color TerrainDryColor
    {
        [Token(Token = "0x600130A")]
        [Address(RVA = "0x4B7CFB0", Offset = "0x4B7B9B0", VA = "0x184B7CFB0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130A token=0x600130A RVA=0x4B7CFB0"); }
    }

    [Token(Token = "0x1700076F")]
    public abstract Texture2D TerrainTexture
    {
        [Token(Token = "0x600130B")]
        get;
    }

    [Token(Token = "0x6001306")]
    [Address(RVA = "0x4B7CF60", Offset = "0x4B7B960", VA = "0x184B7CF60")]
    public Lod GetLod(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001306 token=0x6001306 RVA=0x4B7CF60");
    }

    [Token(Token = "0x600130C")]
    [Address(RVA = "0x4B7CFC0", Offset = "0x4B7B9C0", VA = "0x184B7CFC0")]
    internal bool TryGetLod(int index, out Lod lod)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130C token=0x600130C RVA=0x4B7CFC0");
    }

    [Token(Token = "0x600130D")]
    [Address(RVA = "0x4B7D1F0", Offset = "0x4B7BBF0", VA = "0x184B7D1F0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130D token=0x600130D RVA=0x4B7D1F0");
    }

    [Token(Token = "0x600130E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    protected virtual void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130E token=0x600130E RVA=0x6C2000");
    }

    [Token(Token = "0x600130F")]
    [Address(RVA = "0x4B7D460", Offset = "0x4B7BE60", VA = "0x184B7D460")]
    protected DetailPrototypeAsset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600130F token=0x600130F RVA=0x4B7D460");
    }
}
