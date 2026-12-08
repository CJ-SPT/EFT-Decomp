// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.DetailsStructure;

[Token(Token = "0x20002F6")]
internal static class DetailTerrainUnpack
{
    [Token(Token = "0x20002F7")]
    public readonly struct Sink
    {
        [Token(Token = "0x40013B6")]
        private const int VectorCount = 64;

        [Token(Token = "0x40013B7")]
        [FieldOffset(Offset = "0x0")]
        private readonly Vector4[] _scales;

        [Token(Token = "0x40013B8")]
        [FieldOffset(Offset = "0x8")]
        private readonly float _strength;

        [Token(Token = "0x40013B9")]
        [FieldOffset(Offset = "0xC")]
        private readonly int _fullCount;

        [Token(Token = "0x1700079E")]
        public static Sink None
        {
            [Token(Token = "0x60013E4")]
            [Address(RVA = "0x4B91F90", Offset = "0x4B90990", VA = "0x184B91F90")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E4 token=0x60013E4 RVA=0x4B91F90"); }
        }

        [Token(Token = "0x60013E3")]
        [Address(RVA = "0x4B91F30", Offset = "0x4B90930", VA = "0x184B91F30")]
        private Sink(Vector4[] scales, float strength, int fullCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E3 token=0x60013E3 RVA=0x4B91F30");
        }

        [Token(Token = "0x60013E5")]
        [Address(RVA = "0x4B92030", Offset = "0x4B90A30", VA = "0x184B92030")]
        public static Sink From(DetailCollection collection, float strength, int fullCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E5 token=0x60013E5 RVA=0x4B92030");
        }

        [Token(Token = "0x60013E6")]
        [Address(RVA = "0x4B921D0", Offset = "0x4B90BD0", VA = "0x184B921D0")]
        public bool Matches(float strength, int fullCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E6 token=0x60013E6 RVA=0x4B921D0");
        }

        [Token(Token = "0x60013E7")]
        [Address(RVA = "0x4B92220", Offset = "0x4B90C20", VA = "0x184B92220")]
        public void Set(CommandBuffer cmd, ComputeShader compute)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E7 token=0x60013E7 RVA=0x4B92220");
        }
    }

    [Token(Token = "0x40013B3")]
    private const int ThreadsPerGroup = 64;

    [Token(Token = "0x40013B4")]
    private const int MaxThreadGroups = 65535;

    [Token(Token = "0x40013B5")]
    private const int MaxItemsPerDispatch = 4194240;

    [Token(Token = "0x60013E1")]
    [Address(RVA = "0x4B91580", Offset = "0x4B8FF80", VA = "0x184B91580")]
    public static void Bind(
        CommandBuffer cmd,
        ComputeShader compute,
        int kernel,
        Texture noise,
        GraphicsBuffer transforms,
        GraphicsBuffer cullData,
        GraphicsBuffer workItems,
        GraphicsBuffer heights,
        GraphicsBuffer terrainMeta
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E1 token=0x60013E1 RVA=0x4B91580");
    }

    [Token(Token = "0x60013E2")]
    [Address(RVA = "0x4B91BA0", Offset = "0x4B905A0", VA = "0x184B91BA0")]
    public static void Dispatch(
        CommandBuffer cmd,
        ComputeShader compute,
        int kernel,
        GraphicsBuffer bakeParams,
        in Sink sink,
        int workItemStart,
        int workItemCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E2 token=0x60013E2 RVA=0x4B91BA0");
    }
}
