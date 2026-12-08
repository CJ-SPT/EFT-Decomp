// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20002AE")]
public abstract class NavGraphVoxelBase
{
    [Token(Token = "0x4000DBC")]
    public const float SIZE = 10f;

    [Token(Token = "0x4000DBD")]
    public const float SIZE_Y = 5f;

    [Token(Token = "0x4000DBE")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 Position;

    [Token(Token = "0x4000DBF")]
    [FieldOffset(Offset = "0x1C")]
    public ushort IndexX;

    [Token(Token = "0x4000DC0")]
    [FieldOffset(Offset = "0x1E")]
    public ushort IndexZ;

    [Token(Token = "0x4000DC1")]
    [FieldOffset(Offset = "0x20")]
    public ushort IndexY;

    [Token(Token = "0x4000DC2")]
    [FieldOffset(Offset = "0x22")]
    public ushort Id;

    [Token(Token = "0x6000FD0")]
    [Address(RVA = "0x22D9670", Offset = "0x22D8070", VA = "0x1822D9670")]
    protected NavGraphVoxelBase(Vector3 pos, int indexX, int indexY, int indexZ, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FD0 token=0x6000FD0 RVA=0x22D9670");
    }
}
