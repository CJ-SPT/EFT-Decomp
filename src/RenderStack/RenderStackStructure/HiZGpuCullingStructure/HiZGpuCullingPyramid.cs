// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001E8")]
internal sealed class HiZGpuCullingPyramid : IDisposable
{
    [Token(Token = "0x4000E67")]
    public const int TileSize = 64;

    [Token(Token = "0x4000E68")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _name;

    [Token(Token = "0x4000E69")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _maxMipCount;

    [Token(Token = "0x4000E6A")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture _texture;

    [Token(Token = "0x4000E6B")]
    [FieldOffset(Offset = "0x28")]
    private Vector2Int _size;

    [Token(Token = "0x4000E6C")]
    [FieldOffset(Offset = "0x30")]
    private Vector2Int _allocatedSize;

    [Token(Token = "0x4000E6D")]
    [FieldOffset(Offset = "0x38")]
    private int _maxMip;

    [Token(Token = "0x170005BE")]
    public RenderTexture Texture
    {
        [Token(Token = "0x6000DB3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000DB3 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._texture;
        }
    }

    [Token(Token = "0x170005BF")]
    public Vector2Int Size
    {
        [Token(Token = "0x6000DB4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB4 token=0x6000DB4 RVA=0x7246A0"); }
    }

    [Token(Token = "0x170005C0")]
    public Vector2Int AllocatedSize
    {
        [Token(Token = "0x6000DB5")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB5 token=0x6000DB5 RVA=0x78C440"); }
    }

    [Token(Token = "0x170005C1")]
    public int MaxMip
    {
        [Token(Token = "0x6000DB6")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get
        {
            // Reimplemented token=0x06000DB6 nativeRVA=0x871A70.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._maxMip;
        }
    }

    [Token(Token = "0x6000DB7")]
    [Address(RVA = "0x4B31B10", Offset = "0x4B30510", VA = "0x184B31B10")]
    public HiZGpuCullingPyramid(string cameraName, int maxMipCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB7 token=0x6000DB7 RVA=0x4B31B10");
    }

    [Token(Token = "0x6000DB8")]
    [Address(RVA = "0x4B31BC0", Offset = "0x4B305C0", VA = "0x184B31BC0")]
    public bool SyncToSize(Vector2Int requestedSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB8 token=0x6000DB8 RVA=0x4B31BC0");
    }

    [Token(Token = "0x6000DB9")]
    [Address(RVA = "0x4B32050", Offset = "0x4B30A50", VA = "0x184B32050", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DB9 token=0x6000DB9 RVA=0x4B32050");
    }

    [Token(Token = "0x6000DBA")]
    [Address(RVA = "0x4B32050", Offset = "0x4B30A50", VA = "0x184B32050")]
    private void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DBA token=0x6000DBA RVA=0x4B32050");
    }

    [Token(Token = "0x6000DBB")]
    [Address(RVA = "0x4B320A0", Offset = "0x4B30AA0", VA = "0x184B320A0")]
    private static RenderTexture Create(string name, Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DBB token=0x6000DBB RVA=0x4B320A0");
    }

    [Token(Token = "0x6000DBC")]
    [Address(RVA = "0x4B32300", Offset = "0x4B30D00", VA = "0x184B32300")]
    private static int CalculateMaxMip(Vector2Int size, int maxMipCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DBC token=0x6000DBC RVA=0x4B32300");
    }

    [Token(Token = "0x6000DBD")]
    [Address(RVA = "0x4B32340", Offset = "0x4B30D40", VA = "0x184B32340")]
    private static int AlignToTile(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DBD token=0x6000DBD RVA=0x4B32340");
    }
}
