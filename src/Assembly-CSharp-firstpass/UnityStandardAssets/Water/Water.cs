// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.Water;

[Token(Token = "0x2000012")]
[ExecuteInEditMode]
public class Water : MonoBehaviour
{
    [Token(Token = "0x2000013")]
    public enum WaterMode
    {
        [Token(Token = "0x400005D")]
        Simple,

        [Token(Token = "0x400005E")]
        Reflective,

        [Token(Token = "0x400005F")]
        Refractive,
    }

    [Token(Token = "0x4000048")]
    [FieldOffset(Offset = "0x20")]
    public Material WaterMaterial;

    [Token(Token = "0x4000049")]
    [FieldOffset(Offset = "0x28")]
    public WaterMode waterMode;

    [Token(Token = "0x400004A")]
    [FieldOffset(Offset = "0x2C")]
    public bool disablePixelLights;

    [Token(Token = "0x400004B")]
    [FieldOffset(Offset = "0x30")]
    public int textureSize;

    [Token(Token = "0x400004C")]
    [FieldOffset(Offset = "0x34")]
    public float clipPlaneOffset;

    [Token(Token = "0x400004D")]
    [FieldOffset(Offset = "0x38")]
    public LayerMask reflectLayers;

    [Token(Token = "0x400004E")]
    [FieldOffset(Offset = "0x3C")]
    public LayerMask refractLayers;

    [Token(Token = "0x400004F")]
    [FieldOffset(Offset = "0x40")]
    public float FarClipPlane;

    [Token(Token = "0x4000050")]
    [FieldOffset(Offset = "0x44")]
    public bool UseOcclusionCulling;

    [Token(Token = "0x4000051")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<Camera, Camera> m_ReflectionCameras;

    [Token(Token = "0x4000052")]
    [FieldOffset(Offset = "0x8")]
    private static Dictionary<Camera, Camera> m_RefractionCameras;

    [Token(Token = "0x4000053")]
    [FieldOffset(Offset = "0x10")]
    private static RenderTexture m_ReflectionTexture;

    [Token(Token = "0x4000054")]
    [FieldOffset(Offset = "0x18")]
    private static RenderTexture m_RefractionTexture;

    [Token(Token = "0x4000055")]
    [FieldOffset(Offset = "0x20")]
    private static WaterMode m_HardwareWaterSupport;

    [Token(Token = "0x4000056")]
    [FieldOffset(Offset = "0x24")]
    private static int m_OldReflectionTextureSize;

    [Token(Token = "0x4000057")]
    [FieldOffset(Offset = "0x28")]
    private static int m_OldRefractionTextureSize;

    [Token(Token = "0x4000058")]
    [FieldOffset(Offset = "0x2C")]
    private static bool s_InsideWater;

    [Token(Token = "0x4000059")]
    [FieldOffset(Offset = "0x30")]
    public static Dictionary<Camera, bool> Rendered;

    [Token(Token = "0x400005A")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _reflectionTex;

    [Token(Token = "0x400005B")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _refractionTex;

    [Token(Token = "0x6000057")]
    [Address(RVA = "0x6C56A0", Offset = "0x6C40A0", VA = "0x1806C56A0")]
    public void OnWillRenderObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=0x6C56A0");
    }

    [Token(Token = "0x6000058")]
    [Address(RVA = "0x6C66C0", Offset = "0x6C50C0", VA = "0x1806C66C0")]
    private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x6C66C0");
    }

    [Token(Token = "0x6000059")]
    [Address(RVA = "0x6C68B0", Offset = "0x6C52B0", VA = "0x1806C68B0")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x6C68B0");
    }

    [Token(Token = "0x600005A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x6C2000");
    }

    [Token(Token = "0x600005B")]
    [Address(RVA = "0x6C71B0", Offset = "0x6C5BB0", VA = "0x1806C71B0")]
    private void UpdateCameraModes(Camera src, Camera dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x6C71B0");
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x6C7560", Offset = "0x6C5F60", VA = "0x1806C7560")]
    private void CreateWaterObjects(Camera currentCamera, out Camera reflectionCamera, out Camera refractionCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x6C7560");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x6C8990", Offset = "0x6C7390", VA = "0x1806C8990")]
    private WaterMode GetWaterMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x6C8990");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x6C8A10", Offset = "0x6C7410", VA = "0x1806C8A10")]
    private WaterMode FindHardwareWaterSupport()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x6C8A10");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x6C8C20", Offset = "0x6C7620", VA = "0x1806C8C20")]
    private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x6C8C20");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x6C9050", Offset = "0x6C7A50", VA = "0x1806C9050")]
    private static void CalculateReflectionMatrix(ref Matrix4x4 reflectionMat, Vector4 plane)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x6C9050");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x6C9170", Offset = "0x6C7B70", VA = "0x1806C9170")]
    public Water()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x6C9170");
    }

    [Token(Token = "0x6000062")]
    [Address(RVA = "0x6C91E0", Offset = "0x6C7BE0", VA = "0x1806C91E0")]
    static Water()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x6C91E0");
    }
}
