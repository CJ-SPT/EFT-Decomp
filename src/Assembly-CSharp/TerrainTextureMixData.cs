// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;
using JBooth.MicroSplat;
using UnityEngine;

[Token(Token = "0x200099B")]
public class TerrainTextureMixData
{
    [Token(Token = "0x4003837")]
    [FieldOffset(Offset = "0x10")]
    public byte[,] data;

    [Token(Token = "0x4003838")]
    [FieldOffset(Offset = "0x18")]
    public Vector3 size;

    [Token(Token = "0x4003839")]
    [FieldOffset(Offset = "0x24")]
    public int alphamapWidth;

    [Token(Token = "0x400383A")]
    [FieldOffset(Offset = "0x28")]
    public int alphamapHeight;

    [Token(Token = "0x400383B")]
    [FieldOffset(Offset = "0x0")]
    private static float[] _preallocatedTextureMixData;

    [Token(Token = "0x6004521")]
    [Address(RVA = "0x1D94BF0", Offset = "0x1D935F0", VA = "0x181D94BF0")]
    public int GetTextureMix(Vector3 worldPos, Vector3 terrainWorldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004521 token=0x6004521 RVA=0x1D94BF0");
    }

    [Token(Token = "0x6004522")]
    [Address(RVA = "0x1D94E20", Offset = "0x1D93820", VA = "0x181D94E20")]
    public static TerrainTextureMixData LoadFromAsset(TextAsset asset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004522 token=0x6004522 RVA=0x1D94E20");
    }

    [Token(Token = "0x6004523")]
    [Address(RVA = "0x1D94F80", Offset = "0x1D93980", VA = "0x181D94F80")]
    public static void CreateTextureMixDataAsset(string path, MicroSplatTerrain terrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004523 token=0x6004523 RVA=0x1D94F80");
    }

    [Token(Token = "0x6004524")]
    [Address(RVA = "0x1D95290", Offset = "0x1D93C90", VA = "0x181D95290")]
    private static TerrainTextureMixData CalculateMicrosplatTextureMixData(MicroSplatTerrain terrain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004524 token=0x6004524 RVA=0x1D95290");
    }

    [Token(Token = "0x6004525")]
    [Address(RVA = "0x1D95640", Offset = "0x1D94040", VA = "0x181D95640")]
    private static int GetTextureMix(Vector3 worldPos, TerrainData terrainData, Vector3 terrainWorldPosition, ref float[] result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004525 token=0x6004525 RVA=0x1D95640");
    }

    [Token(Token = "0x6004526")]
    [Address(RVA = "0x1D95990", Offset = "0x1D94390", VA = "0x181D95990")]
    public static int GetMainTexture(Vector3 worldPos, TerrainData terrainData, Vector3 terrainWorldPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004526 token=0x6004526 RVA=0x1D95990");
    }

    [Token(Token = "0x6004527")]
    [Address(RVA = "0x1D95B00", Offset = "0x1D94500", VA = "0x181D95B00")]
    public void Serialize(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004527 token=0x6004527 RVA=0x1D95B00");
    }

    [Token(Token = "0x6004528")]
    [Address(RVA = "0x1D95C40", Offset = "0x1D94640", VA = "0x181D95C40")]
    public void Deserialize(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004528 token=0x6004528 RVA=0x1D95C40");
    }

    [Token(Token = "0x6004529")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TerrainTextureMixData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004529 token=0x6004529 RVA=0x6C2000");
    }

    [Token(Token = "0x600452A")]
    [Address(RVA = "0x1D95E50", Offset = "0x1D94850", VA = "0x181D95E50")]
    static TerrainTextureMixData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600452A token=0x600452A RVA=0x1D95E50");
    }
}
