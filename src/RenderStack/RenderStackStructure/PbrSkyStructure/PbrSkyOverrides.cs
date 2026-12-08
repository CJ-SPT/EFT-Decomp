// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AOT;
using Il2CppDummyDll;
using RenderStackStructure.AmbientLightStructure;
using Unity.Burst;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x20001A1")]
[BurstCompile]
public struct PbrSkyOverrides : IEquatable<PbrSkyOverrides>
{
    [Token(Token = "0x20001A2")]
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void Build_00000B64_0024PostfixBurstDelegate(
        in PbrSkyAmbient source,
        in PbrSkyOverrides overrides,
        float indoorBlend,
        in Color indoorColor,
        out SphericalHarmonicsContainer result
    );

    [Token(Token = "0x20001A3")]
    internal static class Build_00000B64_0024BurstDirectCall
    {
        [Token(Token = "0x4000C9F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static IntPtr Pointer;

        [Token(Token = "0x6000B75")]
        [Address(RVA = "0x4B110F0", Offset = "0x4B0FAF0", VA = "0x184B110F0")]
        [BurstDiscard]
        private static void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B75 token=0x6000B75 RVA=0x4B110F0");
        }

        [Token(Token = "0x6000B76")]
        [Address(RVA = "0x4B112C0", Offset = "0x4B0FCC0", VA = "0x184B112C0")]
        private static IntPtr GetFunctionPointer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B76 token=0x6000B76 RVA=0x4B112C0");
        }

        [Token(Token = "0x6000B77")]
        [Address(RVA = "0x4B112F0", Offset = "0x4B0FCF0", VA = "0x184B112F0")]
        public static void Invoke(
            in PbrSkyAmbient source,
            in PbrSkyOverrides overrides,
            float indoorBlend,
            in Color indoorColor,
            out SphericalHarmonicsContainer result
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B77 token=0x6000B77 RVA=0x4B112F0");
        }
    }

    [Token(Token = "0x4000C95")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static readonly PbrSkyOverrides None;

    [Token(Token = "0x4000C96")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _lightColorReplacement;

    [Token(Token = "0x4000C97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
    public AmbientOverride TopAmbient;

    [Token(Token = "0x4000C98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public AmbientOverride ForwardAmbient;

    [Token(Token = "0x4000C99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public AmbientOverride BackwardAmbient;

    [Token(Token = "0x4000C9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public AmbientOverride SideAmbient;

    [Token(Token = "0x4000C9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public AmbientOverride BounceAmbient;

    [Token(Token = "0x4000C9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public AmbientOverride AddAmbient;

    [Token(Token = "0x4000C9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    public AmbientOverride AddTopAmbient;

    [Token(Token = "0x4000C9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public Color LightColor;

    [Token(Token = "0x170004D5")]
    public float LightColorWeight
    {
        [Token(Token = "0x6000B65")]
        [Address(RVA = "0x4A5D260", Offset = "0x4A5BC60", VA = "0x184A5D260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B65 token=0x6000B65 RVA=0x4A5D260"); }
        [Token(Token = "0x6000B66")]
        [Address(RVA = "0x4B0F320", Offset = "0x4B0DD20", VA = "0x184B0F320")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B66 token=0x6000B66 RVA=0x4B0F320"); }
    }

    [Token(Token = "0x170004D6")]
    public bool HasAmbient
    {
        [Token(Token = "0x6000B67")]
        [Address(RVA = "0x4B0F340", Offset = "0x4B0DD40", VA = "0x184B0F340")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B67 token=0x6000B67 RVA=0x4B0F340"); }
    }

    [Token(Token = "0x6000B68")]
    [Address(RVA = "0x4B0F490", Offset = "0x4B0DE90", VA = "0x184B0F490", Slot = "4")]
    public bool Equals(PbrSkyOverrides other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B68 token=0x6000B68 RVA=0x4B0F490");
    }

    [Token(Token = "0x6000B69")]
    [Address(RVA = "0x4B0F910", Offset = "0x4B0E310", VA = "0x184B0F910")]
    public SphericalHarmonicsContainer Apply(in PbrSkyAmbient source, float indoorBlend, Color indoorColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B69 token=0x6000B69 RVA=0x4B0F910");
    }

    [Token(Token = "0x6000B6A")]
    [Address(RVA = "0x4B0FB90", Offset = "0x4B0E590", VA = "0x184B0FB90")]
    public Color ApplyLight(Color source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6A token=0x6000B6A RVA=0x4B0FB90");
    }

    [Token(Token = "0x6000B6B")]
    [Address(RVA = "0x4B0FC90", Offset = "0x4B0E690", VA = "0x184B0FC90")]
    public static void Normalize(ref PbrSkyOverrides value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6B token=0x6000B6B RVA=0x4B0FC90");
    }

    [Token(Token = "0x6000B6C")]
    [Address(RVA = "0x4B0FCC0", Offset = "0x4B0E6C0", VA = "0x184B0FCC0")]
    [BurstCompile]
    [MonoPInvokeCallback(typeof(RenderStackStructure_002EPbrSkyStructure_002EBuild_00000B64_0024PostfixBurstDelegate))]
    private static void Build(
        in PbrSkyAmbient source,
        in PbrSkyOverrides overrides,
        float indoorBlend,
        in Color indoorColor,
        out SphericalHarmonicsContainer result
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6C token=0x6000B6C RVA=0x4B0FCC0");
    }

    [Token(Token = "0x6000B6D")]
    [Address(RVA = "0x4B0FDC0", Offset = "0x4B0E7C0", VA = "0x184B0FDC0")]
    private static void AddDirectional(ref SphericalHarmonicsL2 sh, Vector3 direction, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6D token=0x6000B6D RVA=0x4B0FDC0");
    }

    [Token(Token = "0x6000B6E")]
    [Address(RVA = "0xE25010", Offset = "0xE23A10", VA = "0x180E25010")]
    private static Color Clamp(Color value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6E token=0x6000B6E RVA=0xE25010");
    }

    [Token(Token = "0x6000B6F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    static PbrSkyOverrides()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B6F token=0x6000B6F RVA=0x6C2000");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6000B70")]
    [Address(RVA = "0x4B0FE80", Offset = "0x4B0E880", VA = "0x184B0FE80")]
    [BurstCompile]
    internal static void Build_0024BurstManaged(
        in PbrSkyAmbient source,
        in PbrSkyOverrides overrides,
        float indoorBlend,
        in Color indoorColor,
        out SphericalHarmonicsContainer result
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B70 token=0x6000B70 RVA=0x4B0FE80");
    }
}
