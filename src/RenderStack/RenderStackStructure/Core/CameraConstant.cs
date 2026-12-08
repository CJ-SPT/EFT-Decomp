// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.Core;

[Token(Token = "0x20003C8")]
internal struct CameraConstant
{
    [Token(Token = "0x40018D8")]
    public const string Name = "RsCameraCB";

    [Token(Token = "0x40018D9")]
    [FieldOffset(Offset = "0x0")]
    public Matrix4x4 View;

    [Token(Token = "0x40018DA")]
    [FieldOffset(Offset = "0x40")]
    public Matrix4x4 Projection;

    [Token(Token = "0x40018DB")]
    [FieldOffset(Offset = "0x80")]
    public Matrix4x4 ViewProjection;

    [Token(Token = "0x40018DC")]
    [FieldOffset(Offset = "0xC0")]
    public Matrix4x4 NonJitteredViewProjection;

    [Token(Token = "0x40018DD")]
    [FieldOffset(Offset = "0x100")]
    public Matrix4x4 PreviousNonJitteredViewProjection;

    [Token(Token = "0x40018DE")]
    [FieldOffset(Offset = "0x140")]
    public Vector4 Position;

    [Token(Token = "0x40018DF")]
    [FieldOffset(Offset = "0x150")]
    public Vector4 Params;

    [Token(Token = "0x40018E0")]
    [FieldOffset(Offset = "0x160")]
    public Vector4 InputSize;

    [Token(Token = "0x40018E1")]
    [FieldOffset(Offset = "0x170")]
    public Vector4 FrustumPlane0;

    [Token(Token = "0x40018E2")]
    [FieldOffset(Offset = "0x180")]
    public Vector4 FrustumPlane1;

    [Token(Token = "0x40018E3")]
    [FieldOffset(Offset = "0x190")]
    public Vector4 FrustumPlane2;

    [Token(Token = "0x40018E4")]
    [FieldOffset(Offset = "0x1A0")]
    public Vector4 FrustumPlane3;

    [Token(Token = "0x40018E5")]
    [FieldOffset(Offset = "0x1B0")]
    public Vector4 FrustumPlane4;

    [Token(Token = "0x40018E6")]
    [FieldOffset(Offset = "0x1C0")]
    public Vector4 FrustumPlane5;

    [Token(Token = "0x40018E7")]
    [FieldOffset(Offset = "0x1D0")]
    public Vector4 LodParams;

    [Token(Token = "0x6001975")]
    [Address(RVA = "0x4A82C80", Offset = "0x4A81680", VA = "0x184A82C80")]
    public static void CalculateFrustumPlanes(Camera camera, Plane[] planes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001975 token=0x6001975 RVA=0x4A82C80");
    }

    [Token(Token = "0x6001976")]
    [Address(RVA = "0x4A82EE0", Offset = "0x4A818E0", VA = "0x184A82EE0")]
    public static CameraConstant Create(Camera camera, Vector2Int inputSize, Plane[] planes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001976 token=0x6001976 RVA=0x4A82EE0");
    }

    [Token(Token = "0x6001977")]
    [Address(RVA = "0x4A83A40", Offset = "0x4A82440", VA = "0x184A83A40")]
    private static Vector4 Size(Vector2Int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001977 token=0x6001977 RVA=0x4A83A40");
    }

    [Token(Token = "0x6001978")]
    [Address(RVA = "0x4A83AA0", Offset = "0x4A824A0", VA = "0x184A83AA0")]
    private static Vector4 Plane(Plane plane)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001978 token=0x6001978 RVA=0x4A83AA0");
    }
}
