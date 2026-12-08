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

[Token(Token = "0x200018D")]
[BurstCompile]
public struct PbrSkyAmbient
{
    [Token(Token = "0x200018E")]
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    internal delegate void Build_00000AE6_0024PostfixBurstDelegate(in PbrSkyAmbient ambient, out SphericalHarmonicsContainer result);

    [Token(Token = "0x200018F")]
    internal static class Build_00000AE6_0024BurstDirectCall
    {
        [Token(Token = "0x4000C1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private static IntPtr Pointer;

        [Token(Token = "0x6000AED")]
        [Address(RVA = "0x4B097B0", Offset = "0x4B081B0", VA = "0x184B097B0")]
        [BurstDiscard]
        private static void GetFunctionPointerDiscard(ref IntPtr P_0)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AED token=0x6000AED RVA=0x4B097B0");
        }

        [Token(Token = "0x6000AEE")]
        [Address(RVA = "0x4B09980", Offset = "0x4B08380", VA = "0x184B09980")]
        private static IntPtr GetFunctionPointer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AEE token=0x6000AEE RVA=0x4B09980");
        }

        [Token(Token = "0x6000AEF")]
        [Address(RVA = "0x4B099B0", Offset = "0x4B083B0", VA = "0x184B099B0")]
        public static void Invoke(in PbrSkyAmbient ambient, out SphericalHarmonicsContainer result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AEF token=0x6000AEF RVA=0x4B099B0");
        }
    }

    [Token(Token = "0x4000C0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public Color Top;

    [Token(Token = "0x4000C0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Color Forward;

    [Token(Token = "0x4000C10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Color Backward;

    [Token(Token = "0x4000C11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public Color Left;

    [Token(Token = "0x4000C12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public Color Right;

    [Token(Token = "0x4000C13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public Color Bounce;

    [Token(Token = "0x4000C14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public Color Uniform;

    [Token(Token = "0x4000C15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public Color AdditionalTop;

    [Token(Token = "0x4000C16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public Vector3 SunDirection;

    [Token(Token = "0x4000C17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
    public float IndoorBlend;

    [Token(Token = "0x4000C18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public Color IndoorColor;

    [Token(Token = "0x4000C19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public SphericalHarmonicsContainer Harmonics;

    [Token(Token = "0x6000AE5")]
    [Address(RVA = "0x4B08A20", Offset = "0x4B07420", VA = "0x184B08A20")]
    public SphericalHarmonicsContainer Build()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE5 token=0x6000AE5 RVA=0x4B08A20");
    }

    [Token(Token = "0x6000AE6")]
    [Address(RVA = "0x4B08A60", Offset = "0x4B07460", VA = "0x184B08A60")]
    [BurstCompile]
    [MonoPInvokeCallback(typeof(RenderStackStructure_002EPbrSkyStructure_002EBuild_00000AE6_0024PostfixBurstDelegate))]
    private static void Build(in PbrSkyAmbient ambient, out SphericalHarmonicsContainer result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE6 token=0x6000AE6 RVA=0x4B08A60");
    }

    [Token(Token = "0x6000AE7")]
    [Address(RVA = "0x4B08B00", Offset = "0x4B07500", VA = "0x184B08B00")]
    private static void AddDirectionalLight(ref SphericalHarmonicsL2 sh, Vector3 direction, Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE7 token=0x6000AE7 RVA=0x4B08B00");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6000AE8")]
    [Address(RVA = "0x4B08BC0", Offset = "0x4B075C0", VA = "0x184B08BC0")]
    [BurstCompile]
    internal static void Build_0024BurstManaged(in PbrSkyAmbient ambient, out SphericalHarmonicsContainer result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE8 token=0x6000AE8 RVA=0x4B08BC0");
    }
}
