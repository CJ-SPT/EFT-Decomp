// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000DB8")]
[ExecuteInEditMode]
public class VoxelAmbientTest : MonoBehaviour
{
    [Token(Token = "0x2000DB9")]
    private class Image
    {
        [Token(Token = "0x40053BD")]
        [FieldOffset(Offset = "0x10")]
        private int _pixelsX;

        [Token(Token = "0x40053BE")]
        [FieldOffset(Offset = "0x14")]
        private int _pixelsY;

        [Token(Token = "0x40053BF")]
        [FieldOffset(Offset = "0x18")]
        private int _pixelsZ;

        [Token(Token = "0x40053C0")]
        [FieldOffset(Offset = "0x1C")]
        private int _heightWidthLayer;

        [Token(Token = "0x6005DC2")]
        [Address(RVA = "0x1FC6460", Offset = "0x1FC4E60", VA = "0x181FC6460")]
        public Image(int pixelsX, int pixelsY, int pixelsZ)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC2 token=0x6005DC2 RVA=0x1FC6460");
        }

        [Token(Token = "0x6005DC3")]
        [Address(RVA = "0x1FC6480", Offset = "0x1FC4E80", VA = "0x181FC6480")]
        public bool[] GetObstacles(Transform gridPosition)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC3 token=0x6005DC3 RVA=0x1FC6480");
        }

        [Token(Token = "0x6005DC4")]
        [Address(RVA = "0x1FC6950", Offset = "0x1FC5350", VA = "0x181FC6950")]
        public LinkedList<int> GetSunLight(bool[] obstacles)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC4 token=0x6005DC4 RVA=0x1FC6950");
        }

        [Token(Token = "0x6005DC5")]
        [Address(RVA = "0x1FC6D90", Offset = "0x1FC5790", VA = "0x181FC6D90")]
        public float[] GetLight(bool[] obstacles, LinkedList<int> lights, int[][] axes, float[] intensities)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC5 token=0x6005DC5 RVA=0x1FC6D90");
        }

        [Token(Token = "0x6005DC6")]
        [Address(RVA = "0x1FC76D0", Offset = "0x1FC60D0", VA = "0x181FC76D0")]
        public Color[] GetDirected(float[] array, int[][] axes, Vector3[] vectors, float NormalContrast)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC6 token=0x6005DC6 RVA=0x1FC76D0");
        }

        [Token(Token = "0x6005DC7")]
        [Address(RVA = "0x1FC7BD0", Offset = "0x1FC65D0", VA = "0x181FC7BD0")]
        public Color[] BlurImage(Color[] pixels, int size)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC7 token=0x6005DC7 RVA=0x1FC7BD0");
        }

        [Token(Token = "0x6005DC8")]
        [Address(RVA = "0x1FC8290", Offset = "0x1FC6C90", VA = "0x181FC8290")]
        public Color[] Downsample(Color[] pixels, int samples, out Image im)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC8 token=0x6005DC8 RVA=0x1FC8290");
        }

        [Token(Token = "0x6005DC9")]
        [Address(RVA = "0x1FC85D0", Offset = "0x1FC6FD0", VA = "0x181FC85D0")]
        private int GetID(int x, int y, int z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC9 token=0x6005DC9 RVA=0x1FC85D0");
        }

        [Token(Token = "0x6005DCA")]
        [Address(RVA = "0x1FC85F0", Offset = "0x1FC6FF0", VA = "0x181FC85F0")]
        private void GetComp(int id, out int x, out int y, out int z)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DCA token=0x6005DCA RVA=0x1FC85F0");
        }

        [Token(Token = "0x6005DCB")]
        [Address(RVA = "0x1FC8690", Offset = "0x1FC7090", VA = "0x181FC8690")]
        public Texture3D GetTex(Color[] pixels)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DCB token=0x6005DCB RVA=0x1FC8690");
        }
    }

    [Token(Token = "0x40053B0")]
    [FieldOffset(Offset = "0x20")]
    public int PixelsX;

    [Token(Token = "0x40053B1")]
    [FieldOffset(Offset = "0x24")]
    public int PixelsY;

    [Token(Token = "0x40053B2")]
    [FieldOffset(Offset = "0x28")]
    public int PixelsZ;

    [Token(Token = "0x40053B3")]
    [FieldOffset(Offset = "0x2C")]
    [Space]
    public int Upsample;

    [Token(Token = "0x40053B4")]
    [FieldOffset(Offset = "0x30")]
    [Space]
    public float LightRange;

    [Token(Token = "0x40053B5")]
    [FieldOffset(Offset = "0x34")]
    public float NormalsContrast;

    [Token(Token = "0x40053B6")]
    [FieldOffset(Offset = "0x38")]
    public float WallLightness;

    [Token(Token = "0x40053B7")]
    [FieldOffset(Offset = "0x40")]
    [Space]
    public Transform GridPosition;

    [Token(Token = "0x40053B8")]
    [FieldOffset(Offset = "0x48")]
    public Material Material;

    [Token(Token = "0x40053B9")]
    [FieldOffset(Offset = "0x50")]
    public Texture3D Tex;

    [Token(Token = "0x40053BA")]
    [FieldOffset(Offset = "0x58")]
    public Vector4 DebugVec;

    [Token(Token = "0x40053BB")]
    [FieldOffset(Offset = "0x68")]
    public bool DebugDrawGrid;

    [Token(Token = "0x40053BC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTex;

    [Token(Token = "0x6005DBB")]
    [Address(RVA = "0x1FC4FC0", Offset = "0x1FC39C0", VA = "0x181FC4FC0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DBB token=0x6005DBB RVA=0x1FC4FC0");
    }

    [Token(Token = "0x6005DBC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DBC token=0x6005DBC RVA=0x6C2000");
    }

    [Token(Token = "0x6005DBD")]
    [Address(RVA = "0x1FC53B0", Offset = "0x1FC3DB0", VA = "0x181FC53B0")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DBD token=0x6005DBD RVA=0x1FC53B0");
    }

    [Token(Token = "0x6005DBE")]
    [Address(RVA = "0x1FC5860", Offset = "0x1FC4260", VA = "0x181FC5860")]
    private bool[] GetGrid()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DBE token=0x6005DBE RVA=0x1FC5860");
    }

    [Token(Token = "0x6005DBF")]
    [Address(RVA = "0x1FC5E20", Offset = "0x1FC4820", VA = "0x181FC5E20")]
    private void GetArrays(float lightRange, out int[][] axes, out float[] intensities, out Vector3[] vectors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DBF token=0x6005DBF RVA=0x1FC5E20");
    }

    [Token(Token = "0x6005DC0")]
    [Address(RVA = "0x1FC63A0", Offset = "0x1FC4DA0", VA = "0x181FC63A0")]
    public VoxelAmbientTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC0 token=0x6005DC0 RVA=0x1FC63A0");
    }

    [Token(Token = "0x6005DC1")]
    [Address(RVA = "0x1FC6400", Offset = "0x1FC4E00", VA = "0x181FC6400")]
    static VoxelAmbientTest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005DC1 token=0x6005DC1 RVA=0x1FC6400");
    }
}
